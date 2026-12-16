using System.Collections.Generic;
using System.Linq;

namespace BuSefer.Infrastructure
{
    // Firma seçim listeleri: silinmiş firmalar çıkmaz; aynı adlı firmalar numarasıyla ayırt edilir
    public static class FirmaSecenekleri
    {
        public class Secenek
        {
            public int FirmaID { get; set; }
            public string FirmaAdi { get; set; }
            public string Etiket { get; set; }
        }

        public static List<Secenek> Liste(BuSeferEntities db)
        {
            var firmalar = db.Firma.Where(f => f.Sil != false).OrderBy(f => f.FirmaAdi).ThenBy(f => f.FirmaID).ToList();
            var tekrar = new HashSet<string>(firmalar.GroupBy(f => (f.FirmaAdi ?? "").Trim().ToLower()).Where(g => g.Count() > 1).Select(g => g.Key));
            return firmalar.Select(f => new Secenek
            {
                FirmaID = f.FirmaID,
                FirmaAdi = f.FirmaAdi,
                Etiket = tekrar.Contains((f.FirmaAdi ?? "").Trim().ToLower()) ? f.FirmaAdi + " (firma no " + f.FirmaID + ")" : f.FirmaAdi
            }).ToList();
        }

        public static Dictionary<int, string> Etiketler(BuSeferEntities db)
        {
            return Liste(db).ToDictionary(x => x.FirmaID, x => x.Etiket);
        }
    }
}
