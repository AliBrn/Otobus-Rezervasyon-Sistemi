using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using BuSefer.Infrastructure;

namespace BuSefer.Controllers
{
    // İndirim kuponları ve sadık yolcu indirimi yönetimi (firma yöneticisi; admin firma seçerek)
    public class IndirimController : Controller
    {
        BuSeferEntities db = new BuSeferEntities();

        private string Rol { get { return Session["Rol"] as string; } }
        private bool YoneticiMi { get { return Session["KullaniciID"] != null && (Rol == "Admin" || Rol == "FirmaYetkili"); } }

        private JsonResult Sonuc(bool ok, string mesaj, object data = null)
        {
            return Json(new { success = ok, message = mesaj, data }, JsonRequestBehavior.AllowGet);
        }

        // Firma yöneticisi kendi firması; admin istekteki firma
        private int? Firma(int? istenen)
        {
            if (Rol == "FirmaYetkili") return Session["FirmaID"] as int?;
            if (Rol == "Admin") return istenen ?? db.Firma.Where(f => f.Sil == true).OrderBy(f => f.FirmaAdi).Select(f => (int?)f.FirmaID).FirstOrDefault();
            return null;
        }

        private static bool SayiOku(string s, out decimal d)
        {
            return decimal.TryParse((s ?? "").Trim().Replace(" ", "").Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out d);
        }

        // İndirim ve kupon yönetimi sayfası (firma yöneticisi kendi firması, Admin seçili firma için).
        public ActionResult Index(int? FirmaID)
        {
            if (Session["KullaniciID"] == null) return RedirectToAction("Index", "Login");
            if (!YoneticiMi) return RedirectToAction("Index", Rol == "Kullanici" ? "Anasayfa" : "Login");
            var fid = Firma(FirmaID);
            if (!fid.HasValue) return RedirectToAction("Index", "Login");

            ViewBag.FirmaID = fid.Value;
            ViewBag.Kuponlar = IndirimServisi.Kuponlar(db, fid.Value);
            ViewBag.Kurallar = IndirimServisi.Kurallar(db, fid.Value);
            ViewBag.IndirimliBilet = db.Database.SqlQuery<int>(
                "SELECT COUNT(*) FROM dbo.Bilet b JOIN dbo.Sefer s ON s.SeferID = b.SeferID JOIN dbo.Otobus o ON o.OtobusID = s.OtobusID WHERE o.FirmaID = @f AND b.IndirimTutari > 0 AND b.BiletDurumu = 1",
                new SqlParameter("@f", fid.Value)).First();
            ViewBag.ToplamIndirim = db.Database.SqlQuery<decimal?>(
                "SELECT SUM(b.IndirimTutari) FROM dbo.Bilet b JOIN dbo.Sefer s ON s.SeferID = b.SeferID JOIN dbo.Otobus o ON o.OtobusID = s.OtobusID WHERE o.FirmaID = @f AND b.BiletDurumu = 1",
                new SqlParameter("@f", fid.Value)).First() ?? 0m;
            ViewBag.FirmaListesi = Rol == "Admin"
                ? FirmaSecenekleri.Liste(db).Select(f => new SelectListItem { Value = f.FirmaID.ToString(), Text = f.Etiket, Selected = f.FirmaID == fid }).ToList()
                : null;
            return View();
        }

        // Kupon kodu ekler veya günceller (yüzde / sabit tutar, tarih aralığı, kullanım limiti).
        [HttpPost]
        public JsonResult KuponKaydet(int? KuponID, int? FirmaID, string Kod, string Aciklama, byte IndirimTipi, string IndirimDegeri,
            string MinTutar, DateTime? BaslangicTarihi, DateTime? BitisTarihi, int? KullanimLimiti, bool AktifMi = true)
        {
            if (!YoneticiMi) return Sonuc(false, "Bu işlem için yetkiniz yok.");
            var fid = Firma(FirmaID);
            if (!fid.HasValue) return Sonuc(false, "Firma bulunamadı.");

            var kod = (Kod ?? "").Trim().ToUpperInvariant();
            if (kod.Length < 3 || kod.Length > 30 || !kod.All(ch => char.IsLetterOrDigit(ch) || ch == '-' || ch == '_'))
                return Sonuc(false, "Kupon kodu 3-30 karakter olmalı; harf, rakam, - ve _ kullanılabilir. Örn: YILBASI25");
            if (IndirimTipi != IndirimServisi.Yuzde && IndirimTipi != IndirimServisi.Tutar) return Sonuc(false, "İndirim tipini seçin.");
            decimal deger;
            if (!SayiOku(IndirimDegeri, out deger) || deger <= 0) return Sonuc(false, "İndirim değerini girin.");
            if (IndirimTipi == IndirimServisi.Yuzde && deger > 100) return Sonuc(false, "Yüzde indirim 100'den büyük olamaz.");
            decimal min = 0;
            if (!string.IsNullOrWhiteSpace(MinTutar) && (!SayiOku(MinTutar, out min) || min < 0)) return Sonuc(false, "En az bilet tutarını sayı olarak girin.");
            var bas = (BaslangicTarihi ?? DateTime.Today).Date;
            var bit = (BitisTarihi ?? DateTime.Today.AddMonths(1)).Date.AddDays(1).AddSeconds(-1);
            if (bit < bas) return Sonuc(false, "Bitiş tarihi başlangıçtan önce olamaz.");
            if (KullanimLimiti.HasValue && KullanimLimiti.Value <= 0) KullanimLimiti = null;

            var ayni = db.Database.SqlQuery<int>("SELECT COUNT(*) FROM dbo.IndirimKuponu WHERE FirmaID = @f AND Kod = @k AND KuponID <> @id",
                new SqlParameter("@f", fid.Value), new SqlParameter("@k", kod), new SqlParameter("@id", KuponID ?? 0)).First();
            if (ayni > 0) return Sonuc(false, kod + " kodu zaten var.");

            var p = new object[]
            {
                new SqlParameter("@f", fid.Value), new SqlParameter("@k", kod),
                new SqlParameter("@a", (object)(string.IsNullOrWhiteSpace(Aciklama) ? null : Aciklama.Trim()) ?? DBNull.Value),
                new SqlParameter("@t", IndirimTipi), new SqlParameter("@d", deger),
                new SqlParameter("@m", min > 0 ? (object)min : DBNull.Value),
                new SqlParameter("@b", bas), new SqlParameter("@e", bit),
                new SqlParameter("@l", (object)KullanimLimiti ?? DBNull.Value), new SqlParameter("@ak", AktifMi),
                new SqlParameter("@id", KuponID ?? 0)
            };
            if (KuponID.HasValue && KuponID.Value > 0)
            {
                var n = db.Database.ExecuteSqlCommand(@"UPDATE dbo.IndirimKuponu SET Kod=@k, Aciklama=@a, IndirimTipi=@t, IndirimDegeri=@d, MinTutar=@m,
                    BaslangicTarihi=@b, BitisTarihi=@e, KullanimLimiti=@l, AktifMi=@ak WHERE KuponID=@id AND FirmaID=@f", p);
                return n > 0 ? Sonuc(true, kod + " kuponu güncellendi.") : Sonuc(false, "Kupon bulunamadı.");
            }
            db.Database.ExecuteSqlCommand(@"INSERT INTO dbo.IndirimKuponu (FirmaID, Kod, Aciklama, IndirimTipi, IndirimDegeri, MinTutar, BaslangicTarihi, BitisTarihi, KullanimLimiti, AktifMi)
                VALUES (@f, @k, @a, @t, @d, @m, @b, @e, @l, @ak)", p);
            return Sonuc(true, kod + " kuponu oluşturuldu.");
        }

        // Kuponu aktif/pasif yapar.
        [HttpPost]
        public JsonResult KuponAktiflik(int KuponID, bool AktifMi, int? FirmaID)
        {
            if (!YoneticiMi) return Sonuc(false, "Bu işlem için yetkiniz yok.");
            var fid = Firma(FirmaID);
            var n = db.Database.ExecuteSqlCommand("UPDATE dbo.IndirimKuponu SET AktifMi=@a WHERE KuponID=@id AND FirmaID=@f",
                new SqlParameter("@a", AktifMi), new SqlParameter("@id", KuponID), new SqlParameter("@f", fid ?? 0));
            return n > 0 ? Sonuc(true, AktifMi ? "Kupon aktif edildi." : "Kupon pasif yapıldı.") : Sonuc(false, "Kupon bulunamadı.");
        }

        // Kuponu siler; biletlerde kullanılmışsa silinmez (pasif yapılabilir).
        [HttpPost]
        public JsonResult KuponSil(int KuponID, int? FirmaID)
        {
            if (!YoneticiMi) return Sonuc(false, "Bu işlem için yetkiniz yok.");
            var fid = Firma(FirmaID);
            var kullanildi = db.Database.SqlQuery<int>("SELECT COUNT(*) FROM dbo.Bilet WHERE KuponID=@id", new SqlParameter("@id", KuponID)).First();
            if (kullanildi > 0) return Sonuc(false, "Bu kupon " + kullanildi + " bilette kullanıldı, silinemez. Pasif yapabilirsiniz.");
            var n = db.Database.ExecuteSqlCommand("DELETE FROM dbo.IndirimKuponu WHERE KuponID=@id AND FirmaID=@f", new SqlParameter("@id", KuponID), new SqlParameter("@f", fid ?? 0));
            return n > 0 ? Sonuc(true, "Kupon silindi.") : Sonuc(false, "Kupon bulunamadı.");
        }

        // Sadık yolcu kuralı ekler/günceller (ör. 30 günde 3 sefer yapana %10 indirim).
        [HttpPost]
        public JsonResult KuralKaydet(int? KuralID, int? FirmaID, string Ad, int GerekenSefer, int GunSayisi, byte IndirimTipi, string IndirimDegeri, bool AktifMi = true)
        {
            if (!YoneticiMi) return Sonuc(false, "Bu işlem için yetkiniz yok.");
            var fid = Firma(FirmaID);
            if (!fid.HasValue) return Sonuc(false, "Firma bulunamadı.");
            var ad = (Ad ?? "").Trim();
            if (ad.Length == 0) ad = "Sadık yolcu indirimi";
            if (ad.Length > 100) return Sonuc(false, "Ad en fazla 100 karakter olabilir.");
            if (GerekenSefer < 1 || GerekenSefer > 100) return Sonuc(false, "Gereken yolculuk sayısı 1-100 arası olmalı.");
            if (GunSayisi < 1 || GunSayisi > 730) return Sonuc(false, "Gün sayısı 1-730 arası olmalı.");
            if (IndirimTipi != IndirimServisi.Yuzde && IndirimTipi != IndirimServisi.Tutar) return Sonuc(false, "İndirim tipini seçin.");
            decimal deger;
            if (!SayiOku(IndirimDegeri, out deger) || deger <= 0) return Sonuc(false, "İndirim değerini girin.");
            if (IndirimTipi == IndirimServisi.Yuzde && deger > 100) return Sonuc(false, "Yüzde indirim 100'den büyük olamaz.");

            var p = new object[]
            {
                new SqlParameter("@f", fid.Value), new SqlParameter("@ad", ad), new SqlParameter("@g", GerekenSefer), new SqlParameter("@gun", GunSayisi),
                new SqlParameter("@t", IndirimTipi), new SqlParameter("@d", deger), new SqlParameter("@ak", AktifMi), new SqlParameter("@id", KuralID ?? 0)
            };
            if (KuralID.HasValue && KuralID.Value > 0)
            {
                var n = db.Database.ExecuteSqlCommand("UPDATE dbo.SadakatKurali SET Ad=@ad, GerekenSefer=@g, GunSayisi=@gun, IndirimTipi=@t, IndirimDegeri=@d, AktifMi=@ak WHERE KuralID=@id AND FirmaID=@f", p);
                return n > 0 ? Sonuc(true, "Kural güncellendi.") : Sonuc(false, "Kural bulunamadı.");
            }
            db.Database.ExecuteSqlCommand("INSERT INTO dbo.SadakatKurali (FirmaID, Ad, GerekenSefer, GunSayisi, IndirimTipi, IndirimDegeri, AktifMi) VALUES (@f, @ad, @g, @gun, @t, @d, @ak)", p);
            return Sonuc(true, "Sadık yolcu kuralı oluşturuldu.");
        }

        // Sadık yolcu kuralını siler.
        [HttpPost]
        public JsonResult KuralSil(int KuralID, int? FirmaID)
        {
            if (!YoneticiMi) return Sonuc(false, "Bu işlem için yetkiniz yok.");
            var fid = Firma(FirmaID);
            var n = db.Database.ExecuteSqlCommand("DELETE FROM dbo.SadakatKurali WHERE KuralID=@id AND FirmaID=@f", new SqlParameter("@id", KuralID), new SqlParameter("@f", fid ?? 0));
            return n > 0 ? Sonuc(true, "Kural silindi.") : Sonuc(false, "Kural bulunamadı.");
        }

        // Bilet satışında önizleme: yönetici, yazıhane ve admin; firma seferden alınır
        [HttpGet]
        public JsonResult Hesapla(int SeferID, string Tutar, string KuponKodu, int? YolcuID, string TC)
        {
            if (Session["KullaniciID"] == null || !(Rol == "Admin" || Rol == "FirmaYetkili" || Rol == "Yazihane"))
                return Sonuc(false, "Yetkisiz.");
            var sefer = db.Sefer.Find(SeferID);
            if (sefer == null) return Sonuc(false, "Sefer bulunamadı.");
            var firmaId = sefer.Otobus.FirmaID;
            if (Rol != "Admin" && (Session["FirmaID"] as int?) != firmaId) return Sonuc(false, "Sefer bulunamadı.");
            decimal tutar;
            if (!SayiOku(Tutar, out tutar) || tutar <= 0) return Sonuc(false, "Önce bilet fiyatını girin.");
            if (string.IsNullOrWhiteSpace(TC) && YolcuID.HasValue) TC = db.Yolcu.Find(YolcuID.Value)?.TCNo;
            var s = IndirimServisi.Uygula(db, firmaId, tutar, KuponKodu, TC, YolcuID);
            return Sonuc(true, null, new { s.Tutar, s.Indirim, s.Odenecek, s.Aciklama, s.KuponHatasi, s.Notlar });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
