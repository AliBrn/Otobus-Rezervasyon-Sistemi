using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace BuSefer.Infrastructure
{
    // Şifreler BCrypt ile saklanır. Eski düz metin şifreler ilk açılışta dönüştürülür (SifreDonusturucu).
    public static class SifreServisi
    {
        private const int Maliyet = 11;

        public static bool HashliMi(string kayitli)
        {
            return !string.IsNullOrEmpty(kayitli) && kayitli.StartsWith("$2") && kayitli.Length == 60;
        }

        public static string Hashle(string sifre)
        {
            return BCrypt.Net.BCrypt.HashPassword(sifre, Maliyet);
        }

        public static bool Dogrula(string girilen, string kayitli)
        {
            if (string.IsNullOrEmpty(girilen) || string.IsNullOrEmpty(kayitli)) return false;
            // Dışarıdan (SQL betiğiyle) düz metin eklenmiş eski kayıt: eşleşirse giriş sırasında hash'e çevrilir
            if (!HashliMi(kayitli)) return SabitZamanliEsit(girilen, kayitli);
            try { return BCrypt.Net.BCrypt.Verify(girilen, kayitli); }
            catch { return false; }
        }

        private static bool SabitZamanliEsit(string a, string b)
        {
            var x = Encoding.UTF8.GetBytes(a); var y = Encoding.UTF8.GetBytes(b);
            int fark = x.Length ^ y.Length;
            for (int i = 0; i < Math.Min(x.Length, y.Length); i++) fark |= x[i] ^ y[i];
            return fark == 0;
        }

        // Kurallar: 8-64 karakter, en az bir harf ve bir rakam. Hata yoksa null döner.
        public static string KuralHatasi(string sifre)
        {
            if (string.IsNullOrEmpty(sifre)) return "Şifre boş olamaz.";
            if (sifre.Length < 8) return "Şifre en az 8 karakter olmalıdır.";
            if (sifre.Length > 64) return "Şifre en fazla 64 karakter olabilir.";
            if (!sifre.Any(char.IsLetter) || !sifre.Any(char.IsDigit)) return "Şifre en az bir harf ve bir rakam içermelidir.";
            return null;
        }

        // Uygulama açılırken düz metin kalan şifreleri BCrypt'e çevirir (tek seferlik, tekrar çalışması zararsız)
        public static int DuzMetinleriDonustur()
        {
            int n = 0;
            using (var db = new BuSeferEntities())
            {
                // Sadece şifre sütunu güncellenir (diğer alanlardaki eski/eksik veriler dönüşümü engellemesin)
                var liste = db.Kullanici.AsNoTracking().Select(k => new { k.KullaniciID, k.Sifre }).ToList().Where(k => !HashliMi(k.Sifre)).ToList();
                foreach (var k in liste)
                {
                    db.Database.ExecuteSqlCommand("UPDATE dbo.Kullanici SET Sifre = @s WHERE KullaniciID = @id AND Sifre = @eski",
                        new System.Data.SqlClient.SqlParameter("@s", Hashle(string.IsNullOrEmpty(k.Sifre) ? Guid.NewGuid().ToString("N") : k.Sifre)),
                        new System.Data.SqlClient.SqlParameter("@id", k.KullaniciID),
                        new System.Data.SqlClient.SqlParameter("@eski", (object)k.Sifre ?? DBNull.Value));
                    n++;
                }
            }
            return n;
        }
    }

    // Kayıt / profil alanlarının sunucu tarafı kontrolü
    public static class GirdiDogrulama
    {
        private static readonly Regex EmailRx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", RegexOptions.Compiled);
        private static readonly Regex KullaniciAdiRx = new Regex(@"^[A-Za-z0-9._]{3,30}$", RegexOptions.Compiled);
        private static readonly Regex AdRx = new Regex(@"^[\p{L}][\p{L} '\-]{1,49}$", RegexOptions.Compiled);

        public static string TelefonNormal(string tel)
        {
            var d = new string((tel ?? "").Where(char.IsDigit).ToArray());
            if (d.StartsWith("90") && d.Length == 12) d = d.Substring(2);
            if (d.Length == 10 && d.StartsWith("5")) d = "0" + d;
            return d;
        }

        public static bool AdGecerli(string ad) { return AdRx.IsMatch((ad ?? "").Trim()); }

        // T.C. kimlik no: 11 haneli rakam yeterli (test için rastgele numara girilebilsin diye algoritma kontrolü yapılmaz)
        public static bool TcGecerli(string tc)
        {
            tc = (tc ?? "").Trim();
            return tc.Length == 11 && tc.All(char.IsDigit);
        }

        public static string KayitHatasi(string ad, string soyad, string telefon, string email, string kullaniciAdi)
        {
            if (!AdRx.IsMatch((ad ?? "").Trim())) return "Ad 2-50 karakter olmalı ve sadece harf içermelidir.";
            if (!AdRx.IsMatch((soyad ?? "").Trim())) return "Soyad 2-50 karakter olmalı ve sadece harf içermelidir.";
            var t = TelefonNormal(telefon);
            if (!(t.Length == 11 && t.StartsWith("05"))) return "Telefon numarası 05XX XXX XX XX biçiminde olmalıdır.";
            var e = (email ?? "").Trim();
            if (e.Length > 100 || !EmailRx.IsMatch(e)) return "Geçerli bir e-posta adresi girin.";
            if (!KullaniciAdiRx.IsMatch((kullaniciAdi ?? "").Trim())) return "Kullanıcı adı 3-30 karakter olmalı; harf, rakam, nokta ve alt çizgi içerebilir.";
            return null;
        }
    }

    // Kaba kuvvet koruması: aynı kullanıcı adı ya da aynı IP için 15 dakikada 5 hatalı denemede 15 dakika kilit
    public static class GirisKilidi
    {
        private class Kayit { public int Hata; public DateTime Ilk; public DateTime? KilitBitis; }
        private static readonly ConcurrentDictionary<string, Kayit> Kayitlar = new ConcurrentDictionary<string, Kayit>();
        public const int AzamiHata = 5;
        public static readonly TimeSpan Pencere = TimeSpan.FromMinutes(15);
        public static readonly TimeSpan KilitSuresi = TimeSpan.FromMinutes(15);

        private static string[] Anahtarlar(string tur, string kullaniciAdi, string ip)
        {
            return new[] { tur + "|u|" + (kullaniciAdi ?? "").Trim().ToLowerInvariant(), tur + "|ip|" + ip };
        }

        // Kilitliyse kalan süreyi (dakika) döner
        public static int? KalanDakika(string tur, string kullaniciAdi, string ip)
        {
            var simdi = DateTime.UtcNow;
            foreach (var a in Anahtarlar(tur, kullaniciAdi, ip))
            {
                Kayit k;
                if (Kayitlar.TryGetValue(a, out k) && k.KilitBitis.HasValue && k.KilitBitis > simdi)
                    return (int)Math.Ceiling((k.KilitBitis.Value - simdi).TotalMinutes);
            }
            return null;
        }

        public static void HataEkle(string tur, string kullaniciAdi, string ip, int azami = AzamiHata)
        {
            var simdi = DateTime.UtcNow;
            foreach (var a in Anahtarlar(tur, kullaniciAdi, ip))
            {
                var k = Kayitlar.GetOrAdd(a, _ => new Kayit { Ilk = simdi });
                lock (k)
                {
                    if (simdi - k.Ilk > Pencere || (k.KilitBitis.HasValue && k.KilitBitis <= simdi)) { k.Hata = 0; k.Ilk = simdi; k.KilitBitis = null; }
                    k.Hata++;
                    // IP için eşik biraz daha yüksek (aynı ağdaki farklı kullanıcılar)
                    var esik = a.Contains("|ip|") ? azami * 4 : azami;
                    if (k.Hata >= esik) k.KilitBitis = simdi.Add(KilitSuresi);
                }
            }
        }

        public static void Temizle(string tur, string kullaniciAdi)
        {
            Kayit k;
            Kayitlar.TryRemove(tur + "|u|" + (kullaniciAdi ?? "").Trim().ToLowerInvariant(), out k);
        }

        public static string IstemciIp(HttpRequestBase r)
        {
            return r.UserHostAddress ?? "?";
        }
    }

    // Oturumdaki rolü veritabanından belirler (girişte ve her dakika yeniden kontrol için)
    public class OturumRolu
    {
        public string Rol; public int? FirmaID; public int? PersonelID; public int? YetkiTipi;

        public static OturumRolu Belirle(BuSeferEntities db, int kullaniciId)
        {
            var k = db.Kullanici.Find(kullaniciId);
            if (k == null || k.Sil == false) return null;
            if (db.Admin.Any(a => a.KullaniciID == kullaniciId)) return new OturumRolu { Rol = "Admin" };
            var fp = db.FirmaPersonel.FirstOrDefault(f => f.KullaniciID == kullaniciId && f.AktifMi);
            if (fp != null)
            {
                var r = new OturumRolu { FirmaID = fp.FirmaID, PersonelID = fp.PersonelID, YetkiTipi = fp.YetkiTipi };
                r.Rol = fp.YetkiTipi == YetkiTipleri.Yonetici ? "FirmaYetkili" : fp.YetkiTipi == YetkiTipleri.Yazihane ? "Yazihane" : "Personel";
                return r;
            }
            return new OturumRolu { Rol = "Kullanici" };
        }

        public void Yaz(HttpSessionStateBase s)
        {
            s["Rol"] = Rol;
            if (FirmaID.HasValue) s["FirmaID"] = FirmaID.Value; else s.Remove("FirmaID");
            if (PersonelID.HasValue) s["PersonelID"] = PersonelID.Value; else s.Remove("PersonelID");
            if (YetkiTipi.HasValue) s["YetkiTipi"] = YetkiTipi.Value; else s.Remove("YetkiTipi");
            s["SonYetkiKontrol"] = DateTime.UtcNow;
        }

        public bool Ayni(System.Web.SessionState.HttpSessionState s)
        {
            return (s["Rol"] as string) == Rol
                && (s["FirmaID"] as int?) == FirmaID
                && (s["PersonelID"] as int?) == PersonelID;
        }

        public static string AnaSayfa(string rol)
        {
            switch (rol)
            {
                case "Admin": return "/Admin";
                case "FirmaYetkili": return "/FirmaYetkili";
                case "Yazihane": return "/Sefer";
                case "Personel": return "/PersonelPanel";
                case "Kullanici": return "/Anasayfa";
                default: return "/Login/Index";
            }
        }
    }

    // CSRF: her sayfada bir form anahtarı üretilir; tüm POST istekleri bu anahtarı taşımak zorunda
    public static class Csrf
    {
        public const string BaslikAdi = "RequestVerificationToken";
        public const string AlanAdi = "__RequestVerificationToken";

        public static string FormAnahtari(HttpContextBase ctx)
        {
            var mevcut = ctx.Items["__csrfForm"] as string;
            if (mevcut != null) return mevcut;
            var ad = AntiForgeryConfig.CookieName;
            var c = ctx.Request.Cookies[ad];
            string yeniCerez, form;
            AntiForgery.GetTokens(c != null ? c.Value : null, out yeniCerez, out form);
            if (yeniCerez != null)
            {
                var hc = new HttpCookie(ad, yeniCerez) { HttpOnly = true, Path = "/" };
                ctx.Response.Cookies.Set(hc);
                ctx.Items["__csrfCerez"] = yeniCerez;
            }
            ctx.Items["__csrfForm"] = form;
            return form;
        }

        public static bool Dogrula(HttpContextBase ctx)
        {
            try
            {
                var c = ctx.Request.Cookies[AntiForgeryConfig.CookieName];
                var form = ctx.Request.Headers[BaslikAdi];
                if (string.IsNullOrEmpty(form)) form = ctx.Request.Unvalidated.Form[AlanAdi];
                if (c == null || string.IsNullOrEmpty(c.Value) || string.IsNullOrEmpty(form)) return false;
                AntiForgery.Validate(c.Value, form);
                return true;
            }
            catch { return false; }
        }
    }

    public class CsrfFiltresi : FilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationContext fc)
        {
            var req = fc.HttpContext.Request;
            if (!string.Equals(req.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase)) return;
            if (Csrf.Dogrula(fc.HttpContext)) return;

            var ajax = req.IsAjaxRequest() || (req.AcceptTypes ?? new string[0]).Any(a => a.Contains("json"))
                       || !string.IsNullOrEmpty(req.Headers[Csrf.BaslikAdi]);
            var mesaj = "Güvenlik doğrulaması başarısız oldu. Sayfa süresi dolmuş olabilir; sayfayı yenileyip tekrar deneyin.";
            if (ajax)
            {
                fc.HttpContext.Response.TrySkipIisCustomErrors = true;
                fc.HttpContext.Response.StatusCode = 400;
                fc.Result = new JsonResult { Data = new { success = false, basarili = false, message = mesaj, mesaj }, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }
            else
            {
                fc.Controller.TempData["Uyari"] = mesaj;
                var geri = req.UrlReferrer;
                var hedef = (geri != null && geri.Host == req.Url.Host) ? geri.PathAndQuery : "/Login/Index";
                fc.Result = new RedirectResult(hedef);
            }
        }
    }

    // Hataları kullanıcıya göstermeden kaydeder; kullanıcıya kısa bir hata kodu verir
    public static class HataKaydi
    {
        private static readonly object Kilit = new object();

        public static string Kaydet(Exception ex, string baglam = null)
        {
            var kod = DateTime.Now.ToString("yyMMddHHmmss", CultureInfo.InvariantCulture) + "-" + new Random().Next(100, 999);
            try
            {
                var klasor = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Loglar");
                Directory.CreateDirectory(klasor);
                var dosya = Path.Combine(klasor, "hata-" + DateTime.Now.ToString("yyyy-MM-dd") + ".log");
                var url = "";
                try { if (HttpContext.Current != null) url = HttpContext.Current.Request.RawUrl; } catch { }
                lock (Kilit) File.AppendAllText(dosya, "[" + kod + "] " + DateTime.Now.ToString("s") + " " + url + " " + (baglam ?? "") + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine, Encoding.UTF8);
            }
            catch { }
            System.Diagnostics.Trace.TraceError("[" + kod + "] " + ex);
            return kod;
        }

        public static string Mesaj(Exception ex)
        {
            return "Beklenmeyen bir hata oluştu, lütfen tekrar deneyin. (Hata kodu: " + Kaydet(ex) + ")";
        }
    }

    // Müşterinin biletleri: bu hesapla satın alınanlar; sütun eklenmeden önceki eski biletlerde telefon eşleşmesi
    public static class BiletSahiplik
    {
        public static readonly TimeSpan IptalSiniri = TimeSpan.FromHours(24);

        public static System.Collections.Generic.List<int> KullanicininBiletleri(BuSeferEntities db, Kullanici k)
        {
            return db.Database.SqlQuery<int>(
                "SELECT b.BiletID FROM dbo.Bilet b JOIN dbo.Yolcu y ON y.YolcuID = b.YolcuID " +
                "WHERE b.AlanKullaniciID = @k OR (b.AlanKullaniciID IS NULL AND y.Telefon = @t)",
                new System.Data.SqlClient.SqlParameter("@k", k.KullaniciID),
                new System.Data.SqlClient.SqlParameter("@t", (object)k.Telefon ?? DBNull.Value)).ToList();
        }

        public static void SahibiYaz(BuSeferEntities db, int biletId, int kullaniciId)
        {
            db.Database.ExecuteSqlCommand("UPDATE dbo.Bilet SET AlanKullaniciID = @k, SatisKanali = N'Online' WHERE BiletID = @b",
                new System.Data.SqlClient.SqlParameter("@k", kullaniciId), new System.Data.SqlClient.SqlParameter("@b", biletId));
        }

        public static string IptalHatasi(DateTime kalkis)
        {
            if (kalkis - DateTime.Now < IptalSiniri)
                return "Kalkışa " + (int)IptalSiniri.TotalHours + " saatten az kaldığı için bilet çevrimiçi iptal edilemez. Lütfen firmanın yazıhanesine başvurun.";
            return null;
        }
    }

    public static class TokenUretici
    {
        public static string Yeni(int bayt = 32)
        {
            var b = new byte[bayt];
            using (var r = RandomNumberGenerator.Create()) r.GetBytes(b);
            return Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        public static string Sha256(string s)
        {
            using (var h = SHA256.Create())
                return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(s ?? ""))).Replace("-", "").ToLowerInvariant();
        }
    }
}
