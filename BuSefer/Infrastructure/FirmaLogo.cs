using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Hosting;

namespace BuSefer.Infrastructure
{
    // Firma logoları ~/logo klasöründen dosya adına göre eşleştirilir (ör. "Kamil Koç" -> kamilkoc.png, "Varan Turizm" -> varan_logo.png).
    public static class FirmaLogo
    {
        private static Dictionary<string, string> _harita;
        private static DateTime _okunma;
        private static readonly string[] Dolgu = { "logo", "turizm", "seyahat", "otobus", "firmasi" };

        public static string Anahtar(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad)) return "";
            var s = ad.ToLower(new CultureInfo("tr-TR"))
                .Replace('ı', 'i').Replace('ğ', 'g').Replace('ü', 'u').Replace('ş', 's').Replace('ö', 'o').Replace('ç', 'c');
            var kelimeler = new string(s.Select(c => char.IsLetterOrDigit(c) ? c : ' ').ToArray())
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(k => !Dolgu.Contains(k));
            return string.Concat(kelimeler);
        }

        private static Dictionary<string, string> Harita()
        {
            if (_harita != null && (DateTime.Now - _okunma).TotalMinutes < 5) return _harita;
            var h = new Dictionary<string, string>();
            try
            {
                var klasor = HostingEnvironment.MapPath("~/logo");
                if (klasor != null && Directory.Exists(klasor))
                    foreach (var f in Directory.GetFiles(klasor))
                    {
                        var uzanti = Path.GetExtension(f).ToLowerInvariant();
                        if (uzanti != ".png" && uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".svg" && uzanti != ".webp") continue;
                        var k = Anahtar(Path.GetFileNameWithoutExtension(f));
                        if (k.Length > 0 && !h.ContainsKey(k)) h[k] = "/logo/" + Uri.EscapeDataString(Path.GetFileName(f));
                    }
            }
            catch (Exception) { }
            _harita = h; _okunma = DateTime.Now;
            return h;
        }

        // Logo yoksa null döner (görünümde otobüs ikonu gösterilir)
        public static string Url(string firmaAdi)
        {
            string u;
            return Harita().TryGetValue(Anahtar(firmaAdi), out u) ? u : null;
        }
    }
}
