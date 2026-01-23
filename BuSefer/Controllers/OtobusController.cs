using BuSefer.Models;
using BuSefer.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BuSefer.Controllers
{
    /*
     * ===========================================
     * OTOBÜS CONTROLLER - OTOBÜS YÖNETİM SİSTEMİ
     * ===========================================
     * 
     * Bu controller otobüs yönetimi için kullanılır:
     * 
     * 1. OTOBÜS LİSTELEME:
     *    - Index(): Otobüs listesi (rol bazlı filtreleme)
     *    - Admin: Tüm otobüsleri görür
     *    - FirmaYetkili: Sadece kendi firmasının otobüslerini görür
     * 
     * 2. OTOBÜS EKLEME:
     *    - OtobusEkle(): Yeni otobüs ekleme (AJAX)
     *    - OtobusModel ViewModel kullanımı
     *    - Firma dropdown hazırlama
     * 
     * 3. OTOBÜS GÜNCELLEME:
     *    - OtobusGuncelle(): Otobüs bilgileri değiştirme (AJAX)
     * 
     * 4. OTOBÜS SİLME:
     *    - OtobusSil(): Otobüs kaydını silme (AJAX)
     * 
     * 5. ROL BAZLI ERİŞİM:
     *    - Admin: Tüm firmalar için işlem yapabilir
     *    - FirmaYetkili: Sadece kendi firması için işlem yapabilir
     */
    public class OtobusController : Controller
    {
        // Entity Framework veritabanı bağlantısı
        BuSeferEntities db = new BuSeferEntities();
        
        // GET: Otobus - Otobüs yönetim sayfası
        public ActionResult Index()
        {
            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: Yetkili mi? (Admin veya FirmaYetkili)
            var rol = Session["Rol"] as string;
            if (rol != "Admin" && rol != "FirmaYetkili")
            {
                // Normal kullanıcı otobüs yönetimi yapamaz
                if (rol == "Kullanici")
                    return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            // OTOBÜS LİSTESİ HAZIRLA (Rol bazlı filtreleme) + sadece aktif kayıtlar
            IQueryable<Otobus> otobusQuery = db.Otobus.Where(o => o.Sil == true);

            // ROL BAZLI FİLTRELEME: FirmaYetkili sadece kendi firmasının otobüslerini görsün
            if (rol == "FirmaYetkili")
            {
                var firmaID = (int)Session["FirmaID"];
                otobusQuery = otobusQuery.Where(o => o.FirmaID == firmaID);
            }

            // Otobüs durumlarını 5 gün kuralına göre güncelle (Bakımda olanlar değişmez)
            if (rol == "FirmaYetkili")
                OtobusStatusService.RefreshUpcomingStatuses(db, (int)Session["FirmaID"]);
            else
                OtobusStatusService.RefreshUpcomingStatuses(db);

            var liste = (from o in otobusQuery
                         join f in db.Firma on o.FirmaID equals f.FirmaID
                         join m in db.OtobusModel on o.ModelID equals m.ModelID
                         select new OtobusViewModel
                         {
                             OtobusID = o.OtobusID,
                             Plaka = o.Plaka,
                             OtobusDurumu = o.OtobusDurumu,
                             FirmaID = o.FirmaID,
                             FirmaAdi = f.FirmaAdi,
                             ModelID = o.ModelID,
                             KoltukDuzeni = m.KoltukDuzeni,
                             KoltukSayisi = m.KoltukSayisi,
                             Marka = m.Marka,
                             Tv = m.Tv,
                             Klima = m.Klima,
                             Internet = m.Internet,
                             SarjTipi = m.SarjTipi,
                             ModelAdi = m.ModelAdi
                         }).ToList();

            // Firma Dropdown listelemek (rol bazlı filtreleme)
            if (rol == "Admin")
            {
                // Admin tüm firmaları görebilir
                ViewBag.FirmaListesi = db.Firma.Where(f => f.Sil != false).Select(f => new SelectListItem
                {
                    Value = f.FirmaID.ToString(),
                    Text = f.FirmaAdi
                }).ToList();
            }
            else if (rol == "FirmaYetkili")
            {
                // FirmaYetkili sadece kendi firmasını görebilir
                var firmaID = (int)Session["FirmaID"];
                var kendiFirmasi = db.Firma.FirstOrDefault(f => f.FirmaID == firmaID);
                ViewBag.FirmaListesi = new List<SelectListItem>
                {
                    new SelectListItem
                    {
                        Value = kendiFirmasi.FirmaID.ToString(),
                        Text = kendiFirmasi.FirmaAdi
                    }
                };
            }

            // İstatistikleri hesapla (SADE 3 durum) - rol filtreli, güncel veri
            ViewBag.ToplamArac = otobusQuery.Count();
            ViewBag.SeferdeArac = otobusQuery.Count(o => o.OtobusDurumu == OtobusStatusService.Seferde);
            ViewBag.BakimdaArac = otobusQuery.Count(o => o.OtobusDurumu == OtobusStatusService.Bakimda);
            ViewBag.DinlenmedeArac = otobusQuery.Count(o => o.OtobusDurumu == OtobusStatusService.Dinlenmede);

            // Geriye dönük: eski ViewBag isimleri (view başka yerde kullanıyorsa kırılmasın)
            ViewBag.AktifArac = ViewBag.SeferdeArac;
            ViewBag.ArizaliArac = ViewBag.BakimdaArac;

            return View(liste);



        }

        public ActionResult Guncelle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Guncelle(OtobusViewModel model)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: Yetkili mi?
                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                var guncellenecekOtobus = db.Otobus.Find(model.OtobusID);
                if (guncellenecekOtobus != null)
                {
                    // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının otobüsünü düzenleyebilir
                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        if (guncellenecekOtobus.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın otobüslerini düzenleyebilirsiniz." });
                        }
                        
                        // Firma değişikliği yapılmaya çalışılıyorsa engelle
                        if (model.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Otobüsü başka firmaya transfer edemezsiniz." });
                        }
                    }

                    // Otobüs bilgilerini güncelle
                    guncellenecekOtobus.Plaka = model.Plaka;
                    guncellenecekOtobus.OtobusDurumu = (byte)model.OtobusDurumu;
                    guncellenecekOtobus.FirmaID = model.FirmaID;
                    guncellenecekOtobus.ModelID = model.ModelID;

                    // Model bilgilerini güncelle
                    var guncellenecekModel = db.OtobusModel.Find(model.ModelID);
                    if (guncellenecekModel != null)
                    {
                        guncellenecekModel.ModelAdi = model.ModelAdi;
                        guncellenecekModel.KoltukSayisi = model.KoltukSayisi;
                        guncellenecekModel.KoltukDuzeni = model.KoltukDuzeni;
                        guncellenecekModel.Marka = model.Marka;
                        guncellenecekModel.SarjTipi = model.SarjTipi;
                        guncellenecekModel.Tv = model.Tv;
                        guncellenecekModel.Klima = model.Klima;
                        guncellenecekModel.Internet = model.Internet;
                    }

                    db.SaveChanges();
                    return Json(new { success = true, message = "Güncelleme başarılı" });
                }
                return Json(new { success = false, message = "Otobüs bulunamadı" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        public ActionResult Ekle()
        {
            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: Yetkili mi? (Admin veya FirmaYetkili)
            var rol = Session["Rol"] as string;
            if (rol != "Admin" && rol != "FirmaYetkili")
            {
                return RedirectToAction("Index", "Login");
            }

            return View();
        }

        [HttpPost]
        public ActionResult Ekle(OtobusViewModel model)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: Yetkili mi?
                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasına araç ekleyebilir
                if (rol == "FirmaYetkili")
                {
                    var kullaniciFirmaID = (int)Session["FirmaID"];
                    if (model.FirmaID != kullaniciFirmaID)
                    {
                        return Json(new { success = false, message = "Sadece kendi firmanıza araç ekleyebilirsiniz." });
                    }
                }

                // Önce yeni model oluştur
                var yeniModel = new OtobusModel
                {
                    ModelAdi = model.ModelAdi,
                    KoltukSayisi = model.KoltukSayisi,
                    KoltukDuzeni = model.KoltukDuzeni,
                    Marka = model.Marka,
                    SarjTipi = model.SarjTipi,
                    Tv = model.Tv,
                    Klima = model.Klima,
                    Internet = model.Internet
                };

                db.OtobusModel.Add(yeniModel);
                db.SaveChanges(); // ModelID'yi almak için önce kaydet

                // FirmaID'yi kullanarak firmayı bul
                var firma = db.Firma.Find(model.FirmaID);
                
                if (firma == null)
                {
                    return Json(new { success = false, message = "Seçilen firma bulunamadı." });
                }

                // Yeni otobüs oluştur
                var yeniOtobus = new Otobus
                {
                    Plaka = model.Plaka,
                    // Yeni eklenen her otobüs varsayılan Dinlenmede (3)
                    OtobusDurumu = OtobusStatusService.Dinlenmede,
                    FirmaID = firma.FirmaID, // Bulunan firmanın ID'sini kullan
                    ModelID = yeniModel.ModelID, // Yeni oluşturulan modelin ID'si
                    Sil = true
                };

                db.Otobus.Add(yeniOtobus);
                db.SaveChanges();

                return Json(new { success = true, message = "Otobüs başarıyla eklendi." });
            }
            catch (DbEntityValidationException ex)
            {
                var mesajlar = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => $"Alan: {x.PropertyName} - Hata: {x.ErrorMessage}")
                    .ToList();

                string detayliMesaj = string.Join(" | ", mesajlar);

                return Json(new { success = false, message = "Doğrulama hatası: " + detayliMesaj });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata oluştu: " + ex.Message });
            }
        }

        [HttpPost]
        public ActionResult Sil(int OtobusID)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: Yetkili mi?
                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                var silinecekOtobus = db.Otobus.Find(OtobusID);
                if (silinecekOtobus != null)
                {
                    // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının otobüsünü silebilir
                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        if (silinecekOtobus.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın otobüslerini silebilirsiniz." });
                        }
                    }

                    // Otobüsü sil (soft delete - Sil=false). Durum kodlarını 3'e sabit tutuyoruz.
                    silinecekOtobus.Sil = false;
                    db.SaveChanges();

                    return Json(new { success = true, message = "Otobüs başarıyla silindi." });
                }
                return Json(new { success = false, message = "Otobüs bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata oluştu: " + ex.Message });
            }
        }
    }
}    