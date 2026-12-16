using System;
using System.Collections.Generic;
using System.Linq;

namespace BuSefer.Infrastructure
{
    /*
     * Bilet fiyatı = güzergah üzerindeki komşu il (segment) fiyatlarının toplamı.
     * Örn. Diyarbakır → Gaziantep yolculuğu, yalnızca bu iki il arasındaki segmentlerin toplamıdır;
     * Diyarbakır → İstanbul ise tüm segmentlerin toplamı.
     * Fiyat önceliği: firmanın kendi segment fiyatı (SehirFiyat.FirmaID) > ortak fiyat (FirmaID NULL).
     * Segment fiyatı yönden bağımsızdır (A→B ile B→A aynı kayıt).
     */
    // 9 haneli, benzersiz PNR. (Eski kod her çağrıda new Random() kullandığı için
    // aynı anda kesilen biletlere aynı PNR veriliyordu.)
    public static class PnrUretici
    {
        public static string Uret(BuSeferEntities db)
        {
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                var buf = new byte[4];
                for (int deneme = 0; deneme < 20; deneme++)
                {
                    rng.GetBytes(buf);
                    var pnr = (BitConverter.ToUInt32(buf, 0) % 900000000 + 100000000).ToString();
                    if (!db.Bilet.Any(b => b.PNR == pnr)) return pnr;
                }
            }
            throw new InvalidOperationException("PNR üretilemedi, tekrar deneyin.");
        }
    }

    public static class FiyatServisi
    {
        public static string Anahtar(int a, int b)
        {
            return Math.Min(a, b) + "-" + Math.Max(a, b);
        }

        // Segment fiyat haritası: anahtar -> (fiyat, firmaya özel mi)
        public static Dictionary<string, Tuple<decimal, bool>> SegmentHaritasi(BuSeferEntities db, ICollection<int> sehirIds, int? firmaId, DateTime an)
        {
            var kayitlar = db.SehirFiyat
                .Where(sf => sehirIds.Contains(sf.BaslangicSehirID) && sehirIds.Contains(sf.VarisSehirID)
                             && sf.BaslangicTarihi <= an && sf.BitisTarihi >= an
                             && (sf.FirmaID == null || sf.FirmaID == firmaId))
                .OrderByDescending(sf => sf.BaslangicTarihi)
                .ToList();

            var harita = new Dictionary<string, Tuple<decimal, bool>>();
            // önce firmaya özel, sonra ortak
            foreach (var sf in kayitlar.Where(x => firmaId.HasValue && x.FirmaID == firmaId))
            {
                var k = Anahtar(sf.BaslangicSehirID, sf.VarisSehirID);
                if (!harita.ContainsKey(k)) harita[k] = Tuple.Create(sf.Fiyat, true);
            }
            foreach (var sf in kayitlar.Where(x => x.FirmaID == null))
            {
                var k = Anahtar(sf.BaslangicSehirID, sf.VarisSehirID);
                if (!harita.ContainsKey(k)) harita[k] = Tuple.Create(sf.Fiyat, false);
            }
            return harita;
        }

        public static bool SegmentFiyati(Dictionary<string, Tuple<decimal, bool>> harita, int a, int b, out decimal fiyat)
        {
            Tuple<decimal, bool> t;
            if (harita.TryGetValue(Anahtar(a, b), out t)) { fiyat = t.Item1; return true; }
            fiyat = 0;
            return false;
        }

        // Sıralı durak listesinde basId'den varId'ye yolculuk fiyatı
        public static bool YolculukFiyati(BuSeferEntities db, List<int> duraklar, int basId, int varId, int? firmaId,
                                          DateTime an, out decimal toplam, out string hata)
        {
            toplam = 0;
            hata = null;
            if (duraklar == null || duraklar.Count < 2) { hata = "Güzergah durakları tanımlı değil."; return false; }

            var i = duraklar.IndexOf(basId);
            var j = duraklar.IndexOf(varId);
            if (i == -1 || j == -1) { hata = "Seçilen şehirler bu güzergah üzerinde bulunamadı."; return false; }
            if (i >= j) { hata = "Kalkış şehri, varış şehrinden önce gelmeli."; return false; }

            var harita = SegmentHaritasi(db, duraklar, firmaId, an);
            for (int k = i; k < j; k++)
            {
                decimal f;
                if (!SegmentFiyati(harita, duraklar[k], duraklar[k + 1], out f))
                {
                    var a = db.Sehirler.Find(duraklar[k]);
                    var b = db.Sehirler.Find(duraklar[k + 1]);
                    hata = "Eksik segment fiyatı: " + (a != null ? a.Sehir : duraklar[k].ToString()) + " ↔ " + (b != null ? b.Sehir : duraklar[k + 1].ToString());
                    toplam = 0;
                    return false;
                }
                toplam += f;
            }
            return true;
        }

        public static List<int> Duraklar(BuSeferEntities db, int guzergahId)
        {
            return db.GuzergahSehirleri
                .Where(gs => gs.GuzergahID == guzergahId)
                .OrderBy(gs => gs.SiraNo)
                .Select(gs => gs.SehirID)
                .ToList();
        }
    }
}
