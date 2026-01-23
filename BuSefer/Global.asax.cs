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

            // Login ile ilgili tüm endpoint'lere izin ver (Index, Login POST, KayitOl vs.)
            if (appRelativePath.StartsWith("~/Login", StringComparison.OrdinalIgnoreCase))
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
                ctx.Response.Redirect(loginUrl, endResponse: true);
            }

            // Otomatik otobüs durum güncelleme (throttle: 10 dk'da bir)
            // Bakımda olanlar asla değişmez.
            try
            {
                var nowUtc = DateTime.UtcNow;
                if (nowUtc - _lastBusRefreshUtc > TimeSpan.FromMinutes(10))
                {
                    lock (_busRefreshLock)
                    {
                        if (nowUtc - _lastBusRefreshUtc > TimeSpan.FromMinutes(10))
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
