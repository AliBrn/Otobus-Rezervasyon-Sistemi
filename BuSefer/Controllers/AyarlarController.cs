using System;
using System.Linq;
using System.Web.Mvc;
using BuSefer.Models;

namespace BuSefer.Controllers
{
    public class AyarlarController : Controller
    {
        private readonly BuSeferEntities db = new BuSeferEntities();

        private bool IsAllowedRole()
        {
            var rol = Session["Rol"] as string;
            return rol == "Admin" || rol == "FirmaYetkili";
        }

        private int? CurrentUserId()
        {
            if (Session == null || Session["KullaniciID"] == null) return null;
            int id;
            if (int.TryParse(Session["KullaniciID"].ToString(), out id)) return id;
            return null;
        }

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
            if (rolStr == "FirmaYetkili" && Session["FirmaID"] != null)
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
        [ValidateAntiForgeryToken]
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

            if (string.IsNullOrWhiteSpace(model.Ad) || string.IsNullOrWhiteSpace(model.Soyad))
            {
                TempData["Hata"] = "Ad ve Soyad boş olamaz.";
                return RedirectToAction("Index");
            }

            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                var email = model.Email.Trim();
                var emailKullanan = db.Kullanici.FirstOrDefault(x => x.Email == email && x.KullaniciID != k.KullaniciID);
                if (emailKullanan != null)
                {
                    TempData["Hata"] = "Bu email adresi başka bir kullanıcı tarafından kullanılıyor.";
                    return RedirectToAction("Index");
                }
                k.Email = email;
            }
            else
            {
                k.Email = null;
            }

            k.Ad = model.Ad.Trim();
            k.Soyad = model.Soyad.Trim();
            k.Telefon = string.IsNullOrWhiteSpace(model.Telefon) ? null : model.Telefon.Trim();

            db.SaveChanges();

            TempData["Basarili"] = "Hesap bilgileriniz güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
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

            if (k.Sifre != model.MevcutSifre)
            {
                TempData["Hata"] = "Mevcut şifre hatalı.";
                return RedirectToAction("Index");
            }

            if (model.YeniSifre.Length < 6)
            {
                TempData["Hata"] = "Yeni şifre en az 6 karakter olmalıdır.";
                return RedirectToAction("Index");
            }

            if (model.YeniSifre != model.YeniSifreTekrar)
            {
                TempData["Hata"] = "Yeni şifre ve tekrar alanı aynı olmalıdır.";
                return RedirectToAction("Index");
            }

            k.Sifre = model.YeniSifre;
            db.SaveChanges();

            TempData["Basarili"] = "Şifreniz güncellendi.";
            return RedirectToAction("Index");
        }
    }
}


