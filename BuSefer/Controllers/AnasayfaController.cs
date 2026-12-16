using BuSefer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BuSefer.Infrastructure;

namespace BuSefer.Controllers
{
    /*
     * ANASAYFA CONTROLLER - Müşteri (Kullanici rolü) tarafı
     * - Tanıtım sayfaları: Index, Hizmetlerimiz, Kampanyalar, Hakkımızda, İletişim (+ IletisimGonder formu)
     * - BiletSorgula: PNR ile bilet sorgulama (giriş gerekmez)
     * - Satın alma akışı: Sefer/Arama -> OtobusSecme (koltuk) -> Odeme (POST) -> OdemeIslem -> OdemeTamamlandi
     *   Fiyat ve koltuk uygunluğu OdemeIslem'de sunucuda yeniden kontrol edilir (formdaki tutara güvenilmez).
     * - Profilim: bilgileri güncelleme, biletleri görme ve 24 saat kuralına uyan biletleri iptal etme
     * - Panel rolleri (Admin, firma, personel) bu sayfalara girerse kendi panellerine yönlendirilir.
     */
    
    public class AnasayfaController : Controller
    {
        // GET: Anasayfa - Ana sayfa görüntüleme işlemi
        public ActionResult Index()
        {
            var rol = Session["Rol"] as string;
            if (rol == "Admin")
                return RedirectToAction("Index", "Admin");
            if (rol == "FirmaYetkili")
                return RedirectToAction("Index", "FirmaPanel");

            return View();
        }

        // GET: Hizmetlerimiz - Hizmetler ve otobüs özellikleri sayfası
        public ActionResult Hizmetlerimiz()
        {
            var rol = Session["Rol"] as string;
            if (rol == "Admin")
                return RedirectToAction("Index", "Admin");
            if (rol == "FirmaYetkili")
                return RedirectToAction("Index", "FirmaPanel");

            return View();
        }

        // GET: Kampanyalar - İndirim ve fırsatlar sayfası
        public ActionResult Kampanyalar()
        {
            var rol = Session["Rol"] as string;
            if (rol == "Admin")
                return RedirectToAction("Index", "Admin");
            if (rol == "FirmaYetkili")
                return RedirectToAction("Index", "FirmaPanel");

            return View();
        }

        // GET: BiletSorgula - PNR ile bilet sorgulama
        public ActionResult BiletSorgula(string pnr)
        {
            var rol = Session["Rol"] as string;
            if (rol == "Admin")
                return RedirectToAction("Index", "Admin");
            if (rol == "FirmaYetkili")
                return RedirectToAction("Index", "FirmaPanel");

            ViewBag.ArananPNR = (pnr ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(pnr))
            {
                string temizPnr = pnr.Trim();
                using (var db = new BuSeferEntities())
                {
                    var bilet = (from b in db.Bilet
                                 join y in db.Yolcu on b.YolcuID equals y.YolcuID
                                 join s in db.Sefer on b.SeferID equals s.SeferID
                                 join o in db.Otobus on s.OtobusID equals o.OtobusID
                                 join f in db.Firma on o.FirmaID equals f.FirmaID
                                 join ks in db.Sehirler on b.BaslangicSehirID equals ks.SehirID
                                 join vs in db.Sehirler on b.VarisSehirID equals vs.SehirID
                                 where b.PNR == temizPnr
                                 select new SorguBilet
                                 {
                                     BiletID = b.BiletID,
                                     PNR = b.PNR,
                                     KoltukNo = b.KoltukNo,
                                     BiletFiyati = b.BiletFiyati,
                                     BiletDurumu = b.BiletDurumu,
                                     AlisTarihi = b.AlisTarihi,
                                     YolcuAd = y.Ad,
                                     YolcuSoyad = y.Soyad,
                                     FirmaAdi = f.FirmaAdi,
                                     Plaka = o.Plaka,
                                     KalkisSehir = ks.Sehir,
                                     VarisSehir = vs.Sehir,
                                     SeferTarihi = s.BaslangicTarihi,
                                     KalkisZamani = s.KalkisZamani
                                 }).FirstOrDefault();

                    if (bilet != null)
                    {
                        ViewBag.BulunanBilet = bilet;
                    }
                    else
                    {
                        ViewBag.SorguHata = "Bu PNR koduna ait bir bilet bulunamadı. Lütfen kodunuzu kontrol edin.";
                    }
                }
            }

            return View();
        }

        // Eski /Anasayfa/Services linkleri için yönlendirme
        public ActionResult Services()
        {
            return RedirectToAction("Hizmetlerimiz");
        }

        // GET: İletişim - İletişim sayfası görüntüleme
        public ActionResult İletisim()
        {
            var rol = Session["Rol"] as string;
            if (rol == "Admin")
                return RedirectToAction("Index", "Admin");
            if (rol == "FirmaYetkili")
                return RedirectToAction("Index", "FirmaPanel");

            return View();
        }

        // POST: İletişim formu (şikayet / öneri / destek).
        // Veritabanında mesaj tablosu olmadığı için mesajlar App_Data/Iletisim/ klasörüne günlük dosya olarak yazılır.
        [HttpPost]
        public JsonResult IletisimGonder(string name, string email, string phone, string subject, string message)
        {
            try
            {
                name = (name ?? "").Trim(); email = (email ?? "").Trim(); phone = (phone ?? "").Trim();
                subject = (subject ?? "").Trim(); message = (message ?? "").Trim();

                if (name.Length < 3 || name.Length > 100)
                    return Json(new { success = false, message = "Adınızı ve soyadınızı yazın." });
                if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || email.Length > 150)
                    return Json(new { success = false, message = "Geçerli bir e-posta adresi yazın." });
                if (phone.Length > 0 && !System.Text.RegularExpressions.Regex.IsMatch(GirdiDogrulama.TelefonNormal(phone), @"^05[0-9]{9}$"))
                    return Json(new { success = false, message = "Telefon numarası 05xx xxx xx xx biçiminde olmalı." });
                var konular = new Dictionary<string, string> { { "sikayet", "Şikayet" }, { "oneri", "Öneri" }, { "destek", "Destek" }, { "diger", "Diğer" } };
                if (!konular.ContainsKey(subject))
                    return Json(new { success = false, message = "Bir konu seçin." });
                if (message.Length < 10 || message.Length > 2000)
                    return Json(new { success = false, message = "Mesajınız 10 ile 2000 karakter arasında olmalı." });

                var klasor = Server.MapPath("~/App_Data/Iletisim");
                System.IO.Directory.CreateDirectory(klasor);
                var kayit = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + konular[subject]
                          + " | " + name + " | " + email + (phone.Length > 0 ? " | " + phone : "")
                          + (Session["KullaniciID"] != null ? " | KullaniciID=" + Session["KullaniciID"] : "")
                          + Environment.NewLine + message + Environment.NewLine + new string('-', 60) + Environment.NewLine;
                System.IO.File.AppendAllText(System.IO.Path.Combine(klasor, "iletisim-" + DateTime.Now.ToString("yyyy-MM") + ".txt"), kayit, System.Text.Encoding.UTF8);

                return Json(new { success = true, message = "Mesajınız alındı. En kısa sürede size dönüş yapacağız." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }

        // GET: Hakkımızda - Şirket hakkında bilgi sayfası
        public ActionResult Hakkımızda()
        {
            var rol = Session["Rol"] as string;
            if (rol == "Admin")
                return RedirectToAction("Index", "Admin");
            if (rol == "FirmaYetkili")
                return RedirectToAction("Index", "FirmaYetkili");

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
            // Kullanıcının biletleri: bu hesapla satın alınanlar (eski kayıtlarda telefon eşleşmesi)
            var benimBiletler = BiletSahiplik.KullanicininBiletleri(db, kullanici);
            var kullaniciBiletleri = (from b in db.Bilet
                                    join y in db.Yolcu on b.YolcuID equals y.YolcuID
                                    join s in db.Sefer on b.SeferID equals s.SeferID
                                    join o in db.Otobus on s.OtobusID equals o.OtobusID
                                    join f in db.Firma on o.FirmaID equals f.FirmaID
                                    where benimBiletler.Contains(b.BiletID)
                                    orderby b.AlisTarihi descending
                                    select new ProfilBilet                                // Tipli satır (ViewBag + dynamic için)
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
                                        BiletDurumu = b.BiletDurumu,   // Aktif/İptal durumu
                                        KalkisZamani = s.KalkisZamani,
                                        Guzergah = b.Sehirler.Sehir + " → " + b.Sehirler1.Sehir
                                    }).Take(20).ToList();
            foreach (var pb in kullaniciBiletleri)
                pb.IptalEdilebilir = pb.BiletDurumu && BiletSahiplik.IptalHatasi(pb.SeferTarihi.Date.Add(pb.KalkisZamani)) == null;

            // Bilet listesini ViewBag ile View'a gönder
            // Bu liste Profilim.cshtml'de "Biletlerim" bölümünde gösterilecek
            ViewBag.KullaniciBiletleri = kullaniciBiletleri;

            // Profil sayfasını tüm verilerle birlikte göster
            return View();
        }

        // POST: Profilim - Kullanıcı profil güncelleme işlemi (Form Submit)
        [HttpPost] // Bu attribute sadece POST isteklerini kabul eder (form gönderimi)
        public ActionResult Profilim(string Ad, string Soyad, string Telefon, string Email, string KullaniciAdi, string MevcutSifre, string Sifre, string SifreTekrar)
        {
            if (Session["KullaniciID"] == null) return RedirectToAction("Index", "Login");
            if ((Session["Rol"] as string) != "Kullanici") return RedirectToAction("Index", "Login");

            try
            {
                var db = new BuSeferEntities();
                int kullaniciID = (int)Session["KullaniciID"];
                var kullanici = db.Kullanici.Find(kullaniciID);
                if (kullanici == null) return RedirectToAction("Cikis", "Login");

                var hata = GirdiDogrulama.KayitHatasi(Ad, Soyad, Telefon, Email, KullaniciAdi);
                if (hata != null) { TempData["Hata"] = hata; return RedirectToAction("Profilim"); }

                KullaniciAdi = KullaniciAdi.Trim();
                var email = Email.Trim().ToLowerInvariant();
                if (db.Kullanici.Any(k => k.KullaniciAdi == KullaniciAdi && k.KullaniciID != kullaniciID))
                { TempData["Hata"] = "Bu kullanıcı adı zaten kullanılıyor."; return RedirectToAction("Profilim"); }
                if (db.Kullanici.Any(k => k.Email == email && k.KullaniciID != kullaniciID))
                { TempData["Hata"] = "Bu e-posta adresi başka bir hesapta kayıtlı."; return RedirectToAction("Profilim"); }

                // Şifre değişikliği isteğe bağlı; yapılacaksa mevcut şifre doğrulanır
                if (!string.IsNullOrEmpty(Sifre))
                {
                    var ip = GirisKilidi.IstemciIp(Request);
                    var kilit = GirisKilidi.KalanDakika("sifredegistir", kullanici.KullaniciAdi, ip);
                    if (kilit.HasValue) { TempData["Hata"] = "Çok sayıda hatalı deneme yapıldı. Lütfen " + kilit + " dakika sonra tekrar deneyin."; return RedirectToAction("Profilim"); }
                    if (!SifreServisi.Dogrula(MevcutSifre, kullanici.Sifre))
                    {
                        GirisKilidi.HataEkle("sifredegistir", kullanici.KullaniciAdi, ip);
                        TempData["Hata"] = "Şifrenizi değiştirmek için mevcut şifrenizi doğru girin.";
                        return RedirectToAction("Profilim");
                    }
                    var kural = SifreServisi.KuralHatasi(Sifre);
                    if (kural == null && SifreTekrar != null && Sifre != SifreTekrar) kural = "Yeni şifre ve tekrarı aynı olmalıdır.";
                    if (kural != null) { TempData["Hata"] = kural; return RedirectToAction("Profilim"); }
                    kullanici.Sifre = SifreServisi.Hashle(Sifre);
                }

                kullanici.Ad = Ad.Trim();
                kullanici.Soyad = Soyad.Trim();
                kullanici.Telefon = GirdiDogrulama.TelefonNormal(Telefon);
                kullanici.Email = email;
                kullanici.KullaniciAdi = KullaniciAdi;
                db.SaveChanges();

                TempData["Basarili"] = "Profil bilgileriniz güncellendi.";
                return RedirectToAction("Profilim");
            }
            catch (Exception ex)
            {
                TempData["Hata"] = HataKaydi.Mesaj(ex);
                return RedirectToAction("Profilim");
            }
        }
        // POST: Müşteri kendi biletini iptal eder (kalkışa 24 saatten fazla varsa)
        [HttpPost]
        public JsonResult BiletIptal(int biletId)
        {
            if (Session["KullaniciID"] == null || (Session["Rol"] as string) != "Kullanici")
                return Json(new { success = false, message = "Bu işlem için yetkiniz yok." });
            try
            {
                var db = new BuSeferEntities();
                var kullanici = db.Kullanici.Find((int)Session["KullaniciID"]);
                if (kullanici == null || !BiletSahiplik.KullanicininBiletleri(db, kullanici).Contains(biletId))
                    return Json(new { success = false, message = "Bilet bulunamadı." });

                var bilet = db.Bilet.Find(biletId);
                if (bilet == null) return Json(new { success = false, message = "Bilet bulunamadı." });
                if (!bilet.BiletDurumu) return Json(new { success = false, message = "Bu bilet zaten iptal edilmiş." });
                var sefer = db.Sefer.Find(bilet.SeferID);
                if (sefer == null || sefer.Durum != SeferDurumlari.Aktif)
                    return Json(new { success = false, message = "Bu sefer aktif olmadığı için bilet çevrimiçi iptal edilemez." });
                var hata = BiletSahiplik.IptalHatasi(sefer.BaslangicTarihi.Date.Add(sefer.KalkisZamani));
                if (hata != null) return Json(new { success = false, message = hata });

                bilet.BiletDurumu = false;
                bilet.IptalTarihi = DateTime.Now;
                bilet.IptalNedeni = "Yolcu tarafından çevrimiçi iptal";
                db.SaveChanges();
                return Json(new { success = true, message = "Biletiniz iptal edildi. Ücret iadesi ödeme yaptığınız karta yapılacaktır." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }


       
       
      
        // Ödeme sayfası (GET): doğrudan açılırsa sefer seçimine yönlendirir; asıl sayfa koltuk seçiminden gelen POST ile açılır.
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
            
           

            // Fiyat ve koltuklar sunucuda yeniden hesaplanır/kontrol edilir (formdaki tutara güvenilmez)
            using (var kdb = new BuSeferEntities())
            {
                var s = kdb.Sefer.Find(SeferId);
                if (s == null || s.Durum != 1)
                {
                    TempData["Mesaj"] = "Seçtiğiniz sefer artık satışta değil. Lütfen yeniden arama yapın.";
                    return RedirectToAction("Index", "Anasayfa");
                }
                if (BaslangicSehirID <= 0 || VarisSehirID <= 0) { BaslangicSehirID = s.KalkisYeriID; VarisSehirID = s.VarisYeriID; }
                List<int> secilen;
                var hata = BuSefer.Infrastructure.KoltukServisi.Dogrula(kdb, s, Koltuklar, BaslangicSehirID, VarisSehirID, null, out secilen);
                if (hata != null)
                {
                    TempData["Mesaj"] = "Koltuk seçimi geçersiz: " + hata;
                    return RedirectToAction("Index", "Anasayfa");
                }
                decimal kb; string fh;
                var durakListesi = BuSefer.Infrastructure.FiyatServisi.Duraklar(kdb, s.GuzergahID);
                if (BuSefer.Infrastructure.FiyatServisi.YolculukFiyati(kdb, durakListesi,
                        BaslangicSehirID, VarisSehirID, s.Otobus.FirmaID, DateTime.Now, out kb, out fh))
                {
                    Fiyat = kb * secilen.Count;
                    ViewBag.BirimFiyat = kb;
                }
                Koltuklar = string.Join(",", secilen);

                // Ödeme sayfasındaki özet kartı için
                var saatler = BuSefer.Infrastructure.DurakSaatleri.Hesapla(durakListesi,
                    BuSefer.Infrastructure.SeferPlanlayici.KalkisZamani(s),
                    BuSefer.Infrastructure.SeferPlanlayici.VarisZamani(s, s.Guzergah != null ? s.Guzergah.SureSaat : 0));
                int bi = durakListesi.IndexOf(BaslangicSehirID), vi = durakListesi.IndexOf(VarisSehirID);
                if (bi >= 0 && vi > bi)
                {
                    ViewBag.BinisZamani = saatler[bi];
                    ViewBag.InisZamani = saatler[vi];
                    ViewBag.Sure = BuSefer.Infrastructure.DurakSaatleri.SureYaz(saatler[vi] - saatler[bi]);
                    KalkisSaati = saatler[bi].ToString("HH:mm");
                    Tarih = saatler[bi].ToString("dd.MM.yyyy");
                }
                ViewBag.Plaka = s.Otobus.Plaka;
                ViewBag.FirmaLogo = BuSefer.Infrastructure.FirmaLogo.Url(s.Otobus.Firma.FirmaAdi);
                ViewBag.KoltukAdedi = secilen.Count;
                FirmaAdi = s.Otobus.Firma.FirmaAdi;
            }
            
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
            string KartNumara, string KartSonKullanma, string KartCVV, string KuponKodu = null)
        {
            
            try
            {
                // DEBUG LOGGİNG: Hangi parametrelerin geldiğini kontrol et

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

                // ADIM 0: SUNUCU TARAFI DOĞRULAMA (tarayıcıdan gelen fiyat/koltuk bilgisine güvenilmez)
                var sefer = db.Sefer.Find(SeferId);
                if (sefer == null || sefer.Durum != 1)
                {
                    TempData["Mesaj"] = "Seçtiğiniz sefer artık satışta değil (iptal edilmiş olabilir). Lütfen yeniden arama yapın.";
                    return RedirectToAction("Index", "Anasayfa");
                }
                if (BuSefer.Infrastructure.SeferPlanlayici.KalkisZamani(sefer) <= DateTime.Now)
                {
                    TempData["Mesaj"] = "Bu sefer kalktı; bilet satışı kapandı.";
                    return RedirectToAction("Index", "Anasayfa");
                }
                if (BaslangicSehirID <= 0 || VarisSehirID <= 0) { BaslangicSehirID = sefer.KalkisYeriID; VarisSehirID = sefer.VarisYeriID; }
                List<int> secilenKoltuklar;
                var koltukHata = BuSefer.Infrastructure.KoltukServisi.Dogrula(db, sefer, Koltuklar, BaslangicSehirID, VarisSehirID, null, out secilenKoltuklar);
                if (koltukHata != null)
                {
                    TempData["Mesaj"] = "Bilet alınamadı: " + koltukHata + " Lütfen başka koltuk seçin.";
                    return RedirectToAction("Index", "Anasayfa");
                }
                decimal koltukBasiFiyat; string fiyatHata;
                if (!BuSefer.Infrastructure.FiyatServisi.YolculukFiyati(db, BuSefer.Infrastructure.FiyatServisi.Duraklar(db, sefer.GuzergahID),
                        BaslangicSehirID, VarisSehirID, sefer.Otobus.FirmaID, DateTime.Now, out koltukBasiFiyat, out fiyatHata))
                {
                    TempData["Mesaj"] = "Bilet fiyatı hesaplanamadı: " + fiyatHata;
                    return RedirectToAction("Index", "Anasayfa");
                }
                Fiyat = koltukBasiFiyat * secilenKoltuklar.Count;   // formdan gelen tutar yok sayılır
                Koltuklar = string.Join(",", secilenKoltuklar);

                // ADIM 1: YOLCU OLUŞTUR VE VERİTABANINA KAYDET
                // Her bilet alımında yeni bir Yolcu kaydı oluşturulur
                var yeniYolcu = new Yolcu
                {
                    Ad = YolcuAd,                    // Form'dan gelen yolcu adı
                    Soyad = YolcuSoyad,              // Form'dan gelen yolcu soyadı
                    TCNo = YolcuTC,                  // Form'dan gelen TC kimlik no
                    Telefon = YolcuTelefon,          // Form'dan gelen telefon (ÖNEMLİ: Profil eşleştirmesi için)
                    // 1=Erkek, 0=Kadın: koltuk seçiminde ilk koltuk için seçilen cinsiyet
                    Cinsiyet = (KoltukDetaylari ?? "").Split(',').FirstOrDefault()?.ToLower(new System.Globalization.CultureInfo("tr-TR")).Contains("kad") == true ? "0" : "1"
                };

                // Yolcu tablosuna INSERT işlemi
                db.Yolcu.Add(yeniYolcu);           // Entity'yi context'e ekle
                db.SaveChanges();                  // SQL INSERT komutunu çalıştır

                // ADIM 2: PNR (Passenger Name Record) OLUŞTUR
                // PNR: Bilet takip numarası, 9 haneli rastgele sayı
                string pnr = BuSefer.Infrastructure.PnrUretici.Uret(db);       // Private metod ile PNR oluştur

                // ADIM 3: SEFER BİLGİLERİNİ DOĞRULA VE AL
                
                // Sefer ADIM 0'da doğrulandı (bulunamazsa başka sefere bilet kesilmez)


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
                    
                }

                // İNDİRİM: sadık yolcu (TC'ye göre) veya kupon; büyük olan uygulanır. Geçersiz kupon indirimsiz devam eder.
                var indirim = BuSefer.Infrastructure.IndirimServisi.Uygula(db, db.Otobus.Find(sefer.OtobusID).FirmaID, Fiyat, KuponKodu, YolcuTC, null);
                Fiyat = indirim.Odenecek;

                // ADIM 5: BİLET OLUŞTUR VE VERİTABANINA KAYDET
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

                // Bilet tablosuna INSERT işlemi
                db.Bilet.Add(yeniBilet);           // Entity'yi context'e ekle
                db.SaveChanges();                  // SQL INSERT komutunu çalıştır
                BiletSahiplik.SahibiYaz(db, yeniBilet.BiletID, (int)Session["KullaniciID"]);
                BuSefer.Infrastructure.IndirimServisi.BileteIsle(db, yeniBilet.BiletID, indirim);

                // ADIM 6: BAŞARI MESAJLARI VE YÖNLENDİRME
                // TempData ile başarı bilgilerini success sayfasına aktar
                TempData["Basarili"] = $"Biletiniz başarıyla oluşturuldu! PNR Kodunuz: {pnr}"
                    + (indirim.Indirim > 0 ? $" İndirim uygulandı: {indirim.Aciklama}, -{indirim.Indirim:N2} ₺." : "")
                    + (!string.IsNullOrWhiteSpace(KuponKodu) && indirim.KuponHatasi != null ? $" Kupon uygulanamadı: {indirim.KuponHatasi}" : "");
                TempData["PNR"] = pnr;                      // PNR'yi success sayfasında göstermek için
                TempData["BiletID"] = yeniBilet.BiletID;    // Bilet ID'sini success sayfasında göstermek için

                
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
                
                TempData["Mesaj"] = "Bilet kaydedilemedi: " + HataKaydi.Mesaj(dbEx);
                return RedirectToAction("Index", "Anasayfa");
            }
            // HATA YÖNETİMİ 2: Genel Sistem Hataları
            catch (Exception ex)
            {
                // Her türlü beklenmeyen hata (bağlantı kopması, timeout, vs.)
                
                TempData["Mesaj"] = "Ödeme tamamlanamadı. " + HataKaydi.Mesaj(ex);
                return RedirectToAction("Index", "Anasayfa");
            }
        } // OdemeIslem metodu burada bitiyor

        // Ödeme sayfasında kupon / sadık yolcu indirimi önizlemesi
        [HttpGet]
        public JsonResult IndirimKontrol(int SeferId, string Tutar, string KuponKodu, string TC)
        {
            if (Session["KullaniciID"] == null) return Json(new { success = false, message = "Oturum süresi doldu." }, JsonRequestBehavior.AllowGet);
            using (var db = new BuSeferEntities())
            {
                var sefer = db.Sefer.Find(SeferId);
                decimal tutar;
                if (sefer == null || !decimal.TryParse((Tutar ?? "").Replace(',', '.'), System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out tutar))
                    return Json(new { success = false, message = "Sefer bilgisi bulunamadı." }, JsonRequestBehavior.AllowGet);
                var s = BuSefer.Infrastructure.IndirimServisi.Uygula(db, sefer.Otobus.FirmaID, tutar, KuponKodu, TC, null);
                return Json(new { success = true, data = new { s.Tutar, s.Indirim, s.Odenecek, s.Aciklama, s.KuponHatasi } }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: OdemeTamamlandi - Ödeme başarı sayfası
        public ActionResult OdemeTamamlandi()
        {
            
            // Güvenlik kontrolü: Bu sayfa da sadece giriş yapmış kullanıcılar için
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // TempData VERİLERİNİ KONTROL ET
            // OdemeIslem'den gelen başarı/hata mesajlarını logla

            // Bilet özetini yükle (başarılı ödemede BiletID gelir)
            var biletId = TempData["BiletID"] as int?;
            if (biletId.HasValue)
            {
                using (var bdb = new BuSeferEntities())
                {
                    var b = bdb.Bilet.Find(biletId.Value);
                    if (b != null)
                    {
                        var s = b.Sefer;
                        var duraklar = BuSefer.Infrastructure.FiyatServisi.Duraklar(bdb, s.GuzergahID);
                        var saatler = BuSefer.Infrastructure.DurakSaatleri.Hesapla(duraklar,
                            BuSefer.Infrastructure.SeferPlanlayici.KalkisZamani(s),
                            BuSefer.Infrastructure.SeferPlanlayici.VarisZamani(s, s.Guzergah != null ? s.Guzergah.SureSaat : 0));
                        int bi = duraklar.IndexOf(b.BaslangicSehirID), vi = duraklar.IndexOf(b.VarisSehirID);
                        var bas = bdb.Sehirler.Find(b.BaslangicSehirID); var son = bdb.Sehirler.Find(b.VarisSehirID);
                        ViewBag.Bilet = new Models.BiletOzet
                        {
                            PNR = b.PNR,
                            Firma = s.Otobus.Firma.FirmaAdi,
                            Logo = BuSefer.Infrastructure.FirmaLogo.Url(s.Otobus.Firma.FirmaAdi),
                            Plaka = s.Otobus.Plaka,
                            Nereden = bas != null ? bas.Sehir : "",
                            Nereye = son != null ? son.Sehir : "",
                            Binis = bi >= 0 ? saatler[bi] : BuSefer.Infrastructure.SeferPlanlayici.KalkisZamani(s),
                            Inis = vi >= 0 ? saatler[vi] : (DateTime?)null,
                            Koltuklar = b.KoltukNo,
                            Yolcu = b.Yolcu != null ? b.Yolcu.Ad + " " + b.Yolcu.Soyad : "",
                            Tutar = b.BiletFiyati,
                            Indirim = IndirimTutari(bdb, b.BiletID)
                        };
                    }
                }
            }
            return View();
        }



        private static decimal IndirimTutari(BuSeferEntities db, int biletId)
        {
            var v = db.Database.SqlQuery<decimal?>("SELECT IndirimTutari FROM dbo.Bilet WHERE BiletID = @p0", biletId).FirstOrDefault();
            return v ?? 0m;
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

        // GET: SegmentBilgi - Yolcu biniş/iniş ilini değiştirince fiyat, dolu koltuklar ve tahmini saatler
        [HttpGet]
        public JsonResult SegmentBilgi(int seferId, int bas, int son)
        {
            if (Session["KullaniciID"] == null)
                return Json(new { basarili = false, mesaj = "Oturum süresi doldu, lütfen tekrar giriş yapın." }, JsonRequestBehavior.AllowGet);
            using (var db = new BuSeferEntities())
            {
                var s = db.Sefer.Find(seferId);
                if (s == null || s.Durum != 1 || BuSefer.Infrastructure.SeferPlanlayici.KalkisZamani(s) < DateTime.Now)
                    return Json(new { basarili = false, mesaj = "Bu sefer artık satışta değil." }, JsonRequestBehavior.AllowGet);
                var duraklar = BuSefer.Infrastructure.FiyatServisi.Duraklar(db, s.GuzergahID);
                int i = duraklar.IndexOf(bas), j = duraklar.IndexOf(son);
                if (i < 0 || j < 0 || i >= j)
                    return Json(new { basarili = false, mesaj = "İniş ili, biniş ilinden sonra gelmeli." }, JsonRequestBehavior.AllowGet);
                decimal fiyat; string hata;
                if (!BuSefer.Infrastructure.FiyatServisi.YolculukFiyati(db, duraklar, bas, son, s.Otobus.FirmaID, DateTime.Now, out fiyat, out hata))
                    return Json(new { basarili = false, mesaj = hata }, JsonRequestBehavior.AllowGet);
                var saatler = BuSefer.Infrastructure.DurakSaatleri.Hesapla(duraklar,
                    BuSefer.Infrastructure.SeferPlanlayici.KalkisZamani(s),
                    BuSefer.Infrastructure.SeferPlanlayici.VarisZamani(s, s.Guzergah != null ? s.Guzergah.SureSaat : 0));
                var kapasite = s.Otobus.OtobusModel != null ? s.Otobus.OtobusModel.KoltukSayisi : 0;
                var dolu = GetDoluKoltuklar(s.SeferID, s.GuzergahID, bas, son);
                var binisAd = db.Sehirler.Find(bas); var inisAd = db.Sehirler.Find(son);
                return Json(new
                {
                    basarili = true,
                    fiyat = fiyat,
                    fiyatMetin = fiyat.ToString("N2"),
                    dolu = dolu,
                    bos = Math.Max(0, kapasite - dolu.Count(k => k >= 1 && k <= kapasite)),
                    binis = binisAd != null ? binisAd.Sehir : bas.ToString(),
                    inis = inisAd != null ? inisAd.Sehir : son.ToString(),
                    binisSaat = saatler[i].ToString("HH:mm"),
                    binisTarih = saatler[i].ToString("dd.MM.yyyy"),
                    inisSaat = saatler[j].ToString("HH:mm"),
                    sure = BuSefer.Infrastructure.DurakSaatleri.SureYaz(saatler[j] - saatler[i])
                }, JsonRequestBehavior.AllowGet);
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
            ViewBag.AramaTarihi = TempData["AramaTarihi"] as DateTime?;

            // KRITIK: GERÇEK SEFER VERİSİ VARSA DOLU KOLTUKLARI GÜNCELLE
            if (seferler != null && seferler.Any())
            {
                foreach (var sefer in seferler)
                {
                    // Her sefer için o seferin dolu koltuk listesini al
                    sefer.DoluKoltuklar = GetDoluKoltuklar(sefer.SeferID, sefer.GuzergahID, sefer.BaslangicSehirID, sefer.VarisSehirID);
                    sefer.BosKoltuk = Math.Max(0, sefer.KoltukSayisi - sefer.DoluKoltuklar.Count(k => k >= 1 && k <= sefer.KoltukSayisi));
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