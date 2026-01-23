using BuSefer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BuSefer.Controllers
{
    public class RaporlarController : Controller
    {
        private readonly BuSeferEntities db = new BuSeferEntities();

        // GET: /Raporlar/GiderAnalizi
        public ActionResult GiderAnalizi()
        {
            if (Session["KullaniciID"] == null)
                return RedirectToAction("Index", "Login");

            var rol = Session["Rol"] as string;
            if (rol != "FirmaYetkili" && rol != "Admin")
            {
                if (rol == "Kullanici") return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            int? firmaID = null;
            if (rol == "FirmaYetkili")
                firmaID = (int)Session["FirmaID"];

            // Firma adı
            string firmaAdi = null;
            if (firmaID.HasValue)
                firmaAdi = db.Firma.Where(f => f.FirmaID == firmaID.Value).Select(f => f.FirmaAdi).FirstOrDefault();

            // Personel ücretleri (FirmaPersonel.Maas): “çalışan ücretleri” özeti
            var personelMaasRaw = (from fp in db.FirmaPersonel
                                  join k in db.Kullanici on fp.KullaniciID equals k.KullaniciID
                                  where fp.AktifMi && (!firmaID.HasValue || fp.FirmaID == firmaID.Value)
                                  orderby k.Ad, k.Soyad
                                  select new
                                  {
                                      fp.FirmaID,
                                      FirmaAdi = fp.Firma.FirmaAdi,
                                      PersonelAdi = k.Ad + " " + k.Soyad,
                                      fp.Maas
                                  }).ToList();

            // Harcamalar (sadece aktif firmanın personeline bağlı)
            var raw = (from ph in db.PersonelHarcama
                       join fp in db.FirmaPersonel on ph.FirmaPersonelID equals fp.PersonelID
                       join k in db.Kullanici on fp.KullaniciID equals k.KullaniciID
                       join o2 in db.Otobus on ph.OtobusID equals o2.OtobusID into otobusJoin
                       from o in otobusJoin.DefaultIfEmpty()
                       where !firmaID.HasValue || fp.FirmaID == firmaID.Value
                       orderby ph.Tarih descending, ph.HarcamaID descending
                       select new
                       {
                           ph.HarcamaID,
                           ph.Tarih,
                           ph.HarcamaTuru,
                           ph.Tutar,
                           ph.Aciklama,
                           ph.HarcamaTipi,
                           ph.OtobusID,
                           OtobusPlaka = o.Plaka,
                           PersonelAdi = k.Ad + " " + k.Soyad,
                           fp.FirmaID,
                           FirmaAdi = fp.Firma.FirmaAdi
                       }).ToList();

            var model = new GiderAnaliziViewModel
            {
                FirmaAdi = firmaID.HasValue ? firmaAdi : "Tüm Firmalar",
                IsAdminView = !firmaID.HasValue
            };

            model.AktifPersonelSayisi = personelMaasRaw.Count;
            model.AylikPersonelUcretToplami = personelMaasRaw.Sum(x => x.Maas);
            model.PersonelMaaslari = personelMaasRaw.Select(x => new PersonelMaasItemViewModel
            {
                PersonelAdi = x.PersonelAdi,
                Maas = x.Maas
            }).ToList();

            foreach (var x in raw)
            {
                // HarcamaTipi: true=Kişisel (biz raporda "Firma Gideri"), false=Otobüs
                bool isFirmaGideri = x.HarcamaTipi;
                var kategori = isFirmaGideri
                    ? MapFirmaKategori(x.HarcamaTuru)
                    : MapOtobusKategori(x.HarcamaTuru);

                var item = new GiderKalemViewModel
                {
                    HarcamaID = x.HarcamaID,
                    Tarih = x.Tarih,
                    HarcamaTuru = x.HarcamaTuru,
                    Kategori = kategori,
                    Tutar = x.Tutar,
                    Aciklama = x.Aciklama,
                    OtobusID = x.OtobusID,
                    OtobusPlaka = string.IsNullOrEmpty(x.OtobusPlaka) ? "Otobüs yok/atanmadı" : x.OtobusPlaka,
                    PersonelAdi = x.PersonelAdi
                };

                model.ToplamGider += item.Tutar;

                if (isFirmaGideri)
                {
                    model.ToplamFirmaGideri += item.Tutar;
                    model.FirmaGiderleri.Add(item);
                    AddToDict(model.FirmaKategoriToplamlari, item.Kategori, item.Tutar);
                    AddToDict(model.KisiselPersonelToplamlari, item.PersonelAdi, item.Tutar);
                }
                else
                {
                    model.ToplamOtobusGideri += item.Tutar;
                    model.OtobusGiderleri.Add(item);
                    AddToDict(model.OtobusKategoriToplamlari, item.Kategori, item.Tutar);
                }
            }

            model.OtobusGiderAdet = model.OtobusGiderleri.Count;
            model.KisiselGiderAdet = model.FirmaGiderleri.Count;

            // Admin: firma bazlı özet tablo
            if (!firmaID.HasValue)
            {
                var maasByFirma = personelMaasRaw
                    .GroupBy(x => new { x.FirmaID, x.FirmaAdi })
                    .ToDictionary(g => g.Key.FirmaID, g => new
                    {
                        g.Key.FirmaAdi,
                        AktifPersonel = g.Count(),
                        MaasToplam = g.Sum(z => z.Maas)
                    });

                var harcamaByFirma = raw
                    .GroupBy(x => new { x.FirmaID, x.FirmaAdi })
                    .Select(g => new
                    {
                        g.Key.FirmaID,
                        g.Key.FirmaAdi,
                        HarcamaAdet = g.Count(),
                        Toplam = g.Sum(z => z.Tutar),
                        Otobus = g.Where(z => z.HarcamaTipi == false).Sum(z => z.Tutar),
                        Firma = g.Where(z => z.HarcamaTipi == true).Sum(z => z.Tutar)
                    })
                    .ToList();

                foreach (var g in harcamaByFirma.OrderByDescending(x => x.Toplam))
                {
                    decimal maasToplam = 0;
                    int aktifPersonel = 0;
                    if (maasByFirma.ContainsKey(g.FirmaID))
                    {
                        maasToplam = maasByFirma[g.FirmaID].MaasToplam;
                        aktifPersonel = maasByFirma[g.FirmaID].AktifPersonel;
                    }

                    model.FirmaOzetleri.Add(new FirmaGiderOzetViewModel
                    {
                        FirmaID = g.FirmaID,
                        FirmaAdi = g.FirmaAdi,
                        HarcamaAdet = g.HarcamaAdet,
                        ToplamGider = g.Toplam,
                        ToplamOtobusGideri = g.Otobus,
                        ToplamFirmaGideri = g.Firma,
                        AylikPersonelUcretToplami = maasToplam,
                        AktifPersonelSayisi = aktifPersonel
                    });
                }
            }

            return View(model);
        }

        // GET: /Raporlar/GelirAnalizi
        public ActionResult GelirAnalizi()
        {
            if (Session["KullaniciID"] == null)
                return RedirectToAction("Index", "Login");

            var rol = Session["Rol"] as string;
            if (rol != "FirmaYetkili" && rol != "Admin")
            {
                if (rol == "Kullanici") return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            int? firmaID = null;
            if (rol == "FirmaYetkili")
                firmaID = (int)Session["FirmaID"];

            string firmaAdi = null;
            if (firmaID.HasValue)
                firmaAdi = db.Firma.Where(f => f.FirmaID == firmaID.Value).Select(f => f.FirmaAdi).FirstOrDefault();

            // Ham bilet verisi (firma izolasyonlu)
            var raw = (from b in db.Bilet
                       join s in db.Sefer on b.SeferID equals s.SeferID
                       join o in db.Otobus on s.OtobusID equals o.OtobusID
                       join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                       join y in db.Yolcu on b.YolcuID equals y.YolcuID
                       join n1 in db.Sehirler on b.BaslangicSehirID equals n1.SehirID
                       join n2 in db.Sehirler on b.VarisSehirID equals n2.SehirID
                       where !firmaID.HasValue || o.FirmaID == firmaID.Value
                       select new
                       {
                           b.BiletID,
                           b.PNR,
                           b.SeferID,
                           b.BiletDurumu,
                           b.BiletFiyati,
                           b.KoltukNo,
                           b.IptalTarihi,
                           b.IptalNedeni,
                           o.OtobusID,
                           o.Plaka,
                           g.GuzergahAdi,
                           s.BaslangicTarihi,
                           s.KalkisZamani,
                           YolcuAdi = y.Ad + " " + y.Soyad,
                           Telefon = y.Telefon,
                           Nereden = n1.Sehir,
                           Nereye = n2.Sehir
                       }).ToList();

            var model = new GelirAnaliziViewModel
            {
                FirmaAdi = firmaAdi
            };

            // Yardımcı: koltuk bazlı yolcu sayısı
            Func<string, int> seatCount = CountSeatsFromKoltukNo;

            // A (Net): aktif (koltuk bazlı)
            model.NetYolcuSayisi = raw.Where(x => x.BiletDurumu == true).Sum(x => seatCount(x.KoltukNo));
            model.NetGelir = raw.Where(x => x.BiletDurumu == true).Sum(x => x.BiletFiyati);

            // B (Brüt): tümü (koltuk bazlı)
            model.BrutYolcuSayisi = raw.Sum(x => seatCount(x.KoltukNo));
            model.BrutGelir = raw.Sum(x => x.BiletFiyati);

            // İptal
            model.IptalAdet = raw.Count(x => x.BiletDurumu == false);
            model.IptalTutar = raw.Where(x => x.BiletDurumu == false).Sum(x => x.BiletFiyati);

            // İptal detay listesi (modal için)
            model.IptalDetaylari = raw
                .Where(x => x.BiletDurumu == false)
                .OrderByDescending(x => x.IptalTarihi)
                .ThenByDescending(x => x.BiletID)
                .Select(x => new IptalDetayViewModel
                {
                    BiletID = x.BiletID,
                    PNR = x.PNR,
                    YolcuAdi = x.YolcuAdi,
                    Telefon = x.Telefon,
                    Plaka = x.Plaka,
                    GuzergahAdi = x.GuzergahAdi,
                    SeferTarihi = x.BaslangicTarihi,
                    KalkisZamani = x.KalkisZamani,
                    KoltukNo = x.KoltukNo,
                    Nereden = x.Nereden,
                    Nereye = x.Nereye,
                    BiletFiyati = x.BiletFiyati,
                    IptalTarihi = x.IptalTarihi,
                    IptalNedeni = x.IptalNedeni
                }).ToList();

            // Otobüs bazlı
            var byBus = raw
                .GroupBy(x => new { x.OtobusID, x.Plaka })
                .OrderBy(g => g.Key.Plaka)
                .ToList();

            foreach (var g in byBus)
            {
                var bus = new GelirOtobusSatirViewModel
                {
                    OtobusID = g.Key.OtobusID,
                    Plaka = g.Key.Plaka,
                    SeferSayisi = g.Select(x => x.SeferID).Distinct().Count(),
                    YolcuSayisiBrut = g.Sum(x => seatCount(x.KoltukNo)),
                    YolcuSayisiNet = g.Where(x => x.BiletDurumu == true).Sum(x => seatCount(x.KoltukNo)),
                    BrutGelir = g.Sum(x => x.BiletFiyati),
                    NetGelir = g.Where(x => x.BiletDurumu == true).Sum(x => x.BiletFiyati),
                    IptalAdet = g.Count(x => x.BiletDurumu == false),
                    IptalTutar = g.Where(x => x.BiletDurumu == false).Sum(x => x.BiletFiyati)
                };

                model.OtobusBazli.Add(bus);
            }

            return View(model);
        }

        private static int CountSeatsFromKoltukNo(string koltukNo)
        {
            if (string.IsNullOrWhiteSpace(koltukNo))
                return 0;

            // "5, 6,7" -> 3 / "5;6;7" -> 3 / "5 6 7" -> 3
            return koltukNo
                .Split(new[] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => (x ?? "").Trim())
                .Count(x => x.Length > 0);
        }

        private static void AddToDict(Dictionary<string, decimal> dict, string key, decimal value)
        {
            if (string.IsNullOrWhiteSpace(key)) key = "Diğer";
            decimal current;
            if (!dict.TryGetValue(key, out current))
                current = 0;
            dict[key] = current + value;
        }

        private static string MapOtobusKategori(string harcamaTuru)
        {
            var s = (harcamaTuru ?? "").ToLowerInvariant();

            if (s.Contains("yakıt") || s.Contains("yakit") || s.Contains("mazot") || s.Contains("benzin"))
                return "Yakıt";
            if (s.Contains("yiyecek") || s.Contains("içecek") || s.Contains("icecek") || s.Contains("yemek") || s.Contains("cola") || s.Contains("fanta"))
                return "Yiyecek / İçecek";
            if (s.Contains("temizlik"))
                return "Temizlik";
            if (s.Contains("bakım") || s.Contains("bakim") || s.Contains("onarım") || s.Contains("onarim") || s.Contains("servis"))
                return "Bakım";

            return "Diğer";
        }

        private static string MapFirmaKategori(string harcamaTuru)
        {
            var s = (harcamaTuru ?? "").ToLowerInvariant();

            if (s.Contains("personel") || s.Contains("maaş") || s.Contains("maas") || s.Contains("prim"))
                return "Personel";
            if (s.Contains("ofis") || s.Contains("kira") || s.Contains("elektrik") || s.Contains("su") || s.Contains("internet"))
                return "Ofis";

            return "Diğer harcamalar";
        }
    }
}


