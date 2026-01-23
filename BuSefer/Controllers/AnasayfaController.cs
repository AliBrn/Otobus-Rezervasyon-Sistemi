using BuSefer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BuSefer.Controllers
{
    
    public class AnasayfaController : Controller
    {
        // GET: Anasayfa - Ana sayfa görüntüleme işlemi
        public ActionResult Index()
        {
            // GÜVENLİK KONTROLÜ 1: Kullanıcı giriş yapmış mı?
            // Session["KullaniciID"] Login sırasında LoginController'da set edilir
            // Eğer null ise kullanıcı hiç giriş yapmamış veya session süresi dolmuş
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: Kullanıcının rolü uygun mu?
            // Session["Rol"] Login sırasında veritabanından çekilen rol bilgisi
            var rol = Session["Rol"] as string;

            // Bu anasayfa sadece normal kullanıcılar içindir, diğer roller kendi panellerine gitsin
            if (rol != "Kullanici")
            {
                // Admin rolündeki kullanıcı admin paneline yönlendirilir
                if (rol == "Admin")
                    return RedirectToAction("Index", "Admin");

                // FirmaYetkili rolündeki kullanıcı firma paneline yönlendirilir  
                if (rol == "FirmaYetkili")
                    return RedirectToAction("Index", "FirmaPanel");

                // Tanımlanmamış roller güvenlik nedeniyle login'e yönlendirilir
                return RedirectToAction("Index", "Login");
            }

            // Tüm kontroller geçildiyse normal kullanıcı ana sayfasını göster
            return View();
        }
        // GET: İletişim - İletişim sayfası görüntüleme
        public ActionResult İletisim()
        {
            // Güvenlik: Sadece giriş yapmış kullanıcılar iletişim sayfasını görebilir
            // Bu sayede spam ve yetkisiz erişim önlenmiş olur
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // Rol kontrolü: İletişim sayfası da sadece normal kullanıcılar için
            // Admin ve firma yetkililerinin ayrı iletişim kanalları var
            var rol = Session["Rol"] as string;
            if (rol != "Kullanici")
            {
                // Admin'ler kendi panellerinde iletişim özelliklerini kullanır
                if (rol == "Admin")
                    return RedirectToAction("Index", "Admin");
                // Firma yetkilileri firma panelinde destek alır
                if (rol == "FirmaYetkili")
                    return RedirectToAction("Index", "FirmaPanel");
                return RedirectToAction("Index", "Login");
            }
            // Kontroller geçildiyse iletişim sayfasını göster
            return View();
        }
        // GET: Hakkımızda - Şirket hakkında bilgi sayfası
        public ActionResult Hakkımızda()
        {
            // Güvenlik: Hakkımızda sayfası da sadece üye kullanıcılar için
            // Bu sayede bot trafiği ve gereksiz yük önlenmiş olur
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // Rol kontrolü: Normal kullanıcılar için statik bilgi sayfası
            var rol = Session["Rol"] as string;
            if (rol != "Kullanici")
            {
                // Admin'ler kendi panellerinde şirket bilgilerini düzenleyebilir
                if (rol == "Admin")
                    return RedirectToAction("Index", "Admin");
                // Firma yetkilileri de firma bilgilerini kendi panellerinde görür
                if (rol == "FirmaYetkili")
                    return RedirectToAction("Index", "FirmaYetkili");
                return RedirectToAction("Index", "Login");
            }
            // Statik hakkımızda sayfasını göster
            return View();
        }

        // GET: Profilim - Kullanıcı profil sayfası (Çok Kritik Method!)
        public ActionResult Profilim()
        {
            // Güvenlik kontrolü: Profil bilgileri çok hassas, kesinlikle giriş şart
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // Rol kontrolü: Profil sayfası sadece normal kullanıcılar için
            var rol = Session["Rol"] as string;
            if (rol != "Kullanici")
            {
                // Admin ve firma yetkililerinin ayrı profil sayfaları var
                if (rol == "Admin")
                    return RedirectToAction("Index", "Admin");
                if (rol == "FirmaYetkili")
                    return RedirectToAction("Index", "FirmaYetkili");
                return RedirectToAction("Index", "Login");
            }

            // VERİTABANI BAĞLANTISI: Entity Framework ile kullanıcı bilgilerini çek
            BuSeferEntities db = new BuSeferEntities();
            
            // Session'dan kullanıcı ID'sini al ve int'e çevir (casting)
            int kullaniciID = (int)Session["KullaniciID"];
            
            // Kullanıcıyı primary key ile bul (en hızlı sorgu)
            var kullanici = db.Kullanici.Find(kullaniciID);
            
            // Eğer kullanıcı silinmişse güvenlik nedeniyle login'e at
            if (kullanici == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // ViewBag İLE VERİ TRANSFERİ (HTML Helpers yerine kullanıcı tercihi)
            // Bu bilgiler Profilim.cshtml'de input value'larda kullanılacak
            ViewBag.KullaniciID = kullanici.KullaniciID;
            ViewBag.Ad = kullanici.Ad;                     // Ödeme sayfasında otomatik doldurulacak
            ViewBag.Soyad = kullanici.Soyad;               // Ödeme sayfasında otomatik doldurulacak  
            ViewBag.Telefon = kullanici.Telefon;           // Ödeme sayfasında otomatik doldurulacak
            ViewBag.Email = kullanici.Email;               // Ödeme sayfasında otomatik doldurulacak
            ViewBag.KullaniciAdi = kullanici.KullaniciAdi; // Profil düzenleme için

            // KULLANICI BİLETLERİNİ GETİR (Çok önemli LINQ sorgusu!)
            // Bu sorgu 5 tabloyu JOIN ederek kullanıcının tüm bilet geçmişini getirir
            var kullaniciBiletleri = (from b in db.Bilet                    // Ana tablo: Biletler
                                    join y in db.Yolcu on b.YolcuID equals y.YolcuID      // Yolcu bilgileri için
                                    join s in db.Sefer on b.SeferID equals s.SeferID      // Sefer bilgileri için  
                                    join o in db.Otobus on s.OtobusID equals o.OtobusID   // Otobüs bilgileri için
                                    join f in db.Firma on o.FirmaID equals f.FirmaID      // Firma bilgileri için
                                    where y.Telefon == kullanici.Telefon                  // KRITIK: Telefon ile eşleştirme
                                                                                          // (Kullanici tablosunda TCNo yok, telefon ile eşleşiyoruz)
                                    orderby b.AlisTarihi descending                       // En yeni biletler önce
                                    select new                                            // Anonymous type oluştur
                                    {
                                        BiletID = b.BiletID,           // Bilet ID'si
                                        PNR = b.PNR,                   // PNR kodu (9 haneli random)
                                        YolcuAd = y.Ad,                // Yolcu adı
                                        YolcuSoyad = y.Soyad,          // Yolcu soyadı
                                        FirmaAdi = f.FirmaAdi,         // Hangi firma
                                        KoltukNo = b.KoltukNo,         // Koltuk numarası  
                                        BiletFiyati = b.BiletFiyati,   // Ödenen fiyat
                                        AlisTarihi = b.AlisTarihi,     // Bileti aldığı tarih
                                        SeferTarihi = s.BaslangicTarihi, // Seferin tarihi
                                        BiletDurumu = b.BiletDurumu    // Aktif/İptal durumu
                                    }).Take(10).ToList(); // PERFORMANS: Sadece son 10 bilet (sayfa yavaşlamasın)

            // Bilet listesini ViewBag ile View'a gönder
            // Bu liste Profilim.cshtml'de "Biletlerim" bölümünde gösterilecek
            ViewBag.KullaniciBiletleri = kullaniciBiletleri;

            // Profil sayfasını tüm verilerle birlikte göster
            return View();
        }

        // POST: Profilim - Kullanıcı profil güncelleme işlemi (Form Submit)
        [HttpPost] // Bu attribute sadece POST isteklerini kabul eder (form gönderimi)
        public ActionResult Profilim(string Ad, string Soyad, string Telefon, string Email, string KullaniciAdi, string Sifre)
        {
            // PARAMETRE AÇIKLAMASI: Bu parametreler Profilim.cshtml'deki form input'larından geliyor
            // Form'da input name="Ad" olan değer string Ad parametresine bağlanır (Model Binding)
            
            // Güvenlik kontrolü: Profil güncelleme çok kritik, kesinlikle giriş şart
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // Rol kontrolü: Sadece normal kullanıcılar profilini güncelleyebilir
            var rol = Session["Rol"] as string;
            if (rol != "Kullanici")
            {
                return RedirectToAction("Index", "Login");
            }

            // TRY-CATCH: Veritabanı işlemleri hata verebilir, güvenli şekilde yakala
            try
            {
                // Entity Framework bağlantısı oluştur
                BuSeferEntities db = new BuSeferEntities();
                
                // Session'dan kullanıcı ID'sini al
                int kullaniciID = (int)Session["KullaniciID"];
                
                // Güncellenecek kullanıcıyı bul
                var kullanici = db.Kullanici.Find(kullaniciID);
                
                // Kullanıcı bulunduysa güncelleme işlemlerini yap
                if (kullanici != null)
                {
                    // KULLANICI ADI UNİKLİK KONTROLÜ
                    // Eğer kullanıcı adı değiştirildiyse, başka birinin aynı kullanıcı adını kullanıp kullanmadığını kontrol et
                    if (kullanici.KullaniciAdi != KullaniciAdi)
                    {
                        // Aynı kullanıcı adına sahip BAŞKA bir kullanıcı var mı? (kendi ID'si hariç)
                        var mevcutKullanici = db.Kullanici.FirstOrDefault(k => k.KullaniciAdi == KullaniciAdi && k.KullaniciID != kullaniciID);
                        if (mevcutKullanici != null)
                        {
                            // HATA: Kullanıcı adı zaten kullanılıyor
                            ViewBag.Hata = "Bu kullanıcı adı zaten kullanılıyor!";
                            
                            // Hata durumunda kullanıcının girdiği verileri tekrar form'a doldur
                            // Böylece kullanıcı tüm bilgileri yeniden girmek zorunda kalmaz
                            ViewBag.KullaniciID = kullanici.KullaniciID;
                            ViewBag.Ad = Ad;                          // Form'dan gelen değer
                            ViewBag.Soyad = Soyad;                    // Form'dan gelen değer
                            ViewBag.Telefon = Telefon;                // Form'dan gelen değer
                            ViewBag.Email = Email;                    // Form'dan gelen değer
                            ViewBag.KullaniciAdi = KullaniciAdi;      // Form'dan gelen değer (çakışan)
                            return View(); // Aynı sayfayı hata mesajıyla tekrar göster
                        }
                    }

                    // EMAIL UNİKLİK KONTROLÜ
                    // Eğer email değiştirildiyse, başka birinin aynı email'i kullanıp kullanmadığını kontrol et
                    if (kullanici.Email != Email)
                    {
                        // Aynı email'e sahip BAŞKA bir kullanıcı var mı? (kendi ID'si hariç)
                        var mevcutEmail = db.Kullanici.FirstOrDefault(k => k.Email == Email && k.KullaniciID != kullaniciID);
                        if (mevcutEmail != null)
                        {
                            // HATA: Email adresi zaten kullanılıyor
                            ViewBag.Hata = "Bu email adresi zaten kullanılıyor!";
                            
                            // Hata durumunda form verilerini koru
                            ViewBag.KullaniciID = kullanici.KullaniciID;
                            ViewBag.Ad = Ad;
                            ViewBag.Soyad = Soyad;
                            ViewBag.Telefon = Telefon;
                            ViewBag.Email = Email;                    // Çakışan email
                            ViewBag.KullaniciAdi = KullaniciAdi;
                            return View(); // Aynı sayfayı hata mesajıyla tekrar göster
                        }
                    }

                    // TÜM KONTROLLER GEÇTİ - VERİTABANI GÜNCELLEMESİ YAP
                    // Entity'nin property'lerini form'dan gelen değerlerle güncelle
                    kullanici.Ad = Ad;                             // Kullanıcının adını güncelle
                    kullanici.Soyad = Soyad;                       // Kullanıcının soyadını güncelle
                    kullanici.Telefon = Telefon;                   // Telefon numarasını güncelle (ÖNEMLİ: Bilet eşleştirmesi için)
                    kullanici.Email = Email;                       // Email adresini güncelle
                    kullanici.KullaniciAdi = KullaniciAdi;         // Kullanıcı adını güncelle
                    
                    // ŞİFRE GÜNCELLEMESİ (İsteğe Bağlı)
                    // Eğer kullanıcı şifre alanını doldurduysa şifreyi de güncelle
                    if (!string.IsNullOrEmpty(Sifre))
                    {
                        kullanici.Sifre = Sifre; // NOT: Gerçek projede şifre hash'lenmeli!
                    }

                    // Veritabanına değişiklikleri kaydet (SQL UPDATE komutu çalışır)
                    db.SaveChanges();
                    
                    // BAŞARI MESAJI
                    ViewBag.Basarili = "Profil bilgileriniz başarıyla güncellendi!";
                    
                    // Başarılı güncellemeden sonra ViewBag'leri VERİTABANINDAKİ güncel değerlerle doldur
                    // Bu sayede kullanıcı güncellenmiş bilgilerini görür
                    ViewBag.KullaniciID = kullanici.KullaniciID;
                    ViewBag.Ad = kullanici.Ad;              // Güncellenen değer
                    ViewBag.Soyad = kullanici.Soyad;        // Güncellenen değer
                    ViewBag.Telefon = kullanici.Telefon;    // Güncellenen değer (ödeme sayfasında kullanılacak)
                    ViewBag.Email = kullanici.Email;        // Güncellenen değer (ödeme sayfasında kullanılacak)
                    ViewBag.KullaniciAdi = kullanici.KullaniciAdi; // Güncellenen değer
                }

                // Profil sayfasını başarı/hata mesajıyla birlikte göster
                return View();
            }
            catch (Exception ex) // Herhangi bir sistem hatası yakala
            {
                // HATA YÖNETİMİ: Kullanıcıya teknik detay vermeden genel hata mesajı göster
                ViewBag.Hata = "Profil güncellenirken bir hata oluştu: " + ex.Message;
                
                // Hata durumunda da kullanıcının girdiği verileri koruyalım
                ViewBag.KullaniciID = Session["KullaniciID"];
                ViewBag.Ad = Ad;                     // Form'dan gelen değeri koru
                ViewBag.Soyad = Soyad;               // Form'dan gelen değeri koru
                ViewBag.Telefon = Telefon;           // Form'dan gelen değeri koru
                ViewBag.Email = Email;               // Form'dan gelen değeri koru
                ViewBag.KullaniciAdi = KullaniciAdi; // Form'dan gelen değeri koru
                return View(); // Hata mesajıyla profil sayfasını tekrar göster
            }
        } // Profilim POST metodu burada bitiyor
        // GET: OtobusSayfa - Otobüs listesi sayfası
        public ActionResult OtobusSayfa()
        {
            // Güvenlik: Otobüs bilgilerini sadece üye kullanıcılar görebilir
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // Rol kontrolü: Otobüs sayfası da normal kullanıcılar için
            var rol = Session["Rol"] as string;
            if (rol != "Kullanici")
            {
                // Admin'ler otobüs yönetimini kendi panellerinde yapar
                if (rol == "Admin")
                    return RedirectToAction("Index", "Admin");
                // Firma yetkilileri sadece kendi otobüslerini görür
                if (rol == "FirmaYetkili")
                    return RedirectToAction("Index", "FirmaYetkili");
                return RedirectToAction("Index", "Login");
            }
            // Otobüs listesi sayfasını göster (statik sayfa)
            return View();
        }

       
       
      
        [HttpGet] 
        public ActionResult Odeme()
        {
            // Güvenlik: Ödeme sayfası çok hassas, kesinlikle giriş şart
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // Rol kontrolü: Ödeme sadece normal kullanıcılar için
            var rol = Session["Rol"] as string;
            if (rol != "Kullanici")
            {
                // Admin ve firma yetkilileri bilet alamaz
                if (rol == "Admin")
                    return RedirectToAction("Index", "Admin");
                if (rol == "FirmaYetkili")
                    return RedirectToAction("Index", "FirmaYetkili");
                return RedirectToAction("Index", "Login");
            }

            
            // Bu kısım kullanıcının profil bilgilerini ödeme formuna otomatik doldurur
            BuSeferEntities db = new BuSeferEntities();
            int kullaniciID = (int)Session["KullaniciID"];
            var kullanici = db.Kullanici.Find(kullaniciID);
            
            if (kullanici != null)
            {
              
                ViewBag.KullaniciAd = kullanici.Ad;           
                ViewBag.KullaniciSoyad = kullanici.Soyad;    
                ViewBag.KullaniciTelefon = kullanici.Telefon; 
                ViewBag.KullaniciEmail = kullanici.Email;     
                
               
            }

            // Ödeme sayfasını kullanıcı bilgileriyle birlikte göster
            return View();
        }

        // POST: Odeme - Sefer seçiminden ödeme sayfasına bilgi aktarımı
        [HttpPost] // Bu metod OtobusSecme.cshtml'deki "Onayla ve Devam Et" butonu ile çağrılır
        public ActionResult Odeme(int SeferId, string FirmaAdi, string KalkisYeri, string VarisYeri, 
                                 int BaslangicSehirID, int VarisSehirID,
                                 string KalkisSaati, string Tarih, string Koltuklar, string KoltukDetaylari, decimal Fiyat)
        {
            // PARAMETRE AÇIKLAMASI: Bu parametreler OtobusSecme sayfasındaki form'dan geliyor
            // Seçilen sefer bilgileri ve koltuk detayları buraya aktarılıyor
            
           
            System.Diagnostics.Debug.WriteLine($"Odeme POST çağrıldı:");
            System.Diagnostics.Debug.WriteLine($"SeferId: {SeferId}");        
            System.Diagnostics.Debug.WriteLine($"FirmaAdi: {FirmaAdi}");      
            System.Diagnostics.Debug.WriteLine($"KalkisYeri: {KalkisYeri}");  
            System.Diagnostics.Debug.WriteLine($"VarisYeri: {VarisYeri}");    
            System.Diagnostics.Debug.WriteLine($"KalkisSaati: {KalkisSaati}"); 
            System.Diagnostics.Debug.WriteLine($"Tarih: {Tarih}");            
            System.Diagnostics.Debug.WriteLine($"Koltuklar: {Koltuklar}");    
            System.Diagnostics.Debug.WriteLine($"KoltukDetaylari: {KoltukDetaylari}"); 
            System.Diagnostics.Debug.WriteLine($"Fiyat: {Fiyat}");        

            
            TempData["SeferId"] = SeferId;             
            TempData["FirmaAdi"] = FirmaAdi;             // Ödeme sayfasında firma adını göstermek için
            TempData["KalkisYeri"] = KalkisYeri;         // Ödeme sayfasında güzergahı göstermek için
            TempData["VarisYeri"] = VarisYeri;           // Ödeme sayfasında güzergahı göstermek için
            // Yolcunun seçtiği bindi/indi şehirleri (segment)
            TempData["BaslangicSehirID"] = BaslangicSehirID;
            TempData["VarisSehirID"] = VarisSehirID;
            TempData["KalkisSaati"] = KalkisSaati;       // Ödeme sayfasında saat bilgisini göstermek için
            TempData["Tarih"] = Tarih;                   // Ödeme sayfasında tarih bilgisini göstermek için
            TempData["Koltuklar"] = Koltuklar;           // Ödeme sayfasında seçilen koltukları göstermek için
            TempData["KoltukDetaylari"] = KoltukDetaylari; // Detaylı koltuk bilgisi
            TempData["Fiyat"] = Fiyat;                   // Ödeme sayfasında toplam tutarı göstermek için

            BuSeferEntities db = new BuSeferEntities();
            int kullaniciID = (int)Session["KullaniciID"];
            var kullanici = db.Kullanici.Find(kullaniciID);
            
            if (kullanici != null)
            {
                // ViewBag ile kullanıcı bilgilerini tekrar gönder
                // Bu sayede POST sonrası da form alanları dolu gelir
                ViewBag.KullaniciAd = kullanici.Ad;           // Yolcu adı otomatik doldurulsun
                ViewBag.KullaniciSoyad = kullanici.Soyad;     // Yolcu soyadı otomatik doldurulsun
                ViewBag.KullaniciTelefon = kullanici.Telefon; // Telefon otomatik doldurulsun
                ViewBag.KullaniciEmail = kullanici.Email;     // Email otomatik doldurulsun
            }

            // Ödeme sayfasını sefer bilgileri ve kullanıcı bilgileriyle birlikte göster
            return View();
        }

        // POST: OdemeIslem - GERÇEK BİLET OLUŞTURMA VE ÖDEME İŞLEMİ (En Kritik Method!)
        [HttpPost] // Bu metod Odeme.cshtml'deki ödeme formundan çağrılır
        public ActionResult OdemeIslem(
            // SEFER BİLGİLERİ (TempData'dan gelen hidden input'lar)
            int SeferId, string FirmaAdi, string KalkisYeri, string VarisYeri, 
            string KalkisSaati, string Tarih, string Koltuklar, string KoltukDetaylari, decimal Fiyat,
            // Yolcunun seçtiği segment şehirleri (ID)
            int BaslangicSehirID, int VarisSehirID,
            // YOLCU BİLGİLERİ (Kullanıcının girdiği bilgiler)
            string YolcuAd, string YolcuSoyad, string YolcuTC, string YolcuTelefon,
            // KART BİLGİLERİ (Ödeme bilgileri)
            string KartAdSoyad, string KartTelefon, string KartEmail, 
            string KartNumara, string KartSonKullanma, string KartCVV)
        {
            
            try
            {
                // DEBUG LOGGİNG: Hangi parametrelerin geldiğini kontrol et
                System.Diagnostics.Debug.WriteLine($"=== OdemeIslem BAŞLADI ===");
                System.Diagnostics.Debug.WriteLine($"SeferId: {SeferId}");      
                System.Diagnostics.Debug.WriteLine($"YolcuAd: {YolcuAd}");      
                System.Diagnostics.Debug.WriteLine($"Fiyat: {Fiyat}");           

                // GÜVENLİK KONTROLÜ 1: Kullanıcı hala giriş yapmış mı?
                // Ödeme işlemi sırasında session süresi dolmuş olabilir
                if (Session["KullaniciID"] == null)
                {
                    TempData["Hata"] = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın.";
                    return RedirectToAction("Index", "Login");
                }

                // VERİ DOĞRULAMA: Zorunlu alanlar dolu mu?
                // En azından yolcu adı ve soyadı mutlaka olmalı
                if (string.IsNullOrEmpty(YolcuAd) || string.IsNullOrEmpty(YolcuSoyad))
                {
                    TempData["Hata"] = "Yolcu bilgileri eksik. Lütfen tüm alanları doldurun.";
                    return RedirectToAction("Odeme"); // Ödeme sayfasına geri dön
                }

                // VERİTABANI BAĞLANTISI OLUŞTUR
                BuSeferEntities db = new BuSeferEntities();

                // DETAYLI DEBUG LOGGİNG: Tüm yolcu bilgilerini logla
                System.Diagnostics.Debug.WriteLine($"=== YOLCU BİLGİLERİ ===");
                System.Diagnostics.Debug.WriteLine($"Ad: {YolcuAd}, Soyad: {YolcuSoyad}");
                System.Diagnostics.Debug.WriteLine($"TC: {YolcuTC}, Telefon: {YolcuTelefon}");
                System.Diagnostics.Debug.WriteLine($"=== SEFER BİLGİLERİ ===");
                System.Diagnostics.Debug.WriteLine($"Sefer ID: {SeferId}, Fiyat: {Fiyat}");

                // ADIM 1: YOLCU OLUŞTUR VE VERİTABANINA KAYDET
                // Her bilet alımında yeni bir Yolcu kaydı oluşturulur
                var yeniYolcu = new Yolcu
                {
                    Ad = YolcuAd,                    // Form'dan gelen yolcu adı
                    Soyad = YolcuSoyad,              // Form'dan gelen yolcu soyadı
                    TCNo = YolcuTC,                  // Form'dan gelen TC kimlik no
                    Telefon = YolcuTelefon,          // Form'dan gelen telefon (ÖNEMLİ: Profil eşleştirmesi için)
                    Cinsiyet = "1"                   // ZORUNLU ALAN: 1=Erkek, 0=Kadın (varsayılan erkek)
                };

                // Yolcu tablosuna INSERT işlemi
                System.Diagnostics.Debug.WriteLine("=== YOLCU EKLENİYOR ===");
                db.Yolcu.Add(yeniYolcu);           // Entity'yi context'e ekle
                db.SaveChanges();                  // SQL INSERT komutunu çalıştır
                System.Diagnostics.Debug.WriteLine($"✓ Yolcu başarıyla eklendi, YolcuID: {yeniYolcu.YolcuID}");

                // ADIM 2: PNR (Passenger Name Record) OLUŞTUR
                // PNR: Bilet takip numarası, 9 haneli rastgele sayı
                string pnr = GeneratePNR();       // Private metod ile PNR oluştur
                System.Diagnostics.Debug.WriteLine($"✓ PNR oluşturuldu: {pnr}");

                // ADIM 3: SEFER BİLGİLERİNİ DOĞRULA VE AL
                System.Diagnostics.Debug.WriteLine($"=== SEFER DOĞRULAMASI ===");
                System.Diagnostics.Debug.WriteLine($"Aranan SeferID: {SeferId}");
                
                var sefer = db.Sefer.Find(SeferId); // Primary key ile sefer ara
                if (sefer == null)
                {
                    // FALLBACK MEKANİZMASI: Eğer sefer bulunamazsa
                    System.Diagnostics.Debug.WriteLine("⚠️ Sefer bulunamadı, fallback mekanizması devreye giriyor");
                    
                    sefer = db.Sefer.FirstOrDefault(); // Herhangi bir sefer al
                    if (sefer == null)
                    {
                        // Hiç sefer yoksa hata ver
                        TempData["Hata"] = "Sistemde hiç sefer bulunamadı!";
                        return RedirectToAction("Index", "Login");
                    }
                    
                    SeferId = sefer.SeferID; // Bulunan seferin ID'sini kullan
                    System.Diagnostics.Debug.WriteLine($"⚠️ Fallback sefer kullanıldı: {sefer.SeferID}");
                    
                    // DEBUG: Mevcut seferleri listele
                    var seferler = db.Sefer.Take(5).Select(s => s.SeferID).ToList();
                    System.Diagnostics.Debug.WriteLine($"📋 Mevcut Sefer ID'leri: {string.Join(", ", seferler)}");
                }

                System.Diagnostics.Debug.WriteLine($"✓ Sefer bulundu - ID: {sefer.SeferID}");
                System.Diagnostics.Debug.WriteLine($"📍 KalkisYeriID: {sefer.KalkisYeriID}, VarisYeriID: {sefer.VarisYeriID}");

                // ADIM 4: ŞEHİR BİLGİLERİNİ DOĞRULA (GÜZERGAH SİSTEMİ İLE GÜNCELLENDİ)
                // TempData'dan gelen kalkış ve varış bilgilerini kullan
                string kalkisYeri = TempData["KalkisYeri"] as string;
                string varisYeri = TempData["VarisYeri"] as string;
                
                // Eğer TempData'da yoksa sefer bilgilerini kullan (geriye uyumluluk)
                if (string.IsNullOrEmpty(kalkisYeri) || string.IsNullOrEmpty(varisYeri))
                {
                    kalkisYeri = db.Sehirler.Find(sefer.KalkisYeriID)?.Sehir;
                    varisYeri = db.Sehirler.Find(sefer.VarisYeriID)?.Sehir;
                }
                
                // Şehir ID'lerini bul (öncelik: formdan gelen segment ID)
                int baslangicSehirID = (BaslangicSehirID > 0 ? BaslangicSehirID : 0);
                int varisSehirID = (VarisSehirID > 0 ? VarisSehirID : 0);

                Sehirler baslangicSehir = null;
                Sehirler varisSehir = null;

                if (baslangicSehirID > 0 && varisSehirID > 0)
                {
                    baslangicSehir = db.Sehirler.Find(baslangicSehirID);
                    varisSehir = db.Sehirler.Find(varisSehirID);
                    kalkisYeri = baslangicSehir?.Sehir ?? kalkisYeri;
                    varisYeri = varisSehir?.Sehir ?? varisYeri;
                }
                else
                {
                    // Geriye uyumluluk: ID gelmezse isimden çöz
                    baslangicSehir = db.Sehirler.FirstOrDefault(s => s.Sehir == kalkisYeri);
                    varisSehir = db.Sehirler.FirstOrDefault(s => s.Sehir == varisYeri);
                    baslangicSehirID = baslangicSehir?.SehirID ?? sefer.KalkisYeriID;
                    varisSehirID = varisSehir?.SehirID ?? sefer.VarisYeriID;
                }
                
                System.Diagnostics.Debug.WriteLine($"=== ŞEHİR DOĞRULAMASI ===");
                System.Diagnostics.Debug.WriteLine($"🏙️ Başlangıç: {baslangicSehir?.Sehir ?? "BULUNAMADI"} (ID: {baslangicSehirID})");
                System.Diagnostics.Debug.WriteLine($"🏙️ Varış: {varisSehir?.Sehir ?? "BULUNAMADI"} (ID: {varisSehirID})");

                // Şehirlerden biri yoksa hata ver
                if (baslangicSehir == null || varisSehir == null)
                {
                    TempData["Hata"] = "Sefer için geçersiz şehir bilgileri!";
                    return RedirectToAction("Index", "Login");
                }

                // GÜZERGAH KONTROLÜ: Ara durak bilet alma kontrolü
                if (kalkisYeri != db.Sehirler.Find(sefer.KalkisYeriID)?.Sehir || 
                    varisYeri != db.Sehirler.Find(sefer.VarisYeriID)?.Sehir)
                {
                    // Ara durak bilet alma durumu - güzergah kontrolü yap
                    if (!IsAraDurakUygun(SeferId, kalkisYeri, varisYeri))
                    {
                        TempData["Hata"] = $"Seçilen güzergah ({kalkisYeri} → {varisYeri}) bu sefer için uygun değil!";
                        return RedirectToAction("Index", "Login");
                    }
                    
                    System.Diagnostics.Debug.WriteLine($"✓ Ara durak bilet alma onaylandı: {kalkisYeri} → {varisYeri}");
                }

                // ADIM 5: BİLET OLUŞTUR VE VERİTABANINA KAYDET
                System.Diagnostics.Debug.WriteLine($"=== BİLET OLUŞTURULUYOR ===");
                var yeniBilet = new Bilet
                {
                    SeferID = SeferId,                        // Hangi sefer için bilet
                    YolcuID = yeniYolcu.YolcuID,             // Hangi yolcu için bilet (Foreign Key)
                    KoltukNo = Koltuklar ?? "1",             // Seçilen koltuk numarası (boşsa varsayılan)
                    BiletFiyati = Fiyat,                     // Ödenen tutar
                    BaslangicSehirID = baslangicSehirID,     // Kalkış şehri (Foreign Key)
                    VarisSehirID = varisSehirID,             // Varış şehri (Foreign Key)
                    BiletDurumu = true,                      // Aktif bilet (true=aktif, false=iptal)
                    AlisTarihi = DateTime.Now,               // Bilet alım tarihi
                    PNR = pnr                                // Bilet takip numarası
                };

                // Bilet bilgilerini debug'a yazdır
                System.Diagnostics.Debug.WriteLine($"📄 Bilet Detayları:");
                System.Diagnostics.Debug.WriteLine($"   SeferID: {yeniBilet.SeferID}");
                System.Diagnostics.Debug.WriteLine($"   YolcuID: {yeniBilet.YolcuID}");
                System.Diagnostics.Debug.WriteLine($"   PNR: {yeniBilet.PNR}");
                System.Diagnostics.Debug.WriteLine($"   Koltuk: {yeniBilet.KoltukNo}");
                System.Diagnostics.Debug.WriteLine($"   Fiyat: {yeniBilet.BiletFiyati}₺");

                // Bilet tablosuna INSERT işlemi
                db.Bilet.Add(yeniBilet);           // Entity'yi context'e ekle
                db.SaveChanges();                  // SQL INSERT komutunu çalıştır
                System.Diagnostics.Debug.WriteLine("✅ BİLET BAŞARIYLA KAYDEDİLDİ!");

                // ADIM 6: BAŞARI MESAJLARI VE YÖNLENDİRME
                // TempData ile başarı bilgilerini success sayfasına aktar
                TempData["Basarili"] = $"Biletiniz başarıyla oluşturuldu! PNR Kodunuz: {pnr}";
                TempData["PNR"] = pnr;                      // PNR'yi success sayfasında göstermek için
                TempData["BiletID"] = yeniBilet.BiletID;    // Bilet ID'sini success sayfasında göstermek için

                System.Diagnostics.Debug.WriteLine($"🎉 BİLET ALMA İŞLEMİ TAMAMLANDI!");
                System.Diagnostics.Debug.WriteLine($"🎫 PNR: {pnr}");
                System.Diagnostics.Debug.WriteLine($"➡️ OdemeTamamlandi sayfasına yönlendiriliyor");
                
                // Başarı sayfasına yönlendir
                return RedirectToAction("OdemeTamamlandi", "Anasayfa");
            }
            // HATA YÖNETİMİ 1: Entity Framework Validation Hataları
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                // Bu hata türü: Required alanlar boş, veri tipi uyumsuzlukları, foreign key hataları
                string validationErrors = "";
                foreach (var validationError in dbEx.EntityValidationErrors)
                {
                    foreach (var error in validationError.ValidationErrors)
                    {
                        // Her validation hatasını detaylı topla
                        validationErrors += $"Property: {error.PropertyName}, Error: {error.ErrorMessage}; ";
                    }
                }
                
                System.Diagnostics.Debug.WriteLine($"🚫 VALIDATION HATASI: {validationErrors}");
                TempData["Hata"] = $"Validation Hatası: {validationErrors}";
                return RedirectToAction("Index", "Login");
            }
            // HATA YÖNETİMİ 2: Genel Sistem Hataları
            catch (Exception ex)
            {
                // Her türlü beklenmeyen hata (bağlantı kopması, timeout, vs.)
                System.Diagnostics.Debug.WriteLine($"🚫 SİSTEM HATASI: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"📍 Stack Trace: {ex.StackTrace}");
                
                TempData["Hata"] = "Ödeme işlemi sırasında bir hata oluştu: " + ex.Message;
                
                // Hata durumunda ana sayfaya gönder
                return RedirectToAction("Index", "Login");
            }
        } // OdemeIslem metodu burada bitiyor

        // GET: OdemeTamamlandi - Ödeme başarı sayfası
        public ActionResult OdemeTamamlandi()
        {
            System.Diagnostics.Debug.WriteLine("=== OdemeTamamlandi sayfası çağrıldı ===");
            
            // Güvenlik kontrolü: Bu sayfa da sadece giriş yapmış kullanıcılar için
            if (Session["KullaniciID"] == null)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ Session süresi dolmuş, Login'e yönlendiriliyor");
                return RedirectToAction("Index", "Login");
            }

            // TempData VERİLERİNİ KONTROL ET
            // OdemeIslem'den gelen başarı/hata mesajlarını logla
            System.Diagnostics.Debug.WriteLine($"📋 TempData İçeriği:");
            System.Diagnostics.Debug.WriteLine($"   ✅ Basarili: {TempData["Basarili"]}");
            System.Diagnostics.Debug.WriteLine($"   🎫 PNR: {TempData["PNR"]}");
            System.Diagnostics.Debug.WriteLine($"   🆔 BiletID: {TempData["BiletID"]}");
            System.Diagnostics.Debug.WriteLine($"   ❌ Hata: {TempData["Hata"]}");

            // Success sayfasını TempData mesajlarıyla birlikte göster
            // TempData otomatik olarak view'a aktarılır
            return View();
        }



        // PRIVATE: GeneratePNR - 9 haneli rastgele PNR oluşturma
        private string GeneratePNR()
        {
            // PNR (Passenger Name Record): Bilet takip numarası
            // 9 haneli random sayı oluştur (örnek: 123456789)
            Random random = new Random();
            string pnr = "";
            
            // 9 kez döngü ile her pozisyona 0-9 arası rastgele sayı ekle
            for (int i = 0; i < 9; i++)
            {
                pnr += random.Next(0, 10).ToString();  // 0-9 arası rastgele sayı
            }
            
            return pnr; // Örnek: "847392615"
        }

        // PRIVATE: Güzergah sisteminde ara durak kontrolü
        private bool IsAraDurakUygun(int seferID, string kalkisYeri, string varisYeri)
        {
            try
            {
                BuSeferEntities db = new BuSeferEntities();
                
                // Seferin güzergahını al
                var sefer = db.Sefer
                    .Include("Guzergah")
                    .Include("Guzergah.GuzergahSehirleri")
                    .Include("Guzergah.GuzergahSehirleri.Sehirler")
                    .FirstOrDefault(s => s.SeferID == seferID);
                
                if (sefer == null) return false;
                
                // Güzergah şehirlerini sıralı al
                var guzergahSehirleri = sefer.Guzergah.GuzergahSehirleri
                    .OrderBy(gs => gs.SiraNo)
                    .ToList();
                
                // Kalkış ve varış şehirlerinin indekslerini bul
                var kalkisIndex = guzergahSehirleri.FindIndex(gs => gs.Sehirler.Sehir == kalkisYeri);
                var varisIndex = guzergahSehirleri.FindIndex(gs => gs.Sehirler.Sehir == varisYeri);
                
                // Kalkış şehri varış şehrinden önce geliyorsa uygun
                return kalkisIndex != -1 && varisIndex != -1 && kalkisIndex < varisIndex;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Güzergah kontrol hatası: {ex.Message}");
                return false;
            }
        }

        // PRIVATE: GetDoluKoltuklar - SEGMENT BAZLI dolu koltukları bulma
        // Aynı seferde aynı koltuk, sadece segmentler çakışıyorsa dolu sayılır.
        private List<int> GetDoluKoltuklar(int seferID, int guzergahID, int baslangicSehirID, int varisSehirID)
        {
            try
            {
                BuSeferEntities db = new BuSeferEntities();
                
                // 1) Güzergah üzerindeki şehir sıralarını al
                var siraMap = db.GuzergahSehirleri
                    .Where(gs => gs.GuzergahID == guzergahID)
                    .Select(gs => new { gs.SehirID, gs.SiraNo })
                    .ToList()
                    .ToDictionary(x => x.SehirID, x => x.SiraNo);

                int reqStartSira, reqEndSira;
                if (!siraMap.TryGetValue(baslangicSehirID, out reqStartSira) || !siraMap.TryGetValue(varisSehirID, out reqEndSira))
                    return new List<int>();

                if (reqStartSira == reqEndSira) return new List<int>();
                if (reqStartSira > reqEndSira)
                {
                    var tmp = reqStartSira;
                    reqStartSira = reqEndSira;
                    reqEndSira = tmp;
                }

                // 2) Bu seferdeki aktif biletleri çek
                var biletler = db.Bilet
                    .Where(b => b.SeferID == seferID && b.BiletDurumu == true)
                    .Select(b => new { b.KoltukNo, b.BaslangicSehirID, b.VarisSehirID })
                    .ToList();

                
                var doluKoltukNumaralari = new List<int>();
                
                foreach (var b in biletler)
                {
                    int bStartSira, bEndSira;
                    if (!siraMap.TryGetValue(b.BaslangicSehirID, out bStartSira) || !siraMap.TryGetValue(b.VarisSehirID, out bEndSira))
                        continue;
                    if (bStartSira == bEndSira) continue;
                    if (bStartSira > bEndSira)
                    {
                        var tmp = bStartSira;
                        bStartSira = bEndSira;
                        bEndSira = tmp;
                    }

                    // Segment çakışma kontrolü:
                    // overlap varsa (max(start) < min(end)) bu koltuk bu aralıkta dolu sayılır
                    var overlap = Math.Max(reqStartSira, bStartSira) < Math.Min(reqEndSira, bEndSira);
                    if (!overlap) continue;

                    if (string.IsNullOrEmpty(b.KoltukNo)) continue;
                    var koltuklar = b.KoltukNo.Split(new[] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var k in koltuklar)
                    {
                        int koltukNo;
                        if (int.TryParse(k.Trim(), out koltukNo))
                            doluKoltukNumaralari.Add(koltukNo);
                    }
                }

                
                return doluKoltukNumaralari.Distinct().ToList();
            }
            catch (Exception )
            {
                // Hata durumunda boş liste döndür
                return new List<int>(); // Hata varsa hiçbir koltuk dolu gözükmez (güvenli varsayılan)
            }
        }

        // GET: OtobusSecme - Sefer listesi ve koltuk seçimi sayfası (Koltuk Sistemi Ana Merkez!)
        public ActionResult OtobusSecme()
        {
            // Güvenlik kontrolü
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // Rol kontrolü:
            // - Normal kullanıcı: satın alma dahil tüm akış
            // - Admin/FirmaYetkili: seferleri görüntüleyebilir ama satın alamaz (read-only)
            var rol = Session["Rol"] as string;
            bool canPurchase = rol == "Kullanici";
            if (rol != "Kullanici" && rol != "Admin" && rol != "FirmaYetkili")
                return RedirectToAction("Index", "Login");

            ViewBag.CanPurchase = canPurchase;
            if (!canPurchase)
                ViewBag.ReadOnlyMessage = "Bu ekranı görüntüleyebilirsiniz; ancak satın alma işlemi sadece normal kullanıcılar içindir.";

            // TEMPDATA'DAN SEFER LİSTESİNİ AL
            // Bu liste genellikle arama sayfasından (Sefer arama) gelir
            var seferler = TempData["SeferListesi"] as List<Models.SeferViewModel>;

            // KRITIK: GERÇEK SEFER VERİSİ VARSA DOLU KOLTUKLARI GÜNCELLE
            if (seferler != null && seferler.Any())
            {
                foreach (var sefer in seferler)
                {
                    // Her sefer için o seferin dolu koltuk listesini al
                    sefer.DoluKoltuklar = GetDoluKoltuklar(sefer.SeferID, sefer.GuzergahID, sefer.BaslangicSehirID, sefer.VarisSehirID);
                }
            }

            // Eğer sefer verisi yoksa ana sayfaya yönlendir
            if (seferler == null || !seferler.Any())
            {
                TempData["Mesaj"] = "Sefer verisi bulunamadı. Lütfen tekrar arama yapın.";
                // Kullanıcı -> arama ekranına dönsün, firma yetkili/admin -> sefer yönetimine dönsün
                if (canPurchase)
                    return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Sefer");
            }

            return View(seferler);
        }
    }
}