using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.IO;
using BuSefer.Infrastructure;

namespace BuSefer
{
    public class MvcApplication : System.Web.HttpApplication
    {
        private static readonly object _busRefreshLock = new object();
        private static DateTime _lastBusRefreshUtc = DateTime.MinValue;

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Tüm POST isteklerinde CSRF anahtarı zorunlu; yakalanmayan hatalar Views/Shared/Error.cshtml ile gösterilir
            GlobalFilters.Filters.Add(new CsrfFiltresi());
            GlobalFilters.Filters.Add(new HandleErrorAttribute());
            MvcHandler.DisableMvcResponseHeader = true;
            System.Web.Helpers.AntiForgeryConfig.SuppressIdentityHeuristicChecks = true;

            // Düz metin kalmış şifreleri BCrypt'e çevir (zaten hash'liyse bir şey yapmaz)
            try { SifreServisi.DuzMetinleriDonustur(); }
            catch (Exception ex) { HataKaydi.Kaydet(ex, "Şifre dönüştürme"); }
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            var ctx = HttpContext.Current;
            // Canlı ortamda HTTPS zorunlu (yerel geliştirmede http serbest)
            if (!ctx.Request.IsSecureConnection && !ctx.Request.IsLocal)
            {
                var https = "https://" + ctx.Request.Url.Host + ctx.Request.RawUrl;
                ctx.Response.RedirectPermanent(https, true);
            }
        }

        protected void Application_PreSendRequestHeaders(object sender, EventArgs e)
        {
            var ctx = HttpContext.Current;
            if (ctx == null) return;
            var h = ctx.Response.Headers;
            try
            {
                h.Remove("Server");
                h.Remove("X-AspNet-Version");
                h.Remove("X-AspNetMvc-Version");
                h.Remove("X-Powered-By");
                h["X-Frame-Options"] = "SAMEORIGIN";
                h["X-Content-Type-Options"] = "nosniff";
                h["Referrer-Policy"] = "strict-origin-when-cross-origin";
                h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
                if (ctx.Request.IsSecureConnection)
                {
                    h["Strict-Transport-Security"] = "max-age=31536000";
                    foreach (string ad in ctx.Response.Cookies.AllKeys)
                        ctx.Response.Cookies[ad].Secure = true;
                }
            }
            catch { }
        }

        // UYGULAMA İLK AÇILIŞ / DEBUG BAŞLANGIÇ GARANTİSİ:
        // Login yapılmadan (Session["KullaniciID"] yokken) Login dışındaki hiçbir sayfaya izin verme.
        // Not: Login sonrası akışlara dokunmuyoruz; session set edildikten sonra bu blok devre dışı kalır.
        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            var ctx = HttpContext.Current;
            if (ctx == null) return;

            // MVC'de request path'i en güvenli şekilde app-relative olarak yakalayalım: "~/Controller/Action"
            var appRelativePath = (ctx.Request?.AppRelativeCurrentExecutionFilePath ?? "~/") + (ctx.Request?.PathInfo ?? "");

            // Sayfalar tarayıcıda önbelleğe alınmasın: çıkıştan sonra "geri" ile eski hesabın sayfası,
            // hesap değiştirince de önceki kullanıcının ekranı görünmesin (statik dosyalar hariç)
            if (string.IsNullOrEmpty(Path.GetExtension(ctx.Request?.Path ?? "")))
            {
                ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                ctx.Response.Cache.SetNoStore();
                ctx.Response.Cache.SetExpires(DateTime.UtcNow.AddYears(-1));
                ctx.Response.Cache.AppendCacheExtension("must-revalidate");
            }

            // Login ile ilgili tüm endpoint'lere izin ver (Index, Login POST, KayitOl vs.)
            if (appRelativePath.StartsWith("~/Login", StringComparison.OrdinalIgnoreCase) || appRelativePath == "~/")
                return;

            // Statik içeriklere izin ver (login sayfasının css/js/image ihtiyacı var)
            if (appRelativePath.StartsWith("~/Content", StringComparison.OrdinalIgnoreCase) ||
                appRelativePath.StartsWith("~/util", StringComparison.OrdinalIgnoreCase) ||
                appRelativePath.StartsWith("~/Scripts", StringComparison.OrdinalIgnoreCase) ||
                appRelativePath.StartsWith("~/bundles", StringComparison.OrdinalIgnoreCase) ||
                appRelativePath.StartsWith("~/fonts", StringComparison.OrdinalIgnoreCase) ||
                appRelativePath.StartsWith("~/images", StringComparison.OrdinalIgnoreCase))
                return;

            var ext = Path.GetExtension(appRelativePath);
            if (!string.IsNullOrWhiteSpace(ext))
            {
                // Dosya uzantılı istekler genellikle statiktir; bunları bloke etmiyoruz.
                // (Örn: .css, .js, .png, .jpg, .woff2, .ico, .map vs.)
                return;
            }

            // Login yapılmadıysa her zaman Login/Index'e yönlendir.
            // Not: Bazı durumlarda Session henüz oluşmamış olabilir; yine de MVC sayfalarını Login'e zorlarız.
            if (ctx.Session == null || ctx.Session["KullaniciID"] == null)
            {
                var loginUrl = VirtualPathUtility.ToAbsolute("~/Login/Index");
                if (ctx.Request.HttpMethod == "POST" || string.Equals(ctx.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
                {
                    // AJAX isteğine giriş sayfasının HTML'i yerine anlaşılır bir JSON cevabı
                    ctx.Response.StatusCode = 401;
                    ctx.Response.TrySkipIisCustomErrors = true;
                    ctx.Response.ContentType = "application/json; charset=utf-8";
                    ctx.Response.Write("{\"success\":false,\"basarili\":false,\"message\":\"Oturum süreniz doldu. Lütfen tekrar giriş yapın.\",\"mesaj\":\"Oturum süreniz doldu. Lütfen tekrar giriş yapın.\"}");
                    ctx.ApplicationInstance.CompleteRequest();
                    return;
                }
                // Daha önce oturum açılmış bir tarayıcıysa "oturum süreniz doldu" uyarısı gösterilir
                var oncekiOturum = ctx.Request.Cookies["bsg"] != null;
                if (oncekiOturum) ctx.Response.Cookies.Add(new HttpCookie("bsg", "") { Expires = DateTime.Now.AddDays(-1), HttpOnly = true, Path = "/" });
                ctx.Response.Redirect(loginUrl + (oncekiOturum ? "?durum=zaman" : ""), endResponse: true);
            }

            // Hesap silindiyse veya rolü/firması değiştiyse oturumu kapat (dakikada bir veritabanından kontrol)
            try
            {
                var son = ctx.Session["SonYetkiKontrol"] as DateTime?;
                if (!son.HasValue || DateTime.UtcNow - son.Value > TimeSpan.FromSeconds(60))
                {
                    using (var db = new BuSeferEntities())
                    {
                        var guncel = OturumRolu.Belirle(db, (int)ctx.Session["KullaniciID"]);
                        if (guncel == null || !guncel.Ayni(ctx.Session))
                        {
                            ctx.Session.Clear();
                            ctx.Session.Abandon();
                            ctx.Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", "") { Expires = DateTime.Now.AddDays(-1), HttpOnly = true, Path = "/" });
                            ctx.Response.Redirect(VirtualPathUtility.ToAbsolute("~/Login/Index") + "?durum=yetki", endResponse: true);
                            return;
                        }
                        ctx.Session["SonYetkiKontrol"] = DateTime.UtcNow;
                    }
                }
            }
            catch (System.Threading.ThreadAbortException) { throw; }
            catch (Exception ex) { HataKaydi.Kaydet(ex, "Yetki kontrolü"); }

            // Otomatik otobüs durum güncelleme (throttle: 10 dk'da bir)
            // Bakımda olanlar asla değişmez.
            try
            {
                var nowUtc = DateTime.UtcNow;
                if (nowUtc - _lastBusRefreshUtc > TimeSpan.FromMinutes(2))
                {
                    lock (_busRefreshLock)
                    {
                        if (nowUtc - _lastBusRefreshUtc > TimeSpan.FromMinutes(2))
                        {
                            using (var db = new BuSeferEntities())
                            {
                                OtobusStatusService.RefreshUpcomingStatuses(db);
                            }
                            _lastBusRefreshUtc = nowUtc;
                        }
                    }
                }
            }
            catch
            {
                // Otomatik güncelleme hata verirse request'i düşürmesin
            }
        }
    }
}
