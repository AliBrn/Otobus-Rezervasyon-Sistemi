using System;
using System.Collections.Generic;
using System.Linq;

namespace BuSefer.Infrastructure
{
    // Yolcu aramasında ara durakların tahmini saatleri: sefer süresi duraklar arası kuş uçuşu mesafeye göre bölünür.
    public static class DurakSaatleri
    {
        private static double Mesafe(int a, int b)
        {
            double[] p, q;
            if (!SehirKonum.Konum.TryGetValue(a, out p) || !SehirKonum.Konum.TryGetValue(b, out q)) return 1;
            var r = Math.PI / 180;
            var dLat = (q[0] - p[0]) * r; var dLng = (q[1] - p[1]) * r;
            var h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) + Math.Cos(p[0] * r) * Math.Cos(q[0] * r) * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            return Math.Max(1, 6371 * 2 * Math.Atan2(Math.Sqrt(h), Math.Sqrt(1 - h)));
        }

        // duraklar: güzergah sırasıyla SehirID listesi. Dönen liste: her durak için tahmini zaman.
        public static List<DateTime> Hesapla(List<int> duraklar, DateTime kalkis, DateTime varis)
        {
            var sonuc = new List<DateTime>();
            if (duraklar == null || duraklar.Count == 0) return sonuc;
            if (varis <= kalkis) varis = kalkis.AddHours(1);
            var parca = new List<double>();
            for (int i = 1; i < duraklar.Count; i++) parca.Add(Mesafe(duraklar[i - 1], duraklar[i]));
            var toplam = parca.Sum();
            var sure = (varis - kalkis).TotalMinutes;
            double gecen = 0;
            sonuc.Add(kalkis);
            for (int i = 0; i < parca.Count; i++)
            {
                gecen += parca[i];
                // dakikaya yuvarla, 5 dk adım
                var dk = Math.Round(sure * gecen / toplam / 5) * 5;
                sonuc.Add(i == parca.Count - 1 ? varis : kalkis.AddMinutes(dk));
            }
            return sonuc;
        }

        public static string SureYaz(TimeSpan t)
        {
            var dk = (int)Math.Round(t.TotalMinutes);
            if (dk < 60) return dk + " dk";
            return (dk / 60) + " sa" + (dk % 60 > 0 ? " " + (dk % 60) + " dk" : "");
        }
    }
}
