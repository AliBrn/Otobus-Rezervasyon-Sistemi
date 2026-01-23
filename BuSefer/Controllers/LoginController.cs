using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BuSefer.Controllers
{
    
    public class LoginController : Controller
    {
      
        BuSeferEntities db = new BuSeferEntities();

        // GET: Login/Cikis - Çıkış (Session temizleme)
        // Not: UI'da sadece Admin ve FirmaYetkilisi için gösteriyoruz ama endpoint genel çalışabilir.
        [HttpGet]
        public ActionResult Cikis()
        {
            try
            {
                if (Session != null)
                {
                    Session.Remove("KullaniciID");
                    Session.Remove("Rol");
                    Session.Remove("FirmaID");
                    Session.Clear();
                    Session.Abandon();
                }
            }
            catch
            {
                // fail-safe: çıkış her koşulda login'e dönsün
            }

            return RedirectToAction("Index", "Login");
        }
        
        // GET: Login - Giriş sayfası görüntüleme
        public ActionResult Index()
        {
            // Basit login formu göster (statik sayfa)
            return View();
        }
        
        // GET: Login/SifremiUnuttum - Şifre değiştirme sayfası
        // Not: Bu akış mevcut yapıda session tabanlıdır; kullanıcı giriş yapmadıysa sadece bilgilendirme gösterir.
        public ActionResult SifremiUnuttum()
        {
            return View();
        }

        // POST: Login/SifremiUnuttum - Şifre değiştirme işlemi
        [HttpPost]
        public ActionResult SifremiUnuttum(string KullaniciAdi, string EskiSifre, string YeniSifre, string YeniSifreTekrar)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(KullaniciAdi))
                {
                    ViewBag.Hata = "Kullanıcı adınızı girin.";
                    return View();
                }

                if (string.IsNullOrWhiteSpace(EskiSifre) ||
                    string.IsNullOrWhiteSpace(YeniSifre) ||
                    string.IsNullOrWhiteSpace(YeniSifreTekrar))
                {
                    ViewBag.Hata = "Lütfen tüm alanları doldurun.";
                    return View();
                }

                if (YeniSifre != YeniSifreTekrar)
                {
                    ViewBag.Hata = "Yeni şifre ve yeni şifre tekrarı aynı olmalıdır.";
                    return View();
                }

                // (Basit) minimum uzunluk kontrolü – mevcut kayıt sayfasındaki minlength=6 ile uyumlu olsun
                if (YeniSifre.Length < 6)
                {
                    ViewBag.Hata = "Yeni şifre en az 6 karakter olmalıdır.";
                    return View();
                }

                var kullanici = db.Kullanici.FirstOrDefault(k => k.KullaniciAdi == KullaniciAdi);
                if (kullanici == null)
                {
                    ViewBag.Hata = "Kullanıcı bulunamadı.";
                    return View();
                }

                if (kullanici.Sifre != EskiSifre)
                {
                    ViewBag.Hata = "Eski şifre hatalı.";
                    return View();
                }

                // Şifreyi güncelle
                kullanici.Sifre = YeniSifre;
                db.SaveChanges();

                TempData["Basarili"] = "Şifreniz başarıyla güncellendi. Lütfen tekrar giriş yapın.";

                // Güvenlik: Şifre değişince kullanıcıyı çıkışa zorla
                // NOT: TempData Session kullandığı için Session.Abandon/Clear burada mesajı öldürür.
                // Bu yüzden sadece kimlik/rol bilgilerini temizliyoruz; TempData taşınabilsin.
                if (Session != null)
                {
                    Session.Remove("KullaniciID");
                    Session.Remove("Rol");
                    Session.Remove("FirmaID");
                }

                return RedirectToAction("Index", "Login");
            }
            catch (Exception ex)
            {
                ViewBag.Hata = "Şifre değiştirme sırasında bir hata oluştu: " + ex.Message;
                return View();
            }
        }
        
        // POST: Login - Giriş işlemi (En Kritik Metod!)
        [HttpPost] // Login formundan gelen POST isteği
        public ActionResult Login(string KullaniciAdi, string Sifre)
        {
            // Bu metod tüm sistemin giriş kapısıdır - session'ları burada oluşturuyoruz
            
            // ADIM 1: KİMLİK DOĞRULAMA
            // Kullanıcı adı ve şifre ile veritabanında eşleşme ara
            var kullanici = db.Kullanici.FirstOrDefault(k => k.KullaniciAdi == KullaniciAdi && k.Sifre == Sifre && k.Sil != false);

            // Eğer kullanıcı bulunamazsa hata ver
            if (kullanici == null)
            {
                ViewBag.Hata = "Kullanıcı kayıtlı değil veya şifre yanlış!";
                return View("Index"); // Login sayfasını hata mesajıyla tekrar göster
            }

            // ADIM 2: TEMEL SESSION OLUŞTUR
            // Bu session tüm sistemde kullanıcı kimliği için kullanılır
            Session["KullaniciID"] = kullanici.KullaniciID;

            // ADIM 3: ROL BELİRLEME VE YÖNLENDİRME
            
            // 3A: ADMİN KONTROLÜ
            // Admin tablosunda bu kullanıcı var mı?
            var admin = db.Admin.FirstOrDefault(a => a.KullaniciID == kullanici.KullaniciID);
            if (admin != null)
            {
                Session["Rol"] = "Admin";                    // Admin rolü ata
                return RedirectToAction("Index", "Admin");   // Admin paneline yönlendir
            }

            // 3B: FİRMA YETKİLİSİ KONTROLÜ
            // FirmaPersonel tablosunda bu kullanıcı var mı?
            var firmaYetkili = db.FirmaPersonel.FirstOrDefault(f => f.KullaniciID == kullanici.KullaniciID);
            if (firmaYetkili != null)
            {
                Session["Rol"] = "FirmaYetkili";             // Firma yetkili rolü ata
                Session["FirmaID"] = firmaYetkili.FirmaID;   // Hangi firmaya ait olduğunu kaydet
                return RedirectToAction("Index", "FirmaPanel"); // Firma paneline yönlendir
            }

            // 3C: NORMAL KULLANICI (Varsayılan)
            // Ne admin ne de firma yetkilisi değilse normal kullanıcıdır
            Session["Rol"] = "Kullanici";                    // Normal kullanıcı rolü ata
            return RedirectToAction("Index", "Anasayfa");    // Ana sayfaya yönlendir
        }

        // GET: KayitOl - Kayıt sayfası görüntüleme
        public ActionResult KayitOl()
        {
            
            return View();
        }
        [HttpPost] 
        public ActionResult KayitOl(string Ad, string Soyad, string Telefon, string Email, string KullaniciAdi, string Sifre)
        { 
            try
            {
                var mevcutKullanici = db.Kullanici.FirstOrDefault(k => k.KullaniciAdi == KullaniciAdi);
                if (mevcutKullanici != null)
                {
                    ViewBag.Hata = "Bu kullanıcı adı zaten kullanılıyor!";
                    return View(); 
                }
                var mevcutEmail = db.Kullanici.FirstOrDefault(k => k.Email == Email);
                if (mevcutEmail != null)
                {
                    ViewBag.Hata = "Bu email adresi zaten kullanılıyor!";
                    return View(); 
                }

                var yeniKullanici = new Kullanici
                {
                    Ad = Ad,                         
                    Soyad = Soyad,                   
                    Telefon = Telefon,               
                    Email = Email,                  
                    KullaniciAdi = KullaniciAdi,     
                    Sifre = Sifre,
                    Sil = true // aktif kullanıcı
                };
                db.Kullanici.Add(yeniKullanici);    
                db.SaveChanges();                   

                // BAŞARI: Login'e yönlendir (istenen davranış)
                TempData["Basarili"] = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
                return RedirectToAction("Index", "Login");
            }
            catch (Exception ex)
            {
                // HATA YÖNETİMİ: Herhangi bir sistem hatası durumunda
                ViewBag.Hata = "Kayıt sırasında bir hata oluştu: " + ex.Message;
                return View(); // Kayıt sayfasını hata mesajıyla tekrar göster
            }
        }
    }
}