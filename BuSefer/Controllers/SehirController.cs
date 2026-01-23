using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Mvc;
using BuSefer.Infrastructure;

namespace BuSefer.Controllers
{
    /*
     * ===========================================
     * ŞEHİR CONTROLLER - ŞEHİR VE FİYAT YÖNETİMİ
     * ===========================================
     * 
     * Bu controller şehir ve şehir arası fiyat yönetimi için kullanılır:
     * 
     * 1. ŞEHİR FİYAT LİSTELEME:
     *    - Index(): SehirFiyat_Listele() stored procedure ile
     *    - Şehir arası fiyat listesi görüntüleme
     * 
     * 2. FİYAT EKLEME:
     *    - Ekle(): Şehir arası yeni fiyat ekleme (AJAX)
     *    - Şehir adı ile arama ve ID eşleştirme
     *    - Duplicate kontrolleri
     * 
     * 3. FİYAT GÜNCELLEME:
     *    - Guncelle(): Mevcut fiyat değiştirme (AJAX)
     * 
     * 4. FİYAT SİLME:
     *    - Sil(): Fiyat kaydını silme (AJAX)
     * 
     * 5. DEBUG VE KONTROL:
     *    - Mevcut şehirleri konsola yazdırma
     *    - Detaylı hata logları
     * 
     * STORED PROCEDURE: SehirFiyat_Listele()
     * Bu SP şehir isimlerini fiyatlarla birleştirerek getirir
     */
    public class SehirController : Controller
    {
        // Entity Framework veritabanı bağlantısı
        BuSeferEntities db = new BuSeferEntities();

        private bool IsAuthorizedAdminOrFirmaYetkili()
        {
            if (Session["KullaniciID"] == null) return false;
            var rol = Session["Rol"] as string;
            return rol == "Admin" || rol == "FirmaYetkili";
        }

        // Komşuluk: Aynı güzergah içinde SiraNo farkı 1 olan şehirler komşudur (tek segment).
        private bool AreNeighborsByGeo(int sehirAId, int sehirBId)
        {
            if (sehirAId == sehirBId) return false;
            var a = db.Sehirler.Find(sehirAId)?.Sehir;
            var b = db.Sehirler.Find(sehirBId)?.Sehir;
            return GeoNeighbors.AreNeighbors(a, b);
        }

        private int EnsureCityExists(string sehirAdi)
        {
            if (string.IsNullOrWhiteSpace(sehirAdi)) throw new ArgumentException("Şehir adı boş olamaz.");
            var name = sehirAdi.Trim();
            // EF expression tree içinde CultureInfo'lu Compare kullanılamaz.
            // SQL tarafında LOWER ile karşılaştırma yapıyoruz.
            var lowered = name.ToLower();
            var sehir = db.Sehirler.FirstOrDefault(s => s.Sehir.ToLower() == lowered);
            if (sehir != null) return sehir.SehirID;

            var yeni = new Sehirler { Sehir = name };
            db.Sehirler.Add(yeni);
            db.SaveChanges();
            return yeni.SehirID;
        }

        private SehirFiyat FindActivePriceRecord(int sehirAId, int sehirBId, DateTime atTime, int? excludeId = null)
        {
            var q = db.SehirFiyat.Where(sf =>
                ((sf.BaslangicSehirID == sehirAId && sf.VarisSehirID == sehirBId) ||
                 (sf.BaslangicSehirID == sehirBId && sf.VarisSehirID == sehirAId)) &&
                sf.BaslangicTarihi <= atTime && sf.BitisTarihi >= atTime);

            if (excludeId.HasValue)
                q = q.Where(sf => sf.SehirFiyatID != excludeId.Value);

            return q.FirstOrDefault();
        }
        
        // GET: Sehir - Şehir fiyat yönetim sayfası
        public ActionResult Index()
        {
            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: Admin veya FirmaYetkili olmalı (sayfa erişilmiyor problemi burada çıkıyordu)
            if (!IsAuthorizedAdminOrFirmaYetkili())
                return RedirectToAction("Index", "Login");

            // Özet kartları (canlı veri)
            var now = DateTime.Now;
            ViewBag.ToplamSehir = db.Sehirler.Count();

            ViewBag.AktifGuzergah = db.Guzergah.Count(g => g.AktifMi == true);
            ViewBag.PasifGuzergah = db.Guzergah.Count(g => g.AktifMi == false);

            // Ortalama fiyat: sadece aktif tarih aralığındaki şehir fiyatları
            var ortFiyat = db.SehirFiyat
                .Where(sf => sf.BaslangicTarihi <= now && sf.BitisTarihi >= now)
                .Select(sf => (decimal?)sf.Fiyat)
                .Average() ?? 0m;
            ViewBag.OrtalamaFiyat = ortFiyat;

            // STORED PROCEDURE ÇAĞRISI: SehirFiyat_Listele
            // Bu SP şehir arası fiyat listesini şehir isimleriyle birlikte getirir
            var deger = db.SehirFiyat_Listele().ToList();

            // Dropdown için şehirler (DB'den)
            // Dropdown için şehirler (coğrafi liste -> tüm iller görünsün)
            ViewBag.SehirList = GeoNeighbors.AllCities
                .Select(x => new SelectListItem { Value = x, Text = x })
                .ToList();
            
            // DEBUG: Sistemdeki mevcut şehirleri konsola yazdır
            // Bu bilgi hangi şehirlerin eklenebileceğini görmek için kullanılır
            var mevcutSehirler = db.Sehirler.Select(s => s.Sehir).ToList();
            System.Diagnostics.Debug.WriteLine("📍 Mevcut şehirler: " + string.Join(", ", mevcutSehirler));
            
            // Şehir fiyat yönetim sayfasını veri ile birlikte döndür
            return View(deger);
        }


        [HttpPost]
        public JsonResult Ekle(string BaslangicSehirAdi, string VarisSehirAdi, decimal Fiyat )
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                if (!IsAuthorizedAdminOrFirmaYetkili())
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });

                // Debug: Gelen verileri kontrol et
                System.Diagnostics.Debug.WriteLine($"Gelen veriler: Baslangic={BaslangicSehirAdi}, Varis={VarisSehirAdi}, Fiyat={Fiyat}");
                
                // coğrafi listeye göre tüm iller seçilebilir; DB'de yoksa otomatik ekle
                var baslangicId = EnsureCityExists(BaslangicSehirAdi);
                var varisId = EnsureCityExists(VarisSehirAdi);
                var baslangicSehir = db.Sehirler.Find(baslangicId);
                var varisSehir = db.Sehirler.Find(varisId);

                // Debug: Şehir bulma sonuçları
                System.Diagnostics.Debug.WriteLine($"Başlangıç şehir bulundu: {baslangicSehir != null}, ID: {baslangicSehir?.SehirID}");
                System.Diagnostics.Debug.WriteLine($"Varış şehir bulundu: {varisSehir != null}, ID: {varisSehir?.SehirID}");

                if (baslangicSehir == null)
                    return Json(new { success = false, message = $"Başlangıç şehri bulunamadı: {BaslangicSehirAdi}" });
                
                if (varisSehir == null)
                    return Json(new { success = false, message = $"Varış şehri bulunamadı: {VarisSehirAdi}" });

                // KOMŞU ŞEHİR KONTROLÜ
                if (!AreNeighborsByGeo(baslangicSehir.SehirID, varisSehir.SehirID))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Bu şehirler coğrafi olarak komşu değil. Sadece komşu iller arasında fiyat tanımlanabilir."
                    });
                }

                // TEK KAYIT (GİDİŞ-DÖNÜŞ): aynı çift için aktif kayıt varsa yeni oluşturma, güncelle
                var now = DateTime.Now;
                var existingActive = FindActivePriceRecord(baslangicSehir.SehirID, varisSehir.SehirID, now);
                if (existingActive != null)
                {
                    existingActive.Fiyat = Fiyat;
                    existingActive.BaslangicTarihi = now;
                    existingActive.BitisTarihi = now.AddYears(1);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Bu şehir çifti için mevcut fiyat güncellendi (tek kayıt kuralı)." });
                }

                // Debug: Şehir ID'lerini kontrol et
                System.Diagnostics.Debug.WriteLine($"Başlangıç şehir ID: {baslangicSehir.SehirID}");
                System.Diagnostics.Debug.WriteLine($"Varış şehir ID: {varisSehir.SehirID}");
                System.Diagnostics.Debug.WriteLine($"Fiyat: {Fiyat}");

                var yeniSehirFiyat = new SehirFiyat
                {
                    BaslangicSehirID = baslangicSehir.SehirID,
                    VarisSehirID = varisSehir.SehirID,
                    Fiyat = Fiyat,
                    BaslangicTarihi = DateTime.Now, // Zorunlu alan
                    BitisTarihi = DateTime.Now.AddYears(1) // Zorunlu alan (1 yıl geçerli)
                };

                // Debug: Oluşturulan nesneyi kontrol et
                System.Diagnostics.Debug.WriteLine($"Oluşturulan nesne: BaslangicID={yeniSehirFiyat.BaslangicSehirID}, VarisID={yeniSehirFiyat.VarisSehirID}, Fiyat={yeniSehirFiyat.Fiyat}");

                db.SehirFiyat.Add(yeniSehirFiyat);
                
                // SaveChanges öncesi son kontrol
                System.Diagnostics.Debug.WriteLine("SaveChanges çağrılıyor...");
                db.SaveChanges();
                System.Diagnostics.Debug.WriteLine("SaveChanges başarılı!");
                return Json(new { success = true, message = "Şehir fiyatı başarıyla eklendi." });
            }
            catch (Exception ex)
            {
                // Detaylı hata mesajı
                var hataMesaji = "Hata oluştu: " + ex.Message;
                if (ex.InnerException != null)
                {
                    hataMesaji += "\nDetay: " + ex.InnerException.Message;
                }
                return Json(new { success = false, message = hataMesaji });
            }
        }


        [HttpPost]
        public JsonResult Guncelle(int SehirFiyatID, string BaslangicSehirAdi, string VarisSehirAdi, decimal Fiyat)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                if (!IsAuthorizedAdminOrFirmaYetkili())
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });

                var kayit = db.SehirFiyat.Find(SehirFiyatID);
                if (kayit == null)
                    return Json(new { success = false, message = "Kayıt bulunamadı." });

                var baslangicId = EnsureCityExists(BaslangicSehirAdi);
                var varisId = EnsureCityExists(VarisSehirAdi);
                var baslangicSehir = db.Sehirler.Find(baslangicId);
                var varisSehir = db.Sehirler.Find(varisId);

                if (baslangicSehir == null || varisSehir == null)
                    return Json(new { success = false, message = "Şehir bulunamadı." });

                // KOMŞU ŞEHİR KONTROLÜ
                if (!AreNeighborsByGeo(baslangicSehir.SehirID, varisSehir.SehirID))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Bu şehirler coğrafi olarak komşu değil. Sadece komşu iller arasında fiyat tanımlanabilir."
                    });
                }

                // TEK AKTİF KAYIT KONTROLÜ (ters yön dahil)
                var now = DateTime.Now;
                var anotherActive = FindActivePriceRecord(baslangicSehir.SehirID, varisSehir.SehirID, now, excludeId: SehirFiyatID);
                if (anotherActive != null)
                {
                    return Json(new { success = false, message = "Bu şehir çifti için zaten aktif bir fiyat kaydı var (tek kayıt kuralı)." });
                }

                kayit.BaslangicSehirID = baslangicSehir.SehirID;
                kayit.VarisSehirID = varisSehir.SehirID;
                kayit.Fiyat = Fiyat;
                kayit.BaslangicTarihi = now; // Zorunlu alan
                kayit.BitisTarihi = now.AddYears(1); // Zorunlu alan
                

                db.SaveChanges();

                return Json(new { success = true, message = "Şehir fiyatı başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult Sil(int SehirFiyatID)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                if (!IsAuthorizedAdminOrFirmaYetkili())
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });

                var kayit = db.SehirFiyat.Find(SehirFiyatID);
                if (kayit == null)
                    return Json(new { success = false, message = "Kayıt bulunamadı." });

                db.SehirFiyat.Remove(kayit);
                db.SaveChanges();

                return Json(new { success = true, message = "Şehir fiyatı başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // Başlangıç şehri seçilince sadece komşu şehirleri listelemek için
        [HttpGet]
        public JsonResult KomsuSehirler(int sehirId)
        {
            if (!IsAuthorizedAdminOrFirmaYetkili())
                return Json(new { success = false, message = "Yetkisiz." }, JsonRequestBehavior.AllowGet);

            try
            {
                var sehirAdi = db.Sehirler.Find(sehirId)?.Sehir;
                var komsuAdlari = GeoNeighbors.GetNeighbors(sehirAdi);
                var komsular = komsuAdlari
                    .Select(x => new { SehirID = 0, Sehir = x })
                    .OrderBy(x => x.Sehir)
                    .ToList();

                return Json(new { success = true, data = komsular }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // UI tarafı şehir adını gönderdiği için: ad -> komşu şehir listesi (isimlerle)
        [HttpGet]
        public JsonResult KomsuSehirlerByName(string sehirAdi)
        {
            if (!IsAuthorizedAdminOrFirmaYetkili())
                return Json(new { success = false, message = "Yetkisiz." }, JsonRequestBehavior.AllowGet);

            try
            {
                if (string.IsNullOrWhiteSpace(sehirAdi))
                    return Json(new { success = true, data = new List<object>() }, JsonRequestBehavior.AllowGet);

                var komsuAdlari = GeoNeighbors.GetNeighbors(sehirAdi);
                var komsular = komsuAdlari
                    .Select(x => new { SehirID = 0, Sehir = x })
                    .OrderBy(x => x.Sehir)
                    .ToList();

                return Json(new { success = true, data = komsular }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }

}
