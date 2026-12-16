using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BuSefer.Infrastructure;

namespace BuSefer.Controllers
{
    /*
     * ===========================================
     * FIRMA CONTROLLER - FİRMA CRUD YÖNETİMİ
     * ===========================================
     * 
     * Bu controller sistem firma yönetimi için kullanılır:
     * 
     * 1. FİRMA LİSTELEME:
     *    - Index(): Tüm firmaları listeleme
     *    - Stored procedure kullanımı (FirmaBilgiOzeti)
     * 
     * 2. FİRMA EKLEME:
     *    - FirmaEkle(): Yeni firma ekleme (AJAX)
     *    - JsonResult döndürme
     * 
     * 3. FİRMA GÜNCELLEME:
     *    - FirmaGuncelle(): Firma bilgileri değiştirme (AJAX)
     * 
     * 4. FİRMA SİLME:
     *    - FirmaSil(): Firma kaydını silme (AJAX)
     * 
     * YETKİ: Sadece Admin erişebilir
     * FARK: FirmaYetkili sadece kendi firmasını yönetebilir,
     *       Admin tüm firmaları yönetebilir
     */
    public class FirmaController : Controller
    {
        // Entity Framework veritabanı bağlantısı
        BuSeferEntities db = new BuSeferEntities();
        
        // GET: Firma - Firma yönetim sayfası (Sadece Admin)
        public ActionResult Index()
        {
            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: Admin yetkisi var mı?
            // ÖNEMLI: Sadece Admin firma ekleme/silme/güncelleme yapabilir
            var rol = Session["Rol"] as string;
            if (rol != "Admin")
            {
                // FirmaYetkili kendi paneline gitsin (sadece kendi firmasını yönetir)
                if (rol == "FirmaYetkili")
                    return RedirectToAction("Index", "FirmaPanel");
                // Normal kullanıcı ana sayfaya gitsin
                if (rol == "Kullanici")
                    return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            // Sadece aktif firmaları göster (Sil = true veya null)
            var aktifFirmalar = db.Firma.Where(f => f.Sil != false).ToList();
            
            // FirmaBilgiOzeti stored procedure'unu kullanarak detay bilgileri al
            var FirmaBilgi = db.FirmaBilgiOzeti().ToList();
            
            // Sadece aktif firmaların bilgilerini filtrele
            var aktifFirmaBilgileri = FirmaBilgi.Where(f => aktifFirmalar.Any(af => af.FirmaID == f.FirmaID)).ToList();
            
            return View(aktifFirmaBilgileri);
        }
        // Yeni otobüs firması ekler (yalnızca Admin).
        [HttpPost]
        public JsonResult Ekle(Firma model)
        {
            // GÜVENLİK: Sadece Admin
            if (Session["KullaniciID"] == null || (Session["Rol"] as string) != "Admin")
                return Json(new { success = false, message = "Bu işlem için Admin yetkisi gerekir." });

            if (ModelState.IsValid)
            {
                try
                {
                    var yeniAd = (model.FirmaAdi ?? "").Trim().ToLower();
                    if (db.Firma.Any(f => f.Sil != false && f.FirmaAdi.Trim().ToLower() == yeniAd))
                        return Json(new { success = false, message = "Bu isimde bir firma zaten var: " + model.FirmaAdi + "." });

                    // Yeni firma eklerken Sil alanını true yap (aktif)
                    model.Sil = true;
                    db.Firma.Add(model);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Firma başarıyla eklendi." });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
                }
            }

            return Json(new { success = false, message = "Model doğrulama hatası." });
        }

    

        // Firma adı / IBAN bilgisini günceller (yalnızca Admin).
     [HttpPost]
        public JsonResult Guncelle(Firma model)
        {
            // GÜVENLİK: Sadece Admin
            if (Session["KullaniciID"] == null || (Session["Rol"] as string) != "Admin")
                return Json(new { success = false, message = "Bu işlem için Admin yetkisi gerekir." });

            if (ModelState.IsValid)
            {
                try
                {
                    var firma = db.Firma.Find(model.FirmaID);
                    if (firma == null)
                    {
                        return Json(new { success = false, message = "Firma bulunamadı." });
                    }

                    var gAd = (model.FirmaAdi ?? "").Trim().ToLower();
                    if (db.Firma.Any(f => f.FirmaID != model.FirmaID && f.Sil != false && f.FirmaAdi.Trim().ToLower() == gAd))
                        return Json(new { success = false, message = "Bu isimde başka bir firma var: " + model.FirmaAdi + "." });
                    firma.FirmaAdi = model.FirmaAdi;
                    firma.BankaHesapNo = model.BankaHesapNo;
                    db.SaveChanges();

                    return Json(new { success = true, message = "Firma başarıyla güncellendi." });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
                }
            }

            return Json(new { success = false, message = "Model doğrulama hatası." });
        }

        // Firmayı pasife alır (yalnızca Admin).
        [HttpPost]
        public JsonResult Sil(int FirmaID)
        {
            // GÜVENLİK: Sadece Admin
            if (Session["KullaniciID"] == null || (Session["Rol"] as string) != "Admin")
                return Json(new { success = false, message = "Bu işlem için Admin yetkisi gerekir." });

            try
            {
                var firma = db.Firma.Find(FirmaID);
                if (firma == null)
                {
                    return Json(new { success = false, message = "Firma bulunamadı." });
                }

                // Sil alanını false yaparak pasife çek
                firma.Sil = false;
                db.SaveChanges();

                return Json(new { success = true, message = "Firma başarıyla pasife çekildi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
    }
}
