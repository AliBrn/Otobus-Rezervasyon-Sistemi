using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BuSefer.Infrastructure
{
    // Otobüs ve şoförlerin anlık durumu (seferde / dinlenmede / boşta / bakımda), konumu ve sıradaki seferleri.
    // Sefer planı formu, filo sayfası, sefer listesi renkleri ve firma paneli bu servisi kullanır.
    public static class FiloServisi
    {
        // Her otobüse sabit, birbirinden ayırt edilebilir bir renk (koyu, açık)
        private static readonly string[][] Palet =
        {
            new[] { "#1d4ed8", "#e8efff" }, new[] { "#b45309", "#fff4e0" }, new[] { "#047857", "#e3f8ef" },
            new[] { "#be123c", "#ffe8ee" }, new[] { "#6d28d9", "#f1eaff" }, new[] { "#0e7490", "#e2f7fb" },
            new[] { "#a16207", "#fdf8dc" }, new[] { "#c2410c", "#ffede3" }, new[] { "#4d7c0f", "#eef8df" },
            new[] { "#9d174d", "#fde9f3" }, new[] { "#334155", "#eef1f5" }, new[] { "#0f766e", "#e1f6f3" }
        };

        public static Dictionary<int, string[]> Renkler(BuSeferEntities db, int? firmaId)
        {
            var ids = db.Otobus.Where(o => !firmaId.HasValue || o.FirmaID == firmaId.Value)
                .OrderBy(o => o.FirmaID).ThenBy(o => o.OtobusID).Select(o => o.OtobusID).ToList();
            var sonuc = new Dictionary<int, string[]>();
            for (int i = 0; i < ids.Count; i++) sonuc[ids[i]] = Palet[i % Palet.Length];
            return sonuc;
        }

        public class SeferOzet
        {
            public int SeferID { get; set; }
            public int OtobusID { get; set; }
            public int? SurucuID { get; set; }
            public string Plaka { get; set; }
            public string SurucuAdi { get; set; }
            public string KalkisSehri { get; set; }
            public string VarisSehri { get; set; }
            public DateTime Kalkis { get; set; }
            public DateTime Varis { get; set; }
            public byte Durum { get; set; }
            public int GecikmeDakika { get; set; }
            public string Rota { get { return KalkisSehri + " → " + VarisSehri; } }
            public string Metin
            {
                get
                {
                    var tr = new CultureInfo("tr-TR");
                    return Rota + ", " + Kalkis.ToString("dd.MM ddd HH:mm", tr) + " → " + Varis.ToString("dd.MM HH:mm", tr);
                }
            }
        }

        public class OtobusDurum
        {
            public int OtobusID { get; set; }
            public string Plaka { get; set; }
            public string Model { get; set; }
            public int KoltukSayisi { get; set; }
            public int? SurucuID { get; set; }
            public string SurucuAdi { get; set; }
            public bool Bakimda { get; set; }
            public string Durum { get; set; }        // Seferde / Dinlenmede / Boşta / Bakımda
            public string DurumRenk { get; set; }    // bootstrap renk adı
            public string Konum { get; set; }
            public string Detay { get; set; }
            public string Renk { get; set; }
            public string RenkAcik { get; set; }
            public SeferOzet Simdiki { get; set; }
            public List<SeferOzet> Siradaki { get; set; }
        }

        public class SurucuDurum
        {
            public int PersonelID { get; set; }
            public string AdSoyad { get; set; }
            public int? OtobusID { get; set; }
            public string Plaka { get; set; }
            public string Durum { get; set; }
            public string DurumRenk { get; set; }
            public string Detay { get; set; }
            public SeferOzet Simdiki { get; set; }
            public SeferOzet Sonraki { get; set; }
        }

        public class Sonuc
        {
            public List<OtobusDurum> Otobusler { get; set; }
            public List<SurucuDurum> Suruculer { get; set; }
            public List<SeferOzet> Seferler { get; set; }
        }

        public static Sonuc Hesapla(BuSeferEntities db, int firmaId, DateTime? an = null)
        {
            var simdi = an ?? DateTime.Now;
            var tr = new CultureInfo("tr-TR");
            var renkler = Renkler(db, firmaId);

            var otobusler = (from o in db.Otobus
                             join m in db.OtobusModel on o.ModelID equals m.ModelID
                             where o.FirmaID == firmaId && o.Sil == true
                             orderby o.Plaka
                             select new { o.OtobusID, o.Plaka, m.KoltukSayisi, o.OtobusDurumu, o.SurucuID, Model = m.Marka + " " + m.ModelAdi }).ToList();

            var suruculer = (from fp in db.FirmaPersonel
                             join k in db.Kullanici on fp.KullaniciID equals k.KullaniciID
                             where fp.FirmaID == firmaId && fp.AktifMi && fp.YetkiTipi == YetkiTipleri.Surucu
                             orderby k.Ad, k.Soyad
                             select new { fp.PersonelID, AdSoyad = k.Ad + " " + k.Soyad }).ToList();
            var surucuAdlari = suruculer.ToDictionary(s => s.PersonelID, s => s.AdSoyad);

            var bas = simdi.Date.AddDays(-30);
            var son = simdi.Date.AddDays(90);
            var ham = (from s in db.Sefer
                       join o in db.Otobus on s.OtobusID equals o.OtobusID
                       join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                       join k in db.Sehirler on s.KalkisYeriID equals k.SehirID
                       join v in db.Sehirler on s.VarisYeriID equals v.SehirID
                       where o.FirmaID == firmaId && s.Durum != SeferDurumlari.Iptal && s.BaslangicTarihi >= bas && s.BaslangicTarihi <= son
                       select new { s, o.Plaka, BusSurucu = o.SurucuID, g.SureSaat, Kalkis = k.Sehir, Varis = v.Sehir }).ToList();

            var seferler = ham.Select(x =>
            {
                var surucuId = x.s.SurucuID ?? x.BusSurucu;
                string ad = null;
                if (surucuId.HasValue) surucuAdlari.TryGetValue(surucuId.Value, out ad);
                return new SeferOzet
                {
                    SeferID = x.s.SeferID,
                    OtobusID = x.s.OtobusID,
                    SurucuID = surucuId,
                    SurucuAdi = ad,
                    Plaka = x.Plaka,
                    KalkisSehri = x.Kalkis,
                    VarisSehri = x.Varis,
                    Kalkis = SeferPlanlayici.KalkisZamani(x.s),
                    Varis = SeferPlanlayici.VarisZamani(x.s, x.SureSaat),
                    Durum = x.s.Durum,
                    GecikmeDakika = x.s.GecikmeDakika
                };
            }).OrderBy(x => x.Kalkis).ToList();

            var otobusSonuc = otobusler.Select(o =>
            {
                var kendi = seferler.Where(s => s.OtobusID == o.OtobusID).ToList();
                var simdiki = kendi.FirstOrDefault(s => s.Durum == SeferDurumlari.Aktif && s.Kalkis <= simdi && simdi < s.Varis);
                var siradaki = kendi.Where(s => s.Durum == SeferDurumlari.Aktif && s.Kalkis > simdi).Take(6).ToList();
                var sonBiten = kendi.Where(s => s.Varis <= simdi).OrderByDescending(s => s.Varis).FirstOrDefault();
                string ad = null;
                if (o.SurucuID.HasValue) surucuAdlari.TryGetValue(o.SurucuID.Value, out ad);
                string[] renk;
                if (!renkler.TryGetValue(o.OtobusID, out renk)) renk = Palet[0];

                var d = new OtobusDurum
                {
                    OtobusID = o.OtobusID, Plaka = o.Plaka, Model = o.Model, KoltukSayisi = o.KoltukSayisi,
                    SurucuID = o.SurucuID, SurucuAdi = ad, Bakimda = o.OtobusDurumu == OtobusStatusService.Bakimda,
                    Renk = renk[0], RenkAcik = renk[1], Simdiki = simdiki, Siradaki = siradaki
                };
                if (d.Bakimda) { d.Durum = "Bakımda"; d.DurumRenk = "danger"; }
                else if (simdiki != null) { d.Durum = "Seferde"; d.DurumRenk = "primary"; }
                else if (siradaki.Any()) { d.Durum = "Dinlenmede"; d.DurumRenk = "success"; }
                else { d.Durum = "Boşta"; d.DurumRenk = "secondary"; }

                d.Konum = simdiki != null ? "Yolda: " + simdiki.Rota
                        : sonBiten != null ? sonBiten.VarisSehri
                        : siradaki.Any() ? siradaki[0].KalkisSehri + " (ilk sefer)" : "Bilinmiyor";
                d.Detay = simdiki != null ? "Varış " + simdiki.Varis.ToString("dd.MM HH:mm", tr)
                        : siradaki.Any() ? "Sonraki: " + siradaki[0].Metin
                        : "Planlı sefer yok";
                return d;
            }).ToList();

            var otobusAtamasi = otobusler.Where(o => o.SurucuID.HasValue).GroupBy(o => o.SurucuID.Value).ToDictionary(g => g.Key, g => g.First());
            var surucuSonuc = suruculer.Select(s =>
            {
                var kendi = seferler.Where(x => x.SurucuID == s.PersonelID).ToList();
                var simdiki = kendi.FirstOrDefault(x => x.Durum == SeferDurumlari.Aktif && x.Kalkis <= simdi && simdi < x.Varis);
                var sonraki = kendi.FirstOrDefault(x => x.Durum == SeferDurumlari.Aktif && x.Kalkis > simdi);
                var atanan = otobusAtamasi.ContainsKey(s.PersonelID) ? otobusAtamasi[s.PersonelID] : null;
                var d = new SurucuDurum
                {
                    PersonelID = s.PersonelID, AdSoyad = s.AdSoyad,
                    OtobusID = atanan != null ? (int?)atanan.OtobusID : null, Plaka = atanan != null ? atanan.Plaka : null,
                    Simdiki = simdiki, Sonraki = sonraki
                };
                if (simdiki != null) { d.Durum = "Seferde"; d.DurumRenk = "primary"; d.Detay = simdiki.Rota + ", varış " + simdiki.Varis.ToString("dd.MM HH:mm", tr); }
                else if (sonraki != null) { d.Durum = "Dinlenmede"; d.DurumRenk = "success"; d.Detay = "Sonraki: " + sonraki.Metin; }
                else { d.Durum = "Boşta"; d.DurumRenk = "secondary"; d.Detay = "Planlı sefer yok"; }
                return d;
            }).ToList();

            return new Sonuc { Otobusler = otobusSonuc, Suruculer = surucuSonuc, Seferler = seferler };
        }
    }
}
