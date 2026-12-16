using System;
using System.Collections.Generic;
using System.Linq;

namespace BuSefer.Infrastructure
{
    // Bilet satışı / düzenlemesi / aktif etme öncesi koltuk kontrolü.
    // Koltuk numarası otobüsün kapasitesinde olmalı ve aynı koltuk, yolculuk aralığı çakışan aktif başka bir bilette olmamalı.
    public static class KoltukServisi
    {
        public static List<int> Ayristir(string koltukNo)
        {
            bool g;
            return Ayristir(koltukNo, out g);
        }

        public static List<int> Ayristir(string koltukNo, out bool gecersiz)
        {
            gecersiz = false;
            var liste = new List<int>();
            foreach (var p in (koltukNo ?? "").Split(new[] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int n;
                if (int.TryParse(p.Trim(), out n)) liste.Add(n); else gecersiz = true;
            }
            return liste;
        }

        // Hata metni döner; sorun yoksa null. koltuklar: geçerli numaralar (sıralı, tekrarsız)
        public static string Dogrula(BuSeferEntities db, Sefer sefer, string koltukNo, int basId, int varId, int? haricBiletId, out List<int> koltuklar)
        {
            koltuklar = new List<int>();
            if (sefer == null) return "Sefer bulunamadı.";

            bool gecersiz;
            var liste = Ayristir(koltukNo, out gecersiz);
            if (gecersiz || liste.Count == 0) return "Koltuk numarası sayı olmalı (ör. 12).";
            if (liste.Count != liste.Distinct().Count()) return "Aynı koltuk birden fazla kez seçilmiş.";

            var kapasite = sefer.Otobus?.OtobusModel?.KoltukSayisi ?? 0;
            var disarida = liste.Where(k => k < 1 || (kapasite > 0 && k > kapasite)).ToList();
            if (disarida.Any()) return "Bu otobüste " + kapasite + " koltuk var; " + string.Join(", ", disarida) + " numaralı koltuk yok.";

            var sira = db.GuzergahSehirleri.Where(g => g.GuzergahID == sefer.GuzergahID)
                .Select(g => new { g.SehirID, g.SiraNo }).ToList()
                .GroupBy(x => x.SehirID).ToDictionary(x => x.Key, x => x.Min(y => y.SiraNo));
            int a, b;
            if (!sira.TryGetValue(basId, out a) || !sira.TryGetValue(varId, out b)) return "Seçilen şehirler bu seferin güzergahında yok.";
            if (a >= b) return "Biniş şehri, iniş şehrinden önce gelmeli.";

            var digerleri = db.Bilet.Where(x => x.SeferID == sefer.SeferID && x.BiletDurumu && (!haricBiletId.HasValue || x.BiletID != haricBiletId.Value))
                .Select(x => new { x.KoltukNo, x.BaslangicSehirID, x.VarisSehirID }).ToList();
            var dolu = new HashSet<int>();
            foreach (var x in digerleri)
            {
                int xa, xb;
                // Güzergah dışı eski kayıtlar tüm yolculuk boyunca dolu sayılır
                if (!sira.TryGetValue(x.BaslangicSehirID, out xa) || !sira.TryGetValue(x.VarisSehirID, out xb)) { xa = int.MinValue; xb = int.MaxValue; }
                if (xa > xb) { var t = xa; xa = xb; xb = t; }
                if (Math.Max(a, xa) >= Math.Min(b, xb)) continue; // aralıklar çakışmıyor
                bool g;
                foreach (var k in Ayristir(x.KoltukNo, out g)) dolu.Add(k);
            }
            var cakisan = liste.Where(dolu.Contains).ToList();
            if (cakisan.Any()) return string.Join(", ", cakisan) + " numaralı koltuk bu yolculuk aralığında dolu.";

            koltuklar = liste.OrderBy(k => k).ToList();
            return null;
        }
    }
}
