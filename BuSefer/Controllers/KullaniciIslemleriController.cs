using BuSefer.Infrastructure;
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

        private int OturumId { get { return Session["KullaniciID"] != null ? (int)Session["KullaniciID"] : 0; } }

        private static string YetkiRol(byte yetkiTipi)
        {
            switch (yetkiTipi)
            {
                case 1: return "Yonetici";
                case 2: return "Calisan";
                case 3: return "Surucu";
                case 4: return "Yazihane";
                default: return "Personel";
            }
        }

        // Kullanıcının admin yetkisi kaldırılacaksa: kendisi ya da son admin olamaz
        private string AdminDusurmeHatasi(int kullaniciId)
        {
            if (!db.Admin.Any(a => a.KullaniciID == kullaniciId)) return null;
            if (kullaniciId == OturumId) return "Kendi admin yetkinizi kaldıramazsınız. Başka bir admin bu işlemi yapmalı.";
            var aktifAdminSayisi = (from a in db.Admin join k in db.Kullanici on a.KullaniciID equals k.KullaniciID where k.Sil != false select a.KullaniciID).Distinct().Count();
            if (aktifAdminSayisi <= 1) return "Sistemdeki son admin bu. Önce başka bir kullanıcıyı admin yapın.";
            return null;
        }

        /*
         * Kullanıcının personel kayıtlarını kapatır (haricFirmaId'deki kayıt hariç).
         * Seferi, planı, harcaması ya da otobüsü olan kayıt silinmez, pasif yapılır (geçmiş korunur);
         * hiç bağı olmayan kayıt silinir. İleri tarihli aktif seferi olan şoförde işlem yapılmaz.
         */
        private string PersonelKayitlariniKapat(int kullaniciId, int? haricFirmaId)
        {
            var bugun = DateTime.Today;
            var fps = db.FirmaPersonel.Where(fp => fp.KullaniciID == kullaniciId && (!haricFirmaId.HasValue || fp.FirmaID != haricFirmaId.Value)).ToList();
            foreach (var fp in fps)
            {
                var pid = fp.PersonelID;
                var aktifSefer = db.Sefer.Count(s => s.SurucuID == pid && s.Durum == 1 && s.BaslangicTarihi >= bugun);
                if (aktifSefer > 0)
                    return "Bu kişi şoför olarak " + aktifSefer + " aktif seferde görevli. Önce Sefer Yönetimi'nden bu seferlerin şoförünü değiştirin.";
            }
            foreach (var fp in fps)
            {
                var pid = fp.PersonelID;
                foreach (var o in db.Otobus.Where(o => o.SurucuID == pid).ToList()) o.SurucuID = null;
                var bagli = db.PersonelHarcama.Any(h => h.FirmaPersonelID == pid) || db.Sefer.Any(x => x.SurucuID == pid) || db.SeferPlan.Any(x => x.SurucuID == pid);
                if (bagli) fp.AktifMi = false;
                else db.FirmaPersonel.Remove(fp);
            }
            db.SaveChanges();
            return null;
        }

        // Üye listesi (yalnızca Admin): her kullanıcının rolü ve bağlı olduğu firma görünür.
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
                                orderby fp.AktifMi descending, fp.PersonelID descending
                                select new { fp.KullaniciID, fp.FirmaID, f.FirmaAdi, fp.YetkiTipi, fp.AktifMi }).ToList();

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
                        Rol = isAdmin ? "Admin" : (pr != null ? (pr.AktifMi ? YetkiRol(pr.YetkiTipi) : "Pasif") : "Kullanici"),
                        FirmaID = (!isAdmin && pr != null) ? (int?)pr.FirmaID : null,
                        FirmaAdi = (!isAdmin && pr != null) ? pr.FirmaAdi : null
                    };
                })
                .ToList();

            ViewBag.FirmaListesi = FirmaSecenekleri.Liste(db)
                .Select(f => new SelectListItem { Value = f.FirmaID.ToString(), Text = f.Etiket })
                .ToList();

            return View(list);
        }

        // Kullanıcıyı pasife alır (giriş yapamaz). Admin kendini pasife alamaz.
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

                var adminHata = AdminDusurmeHatasi(kullaniciId);
                if (adminHata != null) return Json(new { success = false, message = adminHata });

                using (var tx = db.Database.BeginTransaction())
                {
                    // Rol kayıtlarını kaldır (tek rol kuralı + temizlik)
                    var admins = db.Admin.Where(a => a.KullaniciID == kullaniciId).ToList();
                    if (admins.Count > 0)
                    {
                        db.Admin.RemoveRange(admins);
                        db.SaveChanges();
                    }

                    var pHata = PersonelKayitlariniKapat(kullaniciId, null);
                    if (pHata != null) return Json(new { success = false, message = pHata });

                    // Soft delete
                    user.Sil = false;
                    db.SaveChanges();

                    tx.Commit();
                }

                return Json(new { success = true, message = "Kullanıcı pasife alındı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }

        // Kullanıcıyı Admin yapar (varsa firma yetkili kaydı kaldırılır).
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

                    // Personel kayıtlarını kapat (geçmişi olan pasif yapılır)
                    var pHata = PersonelKayitlariniKapat(kullaniciId, null);
                    if (pHata != null) return Json(new { success = false, message = pHata });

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
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }

        // Kullanıcıyı seçilen firmanın yöneticisi yapar.
        [HttpPost]
        public JsonResult SetFirmaYetkili(int kullaniciId, int firmaId)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "Yetkisiz." });

            try
            {
                var firma = db.Firma.Find(firmaId);
                if (firma == null || firma.Sil == false)
                    return Json(new { success = false, message = "Firma bulunamadı." });

                var adminHata = AdminDusurmeHatasi(kullaniciId);
                if (adminHata != null) return Json(new { success = false, message = adminHata });

                using (var tx = db.Database.BeginTransaction())
                {
                    // kullanıcı pasifse aktif et
                    var user = db.Kullanici.Find(kullaniciId);
                    if (user == null) return Json(new { success = false, message = "Kullanıcı bulunamadı." });
                    if (user.Sil == false) user.Sil = true;

                    // Admin rolünü kaldır (tek rol kuralı)
                    db.Admin.RemoveRange(db.Admin.Where(a => a.KullaniciID == kullaniciId).ToList());
                    db.SaveChanges();

                    // Başka firmadaki kayıtlar kapatılır; bu firmadaki kayıt silinmez, yönetici yapılır
                    var pHata = PersonelKayitlariniKapat(kullaniciId, firmaId);
                    if (pHata != null) return Json(new { success = false, message = pHata });

                    var mevcut = db.FirmaPersonel.Where(fp => fp.KullaniciID == kullaniciId && fp.FirmaID == firmaId)
                        .OrderByDescending(fp => fp.AktifMi).ThenByDescending(fp => fp.PersonelID).FirstOrDefault();
                    if (mevcut != null)
                    {
                        var pid = mevcut.PersonelID;
                        var bugun = DateTime.Today;
                        if (mevcut.YetkiTipi == 3 && db.Sefer.Any(s => s.SurucuID == pid && s.Durum == 1 && s.BaslangicTarihi >= bugun))
                            return Json(new { success = false, message = "Bu kişi şoför olarak aktif seferlerde görevli. Önce Sefer Yönetimi'nden bu seferlerin şoförünü değiştirin." });
                        if (mevcut.YetkiTipi == 3)
                            foreach (var o in db.Otobus.Where(o => o.SurucuID == pid).ToList()) o.SurucuID = null;
                        mevcut.YetkiTipi = 1;
                        mevcut.AktifMi = true;
                        foreach (var fazla in db.FirmaPersonel.Where(fp => fp.KullaniciID == kullaniciId && fp.FirmaID == firmaId && fp.PersonelID != pid && fp.AktifMi).ToList())
                            fazla.AktifMi = false;
                    }
                    else
                    {
                        db.FirmaPersonel.Add(new FirmaPersonel
                        {
                            KullaniciID = kullaniciId,
                            FirmaID = firmaId,
                            YetkiTipi = 1,   // Yönetici
                            Maas = 0m,
                            AktifMi = true
                        });
                    }
                    db.SaveChanges();
                    tx.Commit();
                }

                return Json(new { success = true, message = "Kullanıcı Firma Yetkili yapıldı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }

        // Kullanıcıyı normal müşteri yapar (son Admin düşürülemez).
        [HttpPost]
        public JsonResult SetKullanici(int kullaniciId)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "Yetkisiz." });

            try
            {
                var adminHata = AdminDusurmeHatasi(kullaniciId);
                if (adminHata != null) return Json(new { success = false, message = adminHata });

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

                    var pHata = PersonelKayitlariniKapat(kullaniciId, null);
                    if (pHata != null) return Json(new { success = false, message = pHata });

                    tx.Commit();
                }

                return Json(new { success = true, message = "Rol Kullanıcı olarak ayarlandı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
    }
}


