using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace BuSefer.Infrastructure
{
    // İndirim kuponu ve sadık yolcu indirimi.
    // Tablolar EDMX dışındadır (IndirimKuponu, SadakatKurali); ham SQL ile okunur/yazılır.
    // Kural: kupon ve sadakat indirimi birleşmez, yolcu için hangisi büyükse o uygulanır.
    public static class IndirimServisi
    {
        public const byte Yuzde = 1;
        public const byte Tutar = 2;

        public class Kupon
        {
            public int KuponID { get; set; }
            public int FirmaID { get; set; }
            public string Kod { get; set; }
            public string Aciklama { get; set; }
            public byte IndirimTipi { get; set; }
            public decimal IndirimDegeri { get; set; }
            public decimal? MinTutar { get; set; }
            public DateTime BaslangicTarihi { get; set; }
            public DateTime BitisTarihi { get; set; }
            public int? KullanimLimiti { get; set; }
            public int KullanimSayisi { get; set; }
            public bool AktifMi { get; set; }
            public DateTime OlusturmaTarihi { get; set; }
        }

        public class SadakatKurali
        {
            public int KuralID { get; set; }
            public int FirmaID { get; set; }
            public string Ad { get; set; }
            public int GerekenSefer { get; set; }
            public int GunSayisi { get; set; }
            public byte IndirimTipi { get; set; }
            public decimal IndirimDegeri { get; set; }
            public bool AktifMi { get; set; }
            public DateTime OlusturmaTarihi { get; set; }
        }

        public class Sonuc
        {
            public decimal Tutar { get; set; }
            public decimal Indirim { get; set; }
            public decimal Odenecek { get { return Math.Max(0, Tutar - Indirim); } }
            public string Aciklama { get; set; }
            public int? KuponID { get; set; }
            public string KuponHatasi { get; set; }
            public string Notlar { get; set; }
        }

        public static string DegerMetni(byte tip, decimal deger)
        {
            var tr = new CultureInfo("tr-TR");
            return tip == Yuzde ? "%" + deger.ToString("0.##", tr) : deger.ToString("N2", tr) + " ₺";
        }

        public static List<Kupon> Kuponlar(BuSeferEntities db, int firmaId)
        {
            return db.Database.SqlQuery<Kupon>("SELECT * FROM dbo.IndirimKuponu WHERE FirmaID = @f ORDER BY AktifMi DESC, BitisTarihi DESC",
                new SqlParameter("@f", firmaId)).ToList();
        }

        public static List<SadakatKurali> Kurallar(BuSeferEntities db, int firmaId)
        {
            return db.Database.SqlQuery<SadakatKurali>("SELECT * FROM dbo.SadakatKurali WHERE FirmaID = @f ORDER BY AktifMi DESC, GerekenSefer",
                new SqlParameter("@f", firmaId)).ToList();
        }

        private static decimal Hesapla(byte tip, decimal deger, decimal tutar)
        {
            var ind = tip == Yuzde ? Math.Round(tutar * Math.Min(100m, deger) / 100m, 2) : deger;
            return Math.Min(tutar, Math.Max(0, ind));
        }

        // Yolcunun bu firmayla son gunSayisi günde YAPTIĞI yolculuk sayısı:
        // iptal edilmemiş bilet, iptal edilmemiş sefer ve kalkış zamanı geçmiş olmalı (henüz yapılmamış yolculuk sayılmaz).
        // Yolcu TC varsa TC'ye göre, yoksa yolcu kaydına göre tanınır.
        public static int SeyahatSayisi(BuSeferEntities db, int firmaId, string tc, int? yolcuId, int gunSayisi, DateTime simdi)
        {
            var bas = simdi.Date.AddDays(-gunSayisi);
            var q = db.Bilet.Where(b => b.BiletDurumu && b.Sefer.Durum != 2 && b.Sefer.Otobus.FirmaID == firmaId
                                        && b.Sefer.BaslangicTarihi >= bas && b.Sefer.BaslangicTarihi <= simdi);
            tc = (tc ?? "").Trim();
            if (tc.Length >= 10) q = q.Where(b => b.Yolcu.TCNo == tc);
            else if (yolcuId.HasValue) q = q.Where(b => b.YolcuID == yolcuId.Value);
            else return 0;
            return q.Select(b => new { b.Sefer.BaslangicTarihi, b.Sefer.KalkisZamani }).ToList()
                    .Count(x => x.BaslangicTarihi.Date.Add(x.KalkisZamani) <= simdi);
        }

        public static Sonuc Uygula(BuSeferEntities db, int firmaId, decimal tutar, string kuponKodu, string tc, int? yolcuId, DateTime? an = null)
        {
            var simdi = an ?? DateTime.Now;
            var sonuc = new Sonuc { Tutar = tutar };
            var notlar = new List<string>();

            // 1) Sadık yolcu
            decimal sadakatInd = 0; string sadakatAciklama = null;
            if (!string.IsNullOrWhiteSpace(tc) || yolcuId.HasValue)
            {
                foreach (var k in Kurallar(db, firmaId).Where(k => k.AktifMi))
                {
                    var sayi = SeyahatSayisi(db, firmaId, tc, yolcuId, k.GunSayisi, simdi);
                    if (sayi >= k.GerekenSefer)
                    {
                        var ind = Hesapla(k.IndirimTipi, k.IndirimDegeri, tutar);
                        if (ind > sadakatInd)
                        {
                            sadakatInd = ind;
                            sadakatAciklama = k.Ad + " (" + DegerMetni(k.IndirimTipi, k.IndirimDegeri) + ", son " + k.GunSayisi + " günde " + sayi + " yolculuk)";
                        }
                    }
                    else notlar.Add(k.Ad + ": " + sayi + "/" + k.GerekenSefer + " yolculuk");
                }
            }

            // 2) Kupon
            decimal kuponInd = 0; Kupon kupon = null;
            var kod = (kuponKodu ?? "").Trim().ToUpperInvariant();
            if (kod.Length > 0)
            {
                kupon = db.Database.SqlQuery<Kupon>("SELECT * FROM dbo.IndirimKuponu WHERE FirmaID = @f AND Kod = @k",
                    new SqlParameter("@f", firmaId), new SqlParameter("@k", kod)).FirstOrDefault();
                if (kupon == null) sonuc.KuponHatasi = "Kupon bulunamadı: " + kod;
                else if (!kupon.AktifMi) sonuc.KuponHatasi = "Kupon pasif.";
                else if (simdi < kupon.BaslangicTarihi) sonuc.KuponHatasi = "Kupon " + kupon.BaslangicTarihi.ToString("dd.MM.yyyy") + " tarihinde başlıyor.";
                else if (simdi > kupon.BitisTarihi) sonuc.KuponHatasi = "Kuponun süresi doldu.";
                else if (kupon.KullanimLimiti.HasValue && kupon.KullanimSayisi >= kupon.KullanimLimiti.Value) sonuc.KuponHatasi = "Kupon kullanım limiti doldu.";
                else if (kupon.MinTutar.HasValue && tutar < kupon.MinTutar.Value) sonuc.KuponHatasi = "Kupon en az " + kupon.MinTutar.Value.ToString("N2", new CultureInfo("tr-TR")) + " ₺ biletlerde geçerli.";
                else kuponInd = Hesapla(kupon.IndirimTipi, kupon.IndirimDegeri, tutar);
            }

            if (kuponInd > 0 && kuponInd >= sadakatInd)
            {
                sonuc.Indirim = kuponInd;
                sonuc.KuponID = kupon.KuponID;
                sonuc.Aciklama = "Kupon " + kupon.Kod + " (" + DegerMetni(kupon.IndirimTipi, kupon.IndirimDegeri) + ")";
                if (sadakatInd > 0) notlar.Add("Sadık yolcu indirimi daha düşük olduğu için kupon uygulandı.");
            }
            else if (sadakatInd > 0)
            {
                sonuc.Indirim = sadakatInd;
                sonuc.Aciklama = sadakatAciklama;
                if (kuponInd > 0) notlar.Add("Kupon yerine daha yüksek olan sadık yolcu indirimi uygulandı.");
            }
            sonuc.Notlar = notlar.Any() ? string.Join(" · ", notlar) : null;
            return sonuc;
        }

        // Bilet kaydedildikten sonra indirim bilgisini yazar ve kupon kullanımını artırır
        public static void BileteIsle(BuSeferEntities db, int biletId, Sonuc s)
        {
            if (s == null || s.Indirim <= 0) return;
            db.Database.ExecuteSqlCommand("UPDATE dbo.Bilet SET IndirimTutari = @i, KuponID = @k, IndirimAciklama = @a WHERE BiletID = @b",
                new SqlParameter("@i", s.Indirim), new SqlParameter("@k", (object)s.KuponID ?? DBNull.Value),
                new SqlParameter("@a", (object)Kisalt(s.Aciklama, 150) ?? DBNull.Value), new SqlParameter("@b", biletId));
            if (s.KuponID.HasValue)
                db.Database.ExecuteSqlCommand("UPDATE dbo.IndirimKuponu SET KullanimSayisi = KullanimSayisi + 1 WHERE KuponID = @k", new SqlParameter("@k", s.KuponID.Value));
        }

        private static string Kisalt(string s, int n) { return s == null ? null : (s.Length <= n ? s : s.Substring(0, n)); }
    }
}
