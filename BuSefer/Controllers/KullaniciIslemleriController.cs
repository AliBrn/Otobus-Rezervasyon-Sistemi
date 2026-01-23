using BuSefer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BuSefer.Controllers
{
    public class KullaniciIslemleriController : Controller
    {
        private readonly BuSeferEntities db = new BuSeferEntities();

        private bool IsAdmin()
        {
            if (Session["KullaniciID"] == null) return false;
            var rol = Session["Rol"] as string;
            return rol == "Admin";
        }

        public ActionResult Index()
        {
            if (Session["KullaniciID"] == null)
                return RedirectToAction("Index", "Login");
            if (!IsAdmin())
                return RedirectToAction("Index", "Login");

            // Admin + FirmaPersonel + normal kullanıcı ayrımı (tek rol önceliği: Admin > FirmaYetkili > Kullanici)
            var admins = db.Admin.Select(a => a.KullaniciID).ToList();

            var personelRows = (from fp in db.FirmaPersonel
                                join f in db.Firma on fp.FirmaID equals f.FirmaID
                                select new { fp.KullaniciID, fp.FirmaID, f.FirmaAdi }).ToList();

            // Kullanici listesi
            var list = db.Kullanici
                .Where(k => k.Sil != false)
                .Select(k => new
                {
                    k.KullaniciID,
                    k.Ad,
                    k.Soyad,
                    k.KullaniciAdi,
                    k.Email,
                    k.Telefon
                })
                .OrderByDescending(x => x.KullaniciID)
                .ToList()
                .Select(k =>
                {
                    var isAdmin = admins.Contains(k.KullaniciID);
                    var pr = personelRows.FirstOrDefault(x => x.KullaniciID == k.KullaniciID);
                    return new KullaniciIslemleriListItemViewModel
                    {
                        KullaniciID = k.KullaniciID,
                        AdSoyad = (k.Ad + " " + k.Soyad).Trim(),
                        KullaniciAdi = k.KullaniciAdi,
                        Email = k.Email,
                        Telefon = k.Telefon,
                        Rol = isAdmin ? "Admin" : (pr != null ? "FirmaYetkili" : "Kullanici"),
                        FirmaID = (!isAdmin && pr != null) ? (int?)pr.FirmaID : null,
                        FirmaAdi = (!isAdmin && pr != null) ? pr.FirmaAdi : null
                    };
                })
                .ToList();

            ViewBag.FirmaListesi = db.Firma
                .OrderBy(f => f.FirmaAdi)
                .Select(f => new SelectListItem
                {
                    Value = f.FirmaID.ToString(),
                    Text = f.FirmaAdi
                })
                .ToList();

            return View(list);
        }

        [HttpPost]
        public JsonResult Sil(int kullaniciId)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "Yetkisiz." });

            try
            {
                // Kendini silmesin
                var currentId = Session["KullaniciID"] != null ? (int)Session["KullaniciID"] : 0;
                if (currentId == kullaniciId)
                    return Json(new { success = false, message = "Kendi hesabınızı buradan silemezsiniz." });

                var user = db.Kullanici.Find(kullaniciId);
                if (user == null)
                    return Json(new { success = false, message = "Kullanıcı bulunamadı." });

                using (var tx = db.Database.BeginTransaction())
                {
                    // Rol kayıtlarını kaldır (tek rol kuralı + temizlik)
                    var admins = db.Admin.Where(a => a.KullaniciID == kullaniciId).ToList();
                    if (admins.Count > 0)
                    {
                        db.Admin.RemoveRange(admins);
                        db.SaveChanges();
                    }

                    var fps = db.FirmaPersonel.Where(fp => fp.KullaniciID == kullaniciId).ToList();
                    if (fps.Count > 0)
                    {
                        db.FirmaPersonel.RemoveRange(fps);
                        db.SaveChanges();
                    }

                    // Soft delete
                    user.Sil = false;
                    db.SaveChanges();

                    tx.Commit();
                }

                return Json(new { success = true, message = "Kullanıcı pasife alındı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult SetAdmin(int kullaniciId)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "Yetkisiz." });

            try
            {
                using (var tx = db.Database.BeginTransaction())
                {
                    // kullanıcı pasifse aktif et
                    var user = db.Kullanici.Find(kullaniciId);
                    if (user != null && user.Sil == false)
                    {
                        user.Sil = true;
                        db.SaveChanges();
                    }

                    // Auto-fix: FirmaPersonel rollerini kaldır
                    var fps = db.FirmaPersonel.Where(x => x.KullaniciID == kullaniciId).ToList();
                    if (fps.Count > 0)
                    {
                        db.FirmaPersonel.RemoveRange(fps);
                        db.SaveChanges();
                    }

                    // Admin kaydı yoksa ekle
                    var admin = db.Admin.FirstOrDefault(a => a.KullaniciID == kullaniciId);
                    if (admin == null)
                    {
                        db.Admin.Add(new Admin { KullaniciID = kullaniciId, YetkiSeviyesi = "Admin" });
                        db.SaveChanges();
                    }

                    tx.Commit();
                }

                return Json(new { success = true, message = "Kullanıcı Admin yapıldı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult SetFirmaYetkili(int kullaniciId, int firmaId)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "Yetkisiz." });

            try
            {
                var firma = db.Firma.Find(firmaId);
                if (firma == null)
                    return Json(new { success = false, message = "Firma bulunamadı." });

                using (var tx = db.Database.BeginTransaction())
                {
                    // kullanıcı pasifse aktif et
                    var user = db.Kullanici.Find(kullaniciId);
                    if (user != null && user.Sil == false)
                    {
                        user.Sil = true;
                        db.SaveChanges();
                    }

                    // Auto-fix: Admin rolünü kaldır
                    var admins = db.Admin.Where(a => a.KullaniciID == kullaniciId).ToList();
                    if (admins.Count > 0)
                    {
                        db.Admin.RemoveRange(admins);
                        db.SaveChanges();
                    }

                    // Auto-fix: varsa diğer FirmaPersonel kayıtlarını temizle
                    var fps = db.FirmaPersonel.Where(fp => fp.KullaniciID == kullaniciId).ToList();
                    if (fps.Count > 0)
                    {
                        db.FirmaPersonel.RemoveRange(fps);
                        db.SaveChanges();
                    }

                    // Yeni FirmaPersonel kaydı
                    db.FirmaPersonel.Add(new FirmaPersonel
                    {
                        KullaniciID = kullaniciId,
                        FirmaID = firmaId,
                        YetkiTipi = 1,   // Yönetici (varsayılan)
                        Maas = 0m,       // varsayılan
                        AktifMi = true
                    });
                    db.SaveChanges();

                    tx.Commit();
                }

                return Json(new { success = true, message = "Kullanıcı Firma Yetkili yapıldı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult SetKullanici(int kullaniciId)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "Yetkisiz." });

            try
            {
                using (var tx = db.Database.BeginTransaction())
                {
                    // kullanıcı pasifse aktif et
                    var user = db.Kullanici.Find(kullaniciId);
                    if (user != null && user.Sil == false)
                    {
                        user.Sil = true;
                        db.SaveChanges();
                    }

                    var admins = db.Admin.Where(a => a.KullaniciID == kullaniciId).ToList();
                    if (admins.Count > 0)
                    {
                        db.Admin.RemoveRange(admins);
                        db.SaveChanges();
                    }

                    var fps = db.FirmaPersonel.Where(fp => fp.KullaniciID == kullaniciId).ToList();
                    if (fps.Count > 0)
                    {
                        db.FirmaPersonel.RemoveRange(fps);
                        db.SaveChanges();
                    }

                    tx.Commit();
                }

                return Json(new { success = true, message = "Rol Kullanıcı olarak ayarlandı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
    }
}


