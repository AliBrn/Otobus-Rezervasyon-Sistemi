using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace BuSefer.Infrastructure
{
    // Sefer durumları (Sefer.Durum)
    public static class SeferDurumlari
    {
        public const byte Aktif = 1;
        public const byte Iptal = 2;
        public const byte Tamamlandi = 3;

        public static string Aciklama(byte durum)
        {
            switch (durum)
            {
                case Aktif: return "Aktif";
                case Iptal: return "İptal";
                case Tamamlandi: return "Tamamlandı";
                default: return "Bilinmiyor";
            }
        }
    }

    public class RotaBilgi
    {
        public int GuzergahID { get; set; }
        public string Ad { get; set; }
        public decimal SureSaat { get; set; }
        public int? FirmaID { get; set; }
        public bool AktifMi { get; set; }
        public List<int> Sehirler { get; set; }
        public int IlkSehirID { get { return Sehirler.First(); } }
        public int SonSehirID { get { return Sehirler.Last(); } }
    }

    public class SeferAyagi
    {
        public int Sira { get; set; }
        public bool Gidis { get; set; }
        public int GuzergahID { get; set; }
        public string GuzergahAdi { get; set; }
        public int KalkisYeriID { get; set; }
        public int VarisYeriID { get; set; }
        public DateTime Kalkis { get; set; }
        public DateTime Varis { get; set; }
    }

    /*
     * Periyodik sefer planlama kuralı (kullanıcının senaryosu):
     *  - Gidiş: ilk kalkış (ör. Pazartesi 17:00) + güzergah süresi = varış (Salı 14:00)
     *  - Sonraki sefer: varış gününe dinlenme günü eklenir, aynı kalkış saatinde
     *    varılan şehirden ters yönde kalkar (Çarşamba 17:00).
     *  - Bitiş tarihine kadar gidiş/dönüş sırayla üretilir.
     */
    public static class SeferPlanlayici
    {
        public const int MaxAyak = 200;
        public const int MaxPlanGun = 180;
        public const int MinMolaSaat = 1;       // varıştan sonra en az bu kadar saat geçmeden kalkış olmaz
        public const int UyariDinlenmeSaat = 8; // bundan kısa dinlenme uyarı verir

        public static RotaBilgi RotaGetir(BuSeferEntities db, int guzergahId)
        {
            var g = db.Guzergah.Find(guzergahId);
            if (g == null) return null;
            var sehirler = db.GuzergahSehirleri
                .Where(gs => gs.GuzergahID == guzergahId)
                .OrderBy(gs => gs.SiraNo)
                .Select(gs => gs.SehirID)
                .ToList();
            return new RotaBilgi
            {
                GuzergahID = g.GuzergahID,
                Ad = g.GuzergahAdi,
                SureSaat = g.SureSaat,
                FirmaID = g.FirmaID,
                AktifMi = g.AktifMi,
                Sehirler = sehirler
            };
        }

        // Rota sefer için kullanılabilir mi? null = uygun, değilse hata metni
        public static string RotaUygunMu(RotaBilgi r, int firmaId, bool adminMi)
        {
            if (r == null) return "Güzergah bulunamadı.";
            if (!adminMi && r.FirmaID != firmaId) return "Sadece firmanıza ait güzergahlarla sefer oluşturabilirsiniz (" + r.Ad + ").";
            if (!r.AktifMi) return "Güzergah pasif: " + r.Ad;
            if (r.Sehirler.Count < 2) return "Güzergahta en az 2 durak olmalı: " + r.Ad;
            if (r.SureSaat <= 0) return "Güzergahın yolculuk süresi girilmemiş: " + r.Ad;
            return null;
        }

        public static DateTime SonrakiKalkis(DateTime varis, TimeSpan saat, int dinlenmeGun)
        {
            var aday = varis.Date.AddDays(Math.Max(0, dinlenmeGun)).Add(saat);
            while (aday < varis.AddHours(MinMolaSaat))
                aday = aday.AddDays(1);
            return aday;
        }

        public static List<SeferAyagi> Planla(RotaBilgi gidis, RotaBilgi donus, DateTime ilkKalkis,
                                              TimeSpan? donusSaati, int dinlenmeGun, DateTime bitisTarihi)
        {
            var sonuc = new List<SeferAyagi>();
            var gidisSaat = ilkKalkis.TimeOfDay;
            var donusSaat = donusSaati ?? gidisSaat;
            var kalkis = ilkKalkis;
            var gidisMi = true;
            var sonGun = bitisTarihi.Date;

            while (kalkis.Date <= sonGun && sonuc.Count < MaxAyak)
            {
                var rota = gidisMi ? gidis : donus;
                var varis = kalkis.AddMinutes((double)(rota.SureSaat * 60m));
                sonuc.Add(new SeferAyagi
                {
                    Sira = sonuc.Count + 1,
                    Gidis = gidisMi,
                    GuzergahID = rota.GuzergahID,
                    GuzergahAdi = rota.Ad,
                    KalkisYeriID = rota.IlkSehirID,
                    VarisYeriID = rota.SonSehirID,
                    Kalkis = kalkis,
                    Varis = varis
                });

                gidisMi = !gidisMi;
                kalkis = SonrakiKalkis(varis, gidisMi ? gidisSaat : donusSaat, dinlenmeGun);
            }
            return sonuc;
        }

        public static DateTime KalkisZamani(Sefer s)
        {
            return s.BaslangicTarihi.Date.Add(s.KalkisZamani);
        }

        // Varış: kayıtlıysa o, yoksa güzergah süresinden tahmin (gecikme dahil)
        public static DateTime VarisZamani(Sefer s, decimal sureSaat)
        {
            if (s.VarisZamani.HasValue) return s.VarisZamani.Value;
            var sure = sureSaat > 0 ? sureSaat : 1m;
            return KalkisZamani(s).AddMinutes((double)(sure * 60m) + s.GecikmeDakika);
        }

        private class AktifSefer
        {
            public int SeferID;
            public int OtobusID;
            public int? SurucuID;
            public DateTime Kalkis;
            public DateTime Varis;
            public string Plaka;
            public string Guzergah;
        }

        // Verilen zaman aralıklarında otobüs veya şoförün başka aktif seferi var mı?
        public static List<string> CakismalariBul(BuSeferEntities db, int? otobusId, int? surucuId,
                                                  IEnumerable<Tuple<DateTime, DateTime>> araliklar,
                                                  ICollection<int> haricSeferIds = null)
        {
            var liste = araliklar.ToList();
            var hatalar = new List<string>();
            if (!liste.Any() || (!otobusId.HasValue && !surucuId.HasValue)) return hatalar;

            var bas = liste.Min(x => x.Item1).Date.AddDays(-3);
            var son = liste.Max(x => x.Item2).Date.AddDays(1);

            var adaylar = (from s in db.Sefer
                           join o in db.Otobus on s.OtobusID equals o.OtobusID
                           join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                           where s.Durum == SeferDurumlari.Aktif
                                 && s.BaslangicTarihi >= bas && s.BaslangicTarihi <= son
                                 && ((otobusId.HasValue && s.OtobusID == otobusId.Value)
                                     || (surucuId.HasValue && (s.SurucuID ?? o.SurucuID) == surucuId.Value))
                           select new { s, o.Plaka, o.SurucuID, g.GuzergahAdi, g.SureSaat }).ToList();

            var aktifler = adaylar
                .Where(x => haricSeferIds == null || !haricSeferIds.Contains(x.s.SeferID))
                .Select(x => new AktifSefer
                {
                    SeferID = x.s.SeferID,
                    OtobusID = x.s.OtobusID,
                    SurucuID = x.s.SurucuID ?? x.SurucuID,
                    Kalkis = KalkisZamani(x.s),
                    Varis = VarisZamani(x.s, x.SureSaat),
                    Plaka = x.Plaka,
                    Guzergah = x.GuzergahAdi
                }).ToList();

            foreach (var a in liste)
            {
                foreach (var s in aktifler)
                {
                    if (a.Item1 < s.Varis && s.Kalkis < a.Item2)
                    {
                        var kim = (otobusId.HasValue && s.OtobusID == otobusId.Value) ? "Otobüs (" + s.Plaka + ")" : "Şoför";
                        var msj = string.Format("{0} {1:dd.MM.yyyy HH:mm} - {2:dd.MM.yyyy HH:mm} arasında {3} seferinde (#{4}).",
                            kim, s.Kalkis, s.Varis, s.Guzergah, s.SeferID);
                        if (!hatalar.Contains(msj)) hatalar.Add(msj);
                    }
                }
            }
            return hatalar;
        }

        // Varış zamanı geçmiş aktif seferleri "Tamamlandı" yapar
        public static void TamamlananlariKapat(BuSeferEntities db, int? firmaId = null)
        {
            var simdi = DateTime.Now;
            var bugun = simdi.Date;
            var sorgu = from s in db.Sefer
                        join o in db.Otobus on s.OtobusID equals o.OtobusID
                        join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                        where s.Durum == SeferDurumlari.Aktif && s.BaslangicTarihi <= bugun
                        select new { s, o.FirmaID, g.SureSaat };
            if (firmaId.HasValue) sorgu = sorgu.Where(x => x.FirmaID == firmaId.Value);

            var degisti = false;
            foreach (var x in sorgu.ToList())
            {
                if (VarisZamani(x.s, x.SureSaat) < simdi)
                {
                    x.s.Durum = SeferDurumlari.Tamamlandi;
                    degisti = true;
                }
            }
            if (degisti) db.SaveChanges();
        }
    }
}
