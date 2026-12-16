using System;
using System.Linq;
using System.Web.Mvc;
using BuSefer.Models;
using BuSefer.Infrastructure;

namespace BuSefer.Controllers
{
    /*
     * AYARLAR CONTROLLER - Panel kullanıcılarının hesap ayarları
     * - Admin, firma yöneticisi, personel (çalışan/şoför) ve yazıhane kendi ad, soyad, telefon,
     *   e-posta, kullanıcı adı ve şifresini buradan değiştirir.
     * - Müşteriler (Kullanici rolü) bu sayfayı kullanmaz; Anasayfa/Profilim'e yönlendirilir.
     * - Şifre değiştirirken mevcut şifre BCrypt ile doğrulanır, yeni şifre hashlenerek kaydedilir.
     */
    public class AyarlarController : Controller
    {
        private readonly BuSeferEntities db = new BuSeferEntities();

        private bool IsAllowedRole()
        {
            var rol = Session["Rol"] as string;
            return rol == "Admin" || rol == "FirmaYetkili" || rol == "Personel" || rol == "Yazihane";
        }

        private int? CurrentUserId()
        {
            if (Session == null || Session["KullaniciID"] == null) return null;
            int id;
            if (int.TryParse(Session["KullaniciID"].ToString(), out id)) return id;
            return null;
        }

        // Hesap ayarları sayfası: personel/yönetici/admin kendi bilgilerini ve şifresini buradan değiştirir.
        public ActionResult Index()
        {
            if (Session == null || Session["KullaniciID"] == null)
                return RedirectToAction("Index", "Login");

            if (!IsAllowedRole())
            {
                var rol = Session["Rol"] as string;
                if (rol == "Kullanici") return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            var userId = CurrentUserId();
            if (!userId.HasValue) return RedirectToAction("Index", "Login");

            var k = db.Kullanici.FirstOrDefault(x => x.KullaniciID == userId.Value);
            if (k == null) return RedirectToAction("Index", "Login");

            // Firma bilgisi (sadece firma yetkilisi)
            var rolStr = Session["Rol"] as string;
            if ((rolStr == "FirmaYetkili" || rolStr == "Personel" || rolStr == "Yazihane") && Session["FirmaID"] != null)
            {
                int firmaId;
                if (int.TryParse(Session["FirmaID"].ToString(), out firmaId))
                {
                    var f = db.Firma.FirstOrDefault(x => x.FirmaID == firmaId);
                    ViewBag.FirmaAdi = f != null ? f.FirmaAdi : null;
                }
            }

            var vm = new HesapAyarlarViewModel
            {
                Ad = k.Ad,
                Soyad = k.Soyad,
                Telefon = k.Telefon,
                Email = k.Email,
                KullaniciAdi = k.KullaniciAdi
            };

            return View(vm);
        }

        [HttpPost]
        // CSRF: genel CsrfFiltresi doğrular (form alanı veya başlık)
        public ActionResult ProfilGuncelle(HesapAyarlarViewModel model)
        {
            if (Session == null || Session["KullaniciID"] == null)
                return RedirectToAction("Index", "Login");

            if (!IsAllowedRole())
                return RedirectToAction("Index", "Login");

            var userId = CurrentUserId();
            if (!userId.HasValue) return RedirectToAction("Index", "Login");

            var k = db.Kullanici.FirstOrDefault(x => x.KullaniciID == userId.Value);
            if (k == null) return RedirectToAction("Index", "Login");

            // Basit validasyon
            if (model == null)
            {
                TempData["Hata"] = "Form verisi alınamadı.";
                return RedirectToAction("Index");
            }

            var hata = GirdiDogrulama.KayitHatasi(model.Ad, model.Soyad, model.Telefon, model.Email, k.KullaniciAdi);
            if (hata != null)
            {
                TempData["Hata"] = hata;
                return RedirectToAction("Index");
            }

            var email = model.Email.Trim().ToLowerInvariant();
            if (db.Kullanici.Any(x => x.Email == email && x.KullaniciID != k.KullaniciID))
            {
                TempData["Hata"] = "Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor.";
                return RedirectToAction("Index");
            }

            k.Email = email;
            k.Ad = model.Ad.Trim();
            k.Soyad = model.Soyad.Trim();
            k.Telefon = GirdiDogrulama.TelefonNormal(model.Telefon);

            db.SaveChanges();

            TempData["Basarili"] = "Hesap bilgileriniz güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        // CSRF: genel CsrfFiltresi doğrular (form alanı veya başlık)
        public ActionResult SifreGuncelle(HesapAyarlarViewModel model)
        {
            if (Session == null || Session["KullaniciID"] == null)
                return RedirectToAction("Index", "Login");

            if (!IsAllowedRole())
                return RedirectToAction("Index", "Login");

            var userId = CurrentUserId();
            if (!userId.HasValue) return RedirectToAction("Index", "Login");

            var k = db.Kullanici.FirstOrDefault(x => x.KullaniciID == userId.Value);
            if (k == null) return RedirectToAction("Index", "Login");

            if (model == null)
            {
                TempData["Hata"] = "Form verisi alınamadı.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(model.MevcutSifre) ||
                string.IsNullOrWhiteSpace(model.YeniSifre) ||
                string.IsNullOrWhiteSpace(model.YeniSifreTekrar))
            {
                TempData["Hata"] = "Lütfen mevcut şifre, yeni şifre ve tekrar alanlarını doldurun.";
                return RedirectToAction("Index");
            }

            var kilit = GirisKilidi.KalanDakika("sifredegistir", k.KullaniciAdi, GirisKilidi.IstemciIp(Request));
            if (kilit.HasValue)
            {
                TempData["Hata"] = "Çok sayıda hatalı deneme yapıldı. Lütfen " + kilit + " dakika sonra tekrar deneyin.";
                return RedirectToAction("Index");
            }

            if (!SifreServisi.Dogrula(model.MevcutSifre, k.Sifre))
            {
                GirisKilidi.HataEkle("sifredegistir", k.KullaniciAdi, GirisKilidi.IstemciIp(Request));
                TempData["Hata"] = "Mevcut şifre hatalı.";
                return RedirectToAction("Index");
            }

            var kuralHatasi = SifreServisi.KuralHatasi(model.YeniSifre);
            if (kuralHatasi != null)
            {
                TempData["Hata"] = kuralHatasi;
                return RedirectToAction("Index");
            }

            if (model.YeniSifre != model.YeniSifreTekrar)
            {
                TempData["Hata"] = "Yeni şifre ve tekrar alanı aynı olmalıdır.";
                return RedirectToAction("Index");
            }

            k.Sifre = SifreServisi.Hashle(model.YeniSifre);
            db.SaveChanges();

            TempData["Basarili"] = "Şifreniz güncellendi.";
            return RedirectToAction("Index");
        }
    }
}


