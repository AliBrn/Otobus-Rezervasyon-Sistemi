using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using BuSefer.Infrastructure;

namespace BuSefer.Controllers
{
    /*
     * PERSONEL PANELİ (Çalışan ve Sürücü)
     * - Sadece giriş yapan personelin KENDİ bilgileri gösterilir
     * - Başka personelin bilgisi, maaşı veya listesi gösterilmez
     * - Profil (telefon, e-posta) ve şifre düzenleme: Ayarlar/Index
     * - ŞOFÖR: kendi seferlerini görür; "Yolcular" sayfasında yolcu listesi, durak planı,
     *   yoklama (BindiMi) ve gecikme bildirimi vardır. Yoklama kalkıştan 3 saat önce açılır,
     *   varıştan 2 saat sonra kapanır. Şoför başka seferin listesini açamaz.
     * - YAZIHANE de bu paneli kendi bilgileri için kullanır; satış işleri Bilet/Index'tedir.
     */
    public class PersonelPanelController : Controller
    {
        private readonly BuSeferEntities db = new BuSeferEntities();

        // Personel paneli: çalışan/şoför/yazıhane kendi bilgilerini, harcamalarını ve (şoförse) seferlerini görür.
        public ActionResult Index()
        {
            if (Session["KullaniciID"] == null)
                return RedirectToAction("Index", "Login");

            var rol = Session["Rol"] as string;
            if (rol == "FirmaYetkili") return RedirectToAction("Index", "FirmaYetkili");
            if (rol == "Admin") return RedirectToAction("Index", "Admin");
            if ((rol != "Personel" && rol != "Yazihane") || Session["PersonelID"] == null)
                return RedirectToAction("Index", "Anasayfa");

            var personelId = Convert.ToInt32(Session["PersonelID"]);
            var personel = db.FirmaPersonel.FirstOrDefault(fp => fp.PersonelID == personelId && fp.AktifMi);
            if (personel == null)
            {
                // Personel pasif yapılmışsa oturumu kapat
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }

            var kullanici = db.Kullanici.FirstOrDefault(k => k.KullaniciID == personel.KullaniciID);
            var firma = db.Firma.FirstOrDefault(f => f.FirmaID == personel.FirmaID);

            ViewBag.AdSoyad = kullanici != null ? (kullanici.Ad + " " + kullanici.Soyad) : "";
            ViewBag.Telefon = kullanici != null ? kullanici.Telefon : "";
            ViewBag.Email = kullanici != null ? kullanici.Email : "";
            ViewBag.KullaniciAdi = kullanici != null ? kullanici.KullaniciAdi : "";
            ViewBag.FirmaAdi = firma != null ? firma.FirmaAdi : "";
            ViewBag.YetkiTipi = YetkiTipleri.Aciklama(personel.YetkiTipi);
            ViewBag.SurucuMu = personel.YetkiTipi == YetkiTipleri.Surucu;

            // Sürücünün varsayılan otobüsü
            var otobus = db.Otobus
                .Where(o => o.SurucuID == personelId && o.Sil == true)
                .Select(o => new { o.OtobusID, o.Plaka, o.OtobusDurumu, Model = o.OtobusModel.Marka + " " + o.OtobusModel.ModelAdi, o.OtobusModel.KoltukSayisi })
                .FirstOrDefault();
            ViewBag.OtobusVar = otobus != null;
            if (otobus != null)
            {
                ViewBag.OtobusPlaka = otobus.Plaka;
                ViewBag.OtobusModel = otobus.Model;
                ViewBag.OtobusKoltuk = otobus.KoltukSayisi;
                ViewBag.OtobusDurum = otobus.OtobusDurumu == OtobusStatusService.Seferde ? "Seferde"
                                    : otobus.OtobusDurumu == OtobusStatusService.Bakimda ? "Bakımda" : "Dinlenmede";
            }

            // Yaklaşan seferler: sefere özel atanmışsa o, değilse kendi otobüsünün seferleri
            var bugun = DateTime.Today;
            int? otobusId = otobus != null ? (int?)otobus.OtobusID : null;
            // Yoldaki (kalkmış, henüz varmamış) seferler de görünür; iptal/tamamlanan görünmez
            var simdi = DateTime.Now;
            var dun = bugun.AddDays(-2);
            ViewBag.Seferler = db.Sefer
                .Where(s => s.BaslangicTarihi >= dun && s.Durum == SeferDurumlari.Aktif &&
                            (s.SurucuID == personelId || (s.SurucuID == null && otobusId.HasValue && s.OtobusID == otobusId.Value)))
                .OrderBy(s => s.BaslangicTarihi).ThenBy(s => s.KalkisZamani)
                .Take(20)
                .ToList()
                .Select(s => new
                {
                    s,
                    Kalkis = SeferPlanlayici.KalkisZamani(s),
                    Varis = SeferPlanlayici.VarisZamani(s, s.Guzergah != null ? s.Guzergah.SureSaat : 0)
                })
                .Where(x => x.Varis >= simdi)
                .Take(10)
                .Select(x => new System.Collections.Generic.Dictionary<string, string>
                {
                    { "SeferID", x.s.SeferID.ToString() },
                    { "Tarih", x.Kalkis.ToString("dd.MM.yyyy") },
                    { "Saat", x.Kalkis.ToString("HH:mm") },
                    { "Varis", x.Varis.ToString("dd.MM.yyyy HH:mm") },
                    { "Gecikme", x.s.GecikmeDakika.ToString() },
                    { "Guzergah", x.s.Guzergah != null ? x.s.Guzergah.GuzergahAdi : "" },
                    { "Plaka", x.s.Otobus != null ? x.s.Otobus.Plaka : "" },
                    { "YolcuSayisi", db.Bilet.Count(b => b.SeferID == x.s.SeferID && b.BiletDurumu).ToString() },
                    // Gecikme bildirimi: kalkışa 12 saatten az kalmış veya yoldaki sefer
                    { "GecikmeBildirilebilir", (x.Kalkis <= simdi.AddHours(12)) ? "1" : "0" }
                })
                .ToList();

            // Kendi harcamaları (son 20)
            var harcamalar = db.PersonelHarcama
                .Where(h => h.FirmaPersonelID == personelId)
                .OrderByDescending(h => h.Tarih)
                .Take(20)
                .ToList();
            ViewBag.Harcamalar = harcamalar;
            ViewBag.HarcamaToplam = db.PersonelHarcama
                .Where(h => h.FirmaPersonelID == personelId)
                .Select(h => (decimal?)h.Tutar)
                .Sum() ?? 0m;

            return View();
        }

        // Şoför, yoldaki/yaklaşan seferi için gecikme bildirir:
        // varış saati uzar, yönetici/yazıhane sefer listesinde uyarı görür.
        [HttpPost]
        public JsonResult GecikmeBildir(int SeferID, int Dakika)
        {
            if (Session["KullaniciID"] == null || Session["PersonelID"] == null || (Session["Rol"] as string) != "Personel")
                return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });

            var personelId = Convert.ToInt32(Session["PersonelID"]);
            var personel = db.FirmaPersonel.FirstOrDefault(fp => fp.PersonelID == personelId && fp.AktifMi);
            if (personel == null || personel.YetkiTipi != YetkiTipleri.Surucu)
                return Json(new { success = false, message = "Gecikmeyi sadece seferin şoförü bildirebilir." });
            if (Dakika < 5 || Dakika > 1440)
                return Json(new { success = false, message = "Gecikme 5 ile 1440 dakika arasında olmalı." });

            var sefer = db.Sefer.Find(SeferID);
            if (sefer == null || sefer.Durum != SeferDurumlari.Aktif)
                return Json(new { success = false, message = "Aktif sefer bulunamadı." });
            var otobus = db.Otobus.Find(sefer.OtobusID);
            var surucuId = sefer.SurucuID ?? (otobus != null ? otobus.SurucuID : null);
            if (surucuId != personelId)
                return Json(new { success = false, message = "Bu seferin şoförü siz değilsiniz." });

            var simdi = DateTime.Now;
            var sure = sefer.Guzergah != null ? sefer.Guzergah.SureSaat : 0;
            var kalkis = SeferPlanlayici.KalkisZamani(sefer);
            var varis = SeferPlanlayici.VarisZamani(sefer, sure);
            if (kalkis > simdi.AddHours(12) || varis < simdi.AddHours(-1))
                return Json(new { success = false, message = "Gecikme sadece yoldaki veya 12 saat içinde kalkacak sefer için bildirilir." });

            sefer.GecikmeDakika += Dakika;
            sefer.VarisZamani = varis.AddMinutes(Dakika);
            db.SaveChanges();

            var mesaj = "Gecikme bildirildi. Yeni tahmini varış: " + sefer.VarisZamani.Value.ToString("dd.MM.yyyy HH:mm") + ".";

            // Sonraki seferde dinlenme kısalıyor mu?
            var otobusId = sefer.OtobusID;
            var sonraki = db.Sefer
                .Where(s => s.Durum == SeferDurumlari.Aktif && s.SeferID != SeferID && s.BaslangicTarihi >= sefer.BaslangicTarihi
                            && (s.OtobusID == otobusId || s.SurucuID == personelId))
                .ToList()
                .Where(s => SeferPlanlayici.KalkisZamani(s) > kalkis)
                .OrderBy(s => SeferPlanlayici.KalkisZamani(s))
                .FirstOrDefault();
            if (sonraki != null)
            {
                var dinlenme = (SeferPlanlayici.KalkisZamani(sonraki) - sefer.VarisZamani.Value).TotalHours;
                if (dinlenme < SeferPlanlayici.UyariDinlenmeSaat)
                    mesaj += string.Format(" Dikkat: sonraki sefere ({0:dd.MM HH:mm}) dinlenme {1:0.#} saate düştü, yönetici bilgilendirildi.",
                        SeferPlanlayici.KalkisZamani(sonraki), Math.Max(0, dinlenme));
            }
            return Json(new { success = true, message = mesaj });
        }

        // ===================== ŞOFÖR: SEFER YOLCU LİSTESİ VE YOKLAMA =====================
        public class ManifestSatir
        {
            public int BiletID { get; set; }
            public string KoltukNo { get; set; }
            public string PNR { get; set; }
            public int BaslangicSehirID { get; set; }
            public int VarisSehirID { get; set; }
            public bool BindiMi { get; set; }
            public DateTime? BinisZamani { get; set; }
            public string SatisKanali { get; set; }
            public string Ad { get; set; }
            public string Soyad { get; set; }
            public string Telefon { get; set; }
            public string Cinsiyet { get; set; }
            public string Binis { get; set; }
            public string Inis { get; set; }
            public int KoltukSira { get; set; }
        }

        public class DurakSatir
        {
            public int SehirID { get; set; }
            public string Sehir { get; set; }
            public DateTime Saat { get; set; }
            public int Binecek { get; set; }
            public int Inecek { get; set; }
            public int Bindi { get; set; }
        }

        public class SeferManifest
        {
            public int SeferID { get; set; }
            public string Guzergah { get; set; }
            public string Plaka { get; set; }
            public string FirmaAdi { get; set; }
            public DateTime Kalkis { get; set; }
            public DateTime Varis { get; set; }
            public int GecikmeDakika { get; set; }
            public int KoltukSayisi { get; set; }
            public bool YoklamaAcik { get; set; }
            public bool GecikmeBildirilebilir { get; set; }
            public List<DurakSatir> Duraklar { get; set; }
            public List<ManifestSatir> Yolcular { get; set; }
        }

        // Giriş yapan sürücünün bu seferin şoförü olup olmadığını kontrol eder
        private Sefer SoforunSeferi(int seferId, out string hata)
        {
            hata = null;
            if (Session["KullaniciID"] == null || Session["PersonelID"] == null || (Session["Rol"] as string) != "Personel")
            { hata = "Bu işlem için yetkiniz bulunmamaktadır."; return null; }
            var personelId = Convert.ToInt32(Session["PersonelID"]);
            var personel = db.FirmaPersonel.FirstOrDefault(fp => fp.PersonelID == personelId && fp.AktifMi);
            if (personel == null || personel.YetkiTipi != YetkiTipleri.Surucu)
            { hata = "Yolcu listesini sadece seferin şoförü görebilir."; return null; }
            var sefer = db.Sefer.Find(seferId);
            if (sefer == null) { hata = "Sefer bulunamadı."; return null; }
            var otobus = db.Otobus.Find(sefer.OtobusID);
            var surucuId = sefer.SurucuID ?? (otobus != null ? otobus.SurucuID : null);
            if (surucuId != personelId) { hata = "Bu seferin şoförü siz değilsiniz."; return null; }
            return sefer;
        }

        private static bool YoklamaZamani(DateTime kalkis, DateTime varis)
        {
            var simdi = DateTime.Now;
            return simdi >= kalkis.AddHours(-3) && simdi <= varis.AddHours(2);
        }

        // ŞOFÖR: Seferin yolcu listesi (manifest) ve durak planı. Yalnızca o seferin şoförü açabilir.
        public ActionResult Yolcular(int id)
        {
            string hata;
            var sefer = SoforunSeferi(id, out hata);
            if (sefer == null)
            {
                TempData["Uyari"] = hata;
                return RedirectToAction("Index");
            }

            var sure = sefer.Guzergah != null ? sefer.Guzergah.SureSaat : 0;
            var kalkis = SeferPlanlayici.KalkisZamani(sefer);
            var varis = SeferPlanlayici.VarisZamani(sefer, sure);
            var duraklar = FiyatServisi.Duraklar(db, sefer.GuzergahID);
            var saatler = DurakSaatleri.Hesapla(duraklar, kalkis, varis);
            var adlar = db.Sehirler.Where(s => duraklar.Contains(s.SehirID)).ToDictionary(s => s.SehirID, s => s.Sehir);

            var yolcular = db.Database.SqlQuery<ManifestSatir>(
                "SELECT b.BiletID, b.KoltukNo, b.PNR, b.BaslangicSehirID, b.VarisSehirID, b.BindiMi, b.BinisZamani, b.SatisKanali, " +
                "y.Ad, y.Soyad, y.Telefon, y.Cinsiyet, CAST(NULL AS NVARCHAR(50)) AS Binis, CAST(NULL AS NVARCHAR(50)) AS Inis, 0 AS KoltukSira " +
                "FROM dbo.Bilet b JOIN dbo.Yolcu y ON y.YolcuID = b.YolcuID WHERE b.SeferID = @p0 AND b.BiletDurumu = 1", id).ToList();
            var sira = duraklar.Select((s, i) => new { s, i }).GroupBy(x => x.s).ToDictionary(g => g.Key, g => g.First().i);
            foreach (var y in yolcular)
            {
                y.Binis = adlar.ContainsKey(y.BaslangicSehirID) ? adlar[y.BaslangicSehirID] : (db.Sehirler.Find(y.BaslangicSehirID)?.Sehir ?? "-");
                y.Inis = adlar.ContainsKey(y.VarisSehirID) ? adlar[y.VarisSehirID] : (db.Sehirler.Find(y.VarisSehirID)?.Sehir ?? "-");
                int k; y.KoltukSira = int.TryParse((y.KoltukNo ?? "").Split(',')[0], out k) ? k : 999;
            }
            yolcular = yolcular
                .OrderBy(y => sira.ContainsKey(y.BaslangicSehirID) ? sira[y.BaslangicSehirID] : -1)
                .ThenBy(y => y.KoltukSira).ToList();

            var simdi = DateTime.Now;
            var model = new SeferManifest
            {
                SeferID = sefer.SeferID,
                Guzergah = sefer.Guzergah != null ? sefer.Guzergah.GuzergahAdi : "",
                Plaka = sefer.Otobus != null ? sefer.Otobus.Plaka : "",
                FirmaAdi = sefer.Otobus != null && sefer.Otobus.Firma != null ? sefer.Otobus.Firma.FirmaAdi : "",
                Kalkis = kalkis,
                Varis = varis,
                GecikmeDakika = sefer.GecikmeDakika,
                KoltukSayisi = sefer.Otobus != null && sefer.Otobus.OtobusModel != null ? sefer.Otobus.OtobusModel.KoltukSayisi : 0,
                YoklamaAcik = sefer.Durum == SeferDurumlari.Aktif && YoklamaZamani(kalkis, varis),
                GecikmeBildirilebilir = sefer.Durum == SeferDurumlari.Aktif && kalkis <= simdi.AddHours(12) && varis >= simdi.AddHours(-1),
                Yolcular = yolcular,
                Duraklar = duraklar.Select((s, i) => new DurakSatir
                {
                    SehirID = s,
                    Sehir = adlar.ContainsKey(s) ? adlar[s] : s.ToString(),
                    Saat = i < saatler.Count ? saatler[i] : kalkis,
                    Binecek = yolcular.Count(y => y.BaslangicSehirID == s),
                    Inecek = yolcular.Count(y => y.VarisSehirID == s),
                    Bindi = yolcular.Count(y => y.BaslangicSehirID == s && y.BindiMi)
                }).ToList()
            };
            return View(model);
        }

        // Şoför yolcunun otobüse bindiğini işaretler / geri alır
        [HttpPost]
        public JsonResult Yoklama(int BiletID, bool Bindi)
        {
            var seferId = db.Bilet.Where(b => b.BiletID == BiletID && b.BiletDurumu).Select(b => (int?)b.SeferID).FirstOrDefault();
            if (!seferId.HasValue) return Json(new { success = false, message = "Bilet bulunamadı." });
            string hata;
            var sefer = SoforunSeferi(seferId.Value, out hata);
            if (sefer == null) return Json(new { success = false, message = hata });
            var sure = sefer.Guzergah != null ? sefer.Guzergah.SureSaat : 0;
            if (sefer.Durum != SeferDurumlari.Aktif || !YoklamaZamani(SeferPlanlayici.KalkisZamani(sefer), SeferPlanlayici.VarisZamani(sefer, sure)))
                return Json(new { success = false, message = "Yoklama kalkıştan 3 saat önce açılır, varıştan 2 saat sonra kapanır." });

            db.Database.ExecuteSqlCommand("UPDATE dbo.Bilet SET BindiMi = @p0, BinisZamani = @p1 WHERE BiletID = @p2",
                Bindi, Bindi ? (object)DateTime.Now : DBNull.Value, BiletID);
            return Json(new { success = true, saat = Bindi ? DateTime.Now.ToString("HH:mm") : "" });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
