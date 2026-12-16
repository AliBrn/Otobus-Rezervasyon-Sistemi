using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using BuSefer.Infrastructure;

namespace BuSefer.Controllers
{
    public class LoginController : Controller
    {
        BuSeferEntities db = new BuSeferEntities();

        private const string GirisTuru = "giris";
        private const string SifirlamaTuru = "sifirlama";

        private void OturumuKapat()
        {
            try
            {
                if (Session != null) { Session.Clear(); Session.Abandon(); }
                // Oturum çerezini sil: sonraki istekte yeni bir oturum numarası verilir (oturum sabitleme saldırısına karşı)
                Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", "") { Expires = DateTime.Now.AddDays(-1), HttpOnly = true, Path = "/" });
                Response.Cookies.Add(new HttpCookie("bsg", "") { Expires = DateTime.Now.AddDays(-1), HttpOnly = true, Path = "/" });
            }
            catch { }
        }

        private string Ip { get { return GirisKilidi.IstemciIp(Request); } }

        // GET: Login/Cikis
        [HttpGet]
        public ActionResult Cikis()
        {
            OturumuKapat();
            return RedirectToAction("Index", "Login");
        }

        // GET: Login/Index
        public ActionResult Index(string durum)
        {
            // Zaten giriş yapmış kullanıcı (ana adres ya da yetkisi olmayan bir sayfadan yönlendirme) kendi ana sayfasına gider
            if (Session["KullaniciID"] != null)
                return Redirect(OturumRolu.AnaSayfa(Session["Rol"] as string));
            if (durum == "yetki") ViewBag.Hata = "Hesabınızın yetkileri değişti veya hesabınız kapatıldı. Lütfen tekrar giriş yapın.";
            if (durum == "zaman") ViewBag.Hata = "Oturum süreniz doldu. Lütfen tekrar giriş yapın.";
            // Giriş yapılmamış oturumu kapat: girişte her zaman yeni bir oturum numarası kullanılır
            OturumuKapat();
            return View("Index");
        }

        // POST: Login/Login
        [HttpPost]
        public ActionResult Login(string KullaniciAdi, string Sifre)
        {
            KullaniciAdi = (KullaniciAdi ?? "").Trim();
            var kalan = GirisKilidi.KalanDakika(GirisTuru, KullaniciAdi, Ip);
            if (kalan.HasValue)
            {
                ViewBag.Hata = "Çok sayıda hatalı giriş denemesi yapıldı. Lütfen " + kalan + " dakika sonra tekrar deneyin.";
                return View("Index");
            }

            var kullanici = string.IsNullOrEmpty(KullaniciAdi) ? null
                : db.Kullanici.FirstOrDefault(k => k.KullaniciAdi == KullaniciAdi && k.Sil != false);
            if (kullanici == null || !SifreServisi.Dogrula(Sifre, kullanici.Sifre))
            {
                GirisKilidi.HataEkle(GirisTuru, KullaniciAdi, Ip);
                var simdiKilitli = GirisKilidi.KalanDakika(GirisTuru, KullaniciAdi, Ip);
                ViewBag.Hata = simdiKilitli.HasValue
                    ? "Çok sayıda hatalı giriş denemesi yapıldı. Hesabınız " + simdiKilitli + " dakika boyunca girişe kapatıldı."
                    : "Kullanıcı adı veya şifre hatalı.";
                ViewBag.KullaniciAdi = KullaniciAdi;
                return View("Index");
            }

            var rol = OturumRolu.Belirle(db, kullanici.KullaniciID);
            if (rol == null)
            {
                ViewBag.Hata = "Kullanıcı adı veya şifre hatalı.";
                return View("Index");
            }

            GirisKilidi.Temizle(GirisTuru, KullaniciAdi);
            if (!SifreServisi.HashliMi(kullanici.Sifre))
            {
                kullanici.Sifre = SifreServisi.Hashle(Sifre);
                db.SaveChanges();
            }
            // Önceki hesabın tüm oturum verilerini temizle: hesap değiştirince eskisi kalmasın
            Session.Clear();
            Session["KullaniciID"] = kullanici.KullaniciID;
            rol.Yaz(Session);
            // Oturumun zaman aşımıyla mı yoksa hiç açılmadığı için mi düştüğünü ayırt etmek için (içeriği yok)
            Response.Cookies.Add(new HttpCookie("bsg", "1") { HttpOnly = true, Path = "/" });
            return Redirect(OturumRolu.AnaSayfa(rol.Rol));
        }

        // GET: Login/KayitOl
        public ActionResult KayitOl()
        {
            return View();
        }

        // Yeni müşteri kaydı: girdiler doğrulanır, şifre BCrypt ile hashlenerek saklanır.
        [HttpPost]
        public ActionResult KayitOl(string Ad, string Soyad, string Telefon, string Email, string KullaniciAdi, string Sifre, string SifreTekrar)
        {
            ViewBag.Form = new Dictionary<string, string> { { "Ad", Ad }, { "Soyad", Soyad }, { "Telefon", Telefon }, { "Email", Email }, { "KullaniciAdi", KullaniciAdi } };
            try
            {
                var hata = GirdiDogrulama.KayitHatasi(Ad, Soyad, Telefon, Email, KullaniciAdi) ?? SifreServisi.KuralHatasi(Sifre);
                if (hata == null && SifreTekrar != null && Sifre != SifreTekrar) hata = "Şifreler eşleşmiyor.";
                if (hata != null) { ViewBag.Hata = hata; return View(); }

                KullaniciAdi = KullaniciAdi.Trim();
                var email = Email.Trim().ToLowerInvariant();
                if (db.Kullanici.Any(k => k.KullaniciAdi == KullaniciAdi)) { ViewBag.Hata = "Bu kullanıcı adı zaten kullanılıyor."; return View(); }
                if (db.Kullanici.Any(k => k.Email == email)) { ViewBag.Hata = "Bu e-posta adresiyle zaten bir hesap var."; return View(); }

                db.Kullanici.Add(new Kullanici
                {
                    Ad = Ad.Trim(),
                    Soyad = Soyad.Trim(),
                    Telefon = GirdiDogrulama.TelefonNormal(Telefon),
                    Email = email,
                    KullaniciAdi = KullaniciAdi,
                    Sifre = SifreServisi.Hashle(Sifre),
                    Sil = true
                });
                db.SaveChanges();

                TempData["Basarili"] = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
                return RedirectToAction("Index", "Login");
            }
            catch (Exception ex)
            {
                ViewBag.Hata = HataKaydi.Mesaj(ex);
                return View();
            }
        }

        // ---------------- Şifre sıfırlama (e-postayla tek kullanımlık bağlantı) ----------------

        // GET: Login/SifremiUnuttum
        public ActionResult SifremiUnuttum()
        {
            return View();
        }

        // Şifre sıfırlama isteği: tek kullanımlık, süreli bağlantı üretilir (deneme sınırı vardır).
        [HttpPost]
        public ActionResult SifremiUnuttum(string KullaniciAdiVeyaEmail)
        {
            var giris = (KullaniciAdiVeyaEmail ?? "").Trim();
            if (string.IsNullOrEmpty(giris)) { ViewBag.Hata = "Kullanıcı adınızı veya e-posta adresinizi girin."; return View(); }

            var kalan = GirisKilidi.KalanDakika(SifirlamaTuru, giris, Ip);
            if (kalan.HasValue) { ViewBag.Hata = "Çok sayıda istek yapıldı. Lütfen " + kalan + " dakika sonra tekrar deneyin."; return View(); }
            GirisKilidi.HataEkle(SifirlamaTuru, giris, Ip, 3); // 15 dakikada en fazla 3 istek

            const string genelMesaj = "Bu bilgilere ait bir hesap varsa, şifre sıfırlama bağlantısı kayıtlı e-posta adresine gönderildi. Bağlantı 30 dakika geçerlidir.";
            try
            {
                var lower = giris.ToLowerInvariant();
                var k = db.Kullanici.FirstOrDefault(x => (x.KullaniciAdi == giris || x.Email == lower || x.Email == giris) && x.Sil != false);
                if (k != null)
                {
                    var token = TokenUretici.Yeni();
                    // Önceki kullanılmamış bağlantıları geçersiz kıl
                    db.Database.ExecuteSqlCommand("UPDATE dbo.SifreSifirlama SET KullanildiMi = 1 WHERE KullaniciID = @k AND KullanildiMi = 0", new SqlParameter("@k", k.KullaniciID));
                    db.Database.ExecuteSqlCommand("INSERT INTO dbo.SifreSifirlama (KullaniciID, TokenHash, SonGecerlilik, IstekIp) VALUES (@k, @t, @s, @ip)",
                        new SqlParameter("@k", k.KullaniciID), new SqlParameter("@t", TokenUretici.Sha256(token)),
                        new SqlParameter("@s", DateTime.Now.AddMinutes(30)), new SqlParameter("@ip", (Ip ?? "").Length > 45 ? Ip.Substring(0, 45) : (Ip ?? "")));

                    var link = Request.Url.GetLeftPart(UriPartial.Authority) + Url.Action("SifreYenile", "Login", new { token });
                    EpostaGonder(k.Email, "BuSefer şifre sıfırlama",
                        "Merhaba " + k.Ad + ",\n\nŞifrenizi sıfırlamak için aşağıdaki bağlantıyı açın. Bağlantı 30 dakika geçerlidir ve bir kez kullanılabilir.\n\n" + link +
                        "\n\nBu isteği siz yapmadıysanız bu e-postayı yok sayabilirsiniz; şifreniz değişmez.\n\nBuSefer");

                    // Geliştirme ortamında (yerel bilgisayar) e-posta sunucusu olmadığı için bağlantı ekranda da gösterilir
                    if (Request.IsLocal) ViewBag.GelistirmeLinki = link;
                }
                ViewBag.Basarili = genelMesaj;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Hata = HataKaydi.Mesaj(ex);
                return View();
            }
        }

        private void EpostaGonder(string kime, string konu, string metin)
        {
            using (var smtp = new SmtpClient())
            {
                if (smtp.DeliveryMethod == SmtpDeliveryMethod.SpecifiedPickupDirectory && !string.IsNullOrEmpty(smtp.PickupDirectoryLocation)
                    && !System.IO.Path.IsPathRooted(smtp.PickupDirectoryLocation))
                    smtp.PickupDirectoryLocation = Server.MapPath(smtp.PickupDirectoryLocation);
                if (smtp.DeliveryMethod == SmtpDeliveryMethod.SpecifiedPickupDirectory)
                    System.IO.Directory.CreateDirectory(smtp.PickupDirectoryLocation);
                using (var m = new MailMessage())
                {
                    m.To.Add(kime);
                    m.Subject = konu;
                    m.Body = metin;
                    m.BodyEncoding = System.Text.Encoding.UTF8;
                    m.SubjectEncoding = System.Text.Encoding.UTF8;
                    smtp.Send(m);
                }
            }
        }

        public class SifirlamaSatir { public int SifirlamaID { get; set; } public int KullaniciID { get; set; } }

        private SifirlamaSatir GecerliSifirlama(string token)
        {
            if (string.IsNullOrEmpty(token) || token.Length > 100) return null;
            return db.Database.SqlQuery<SifirlamaSatir>(
                "SELECT SifirlamaID, KullaniciID FROM dbo.SifreSifirlama WHERE TokenHash = @t AND KullanildiMi = 0 AND SonGecerlilik > GETDATE()",
                new SqlParameter("@t", TokenUretici.Sha256(token))).FirstOrDefault();
        }

        // GET: Login/SifreYenile?token=...
        public ActionResult SifreYenile(string token)
        {
            if (GecerliSifirlama(token) == null)
            {
                ViewBag.Gecersiz = true;
                ViewBag.Hata = "Bağlantı geçersiz veya süresi dolmuş. Lütfen yeniden şifre sıfırlama isteyin.";
            }
            ViewBag.Token = token;
            return View();
        }

        // Sıfırlama bağlantısıyla yeni şifre belirlenir; bağlantı bir kez kullanılabilir.
        [HttpPost]
        public ActionResult SifreYenile(string token, string YeniSifre, string YeniSifreTekrar)
        {
            ViewBag.Token = token;
            var s = GecerliSifirlama(token);
            if (s == null)
            {
                ViewBag.Gecersiz = true;
                ViewBag.Hata = "Bağlantı geçersiz veya süresi dolmuş. Lütfen yeniden şifre sıfırlama isteyin.";
                return View();
            }
            var hata = SifreServisi.KuralHatasi(YeniSifre);
            if (hata == null && YeniSifre != YeniSifreTekrar) hata = "Yeni şifre ve tekrarı aynı olmalıdır.";
            if (hata != null) { ViewBag.Hata = hata; return View(); }

            try
            {
                var k = db.Kullanici.Find(s.KullaniciID);
                if (k == null || k.Sil == false) { ViewBag.Gecersiz = true; ViewBag.Hata = "Hesap bulunamadı."; return View(); }
                k.Sifre = SifreServisi.Hashle(YeniSifre);
                db.SaveChanges();
                db.Database.ExecuteSqlCommand("UPDATE dbo.SifreSifirlama SET KullanildiMi = 1 WHERE KullaniciID = @k", new SqlParameter("@k", k.KullaniciID));
                GirisKilidi.Temizle(GirisTuru, k.KullaniciAdi);
                // Bu tarayıcıda açık bir oturum varsa kapat (mesaj TempData'da kalsın diye oturum terk edilmez)
                Session.Remove("KullaniciID"); Session.Remove("Rol"); Session.Remove("FirmaID"); Session.Remove("PersonelID"); Session.Remove("YetkiTipi");
                TempData["Basarili"] = "Şifreniz güncellendi. Yeni şifrenizle giriş yapabilirsiniz.";
                return RedirectToAction("Index", "Login");
            }
            catch (Exception ex)
            {
                ViewBag.Hata = HataKaydi.Mesaj(ex);
                return View();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
