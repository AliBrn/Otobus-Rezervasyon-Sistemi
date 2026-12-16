using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace BuSefer.Infrastructure
{
    /*
     * Güzergah numaraları (Guzergah.GuzergahNo, EDMX dışında; ham SQL ile okunur/yazılır).
     * Numara firma içinde verilir (ortak şablonların kendi sırası vardır).
     * Gidiş tek numara alır, aynı durakların tam tersi olan dönüş hemen ardından çift numara alır:
     *   1 Diyarbakır → İstanbul (Elazığ üzerinden), 2 İstanbul → Diyarbakır (Elazığ üzerinden), 3 ..., 4 ...
     */
    public static class GuzergahNumara
    {
        public static Dictionary<int, int> Numaralar(BuSeferEntities db, IEnumerable<int> guzergahIdleri)
        {
            var ids = guzergahIdleri.Distinct().ToList();
            if (!ids.Any()) return new Dictionary<int, int>();
            var sql = "SELECT GuzergahID, GuzergahNo FROM dbo.Guzergah WHERE GuzergahNo IS NOT NULL AND GuzergahID IN (" + string.Join(",", ids) + ")";
            return db.Database.SqlQuery<NoSatir>(sql).ToList().ToDictionary(x => x.GuzergahID, x => x.GuzergahNo.Value);
        }

        public static int? Numara(BuSeferEntities db, int guzergahId)
        {
            int n;
            return Numaralar(db, new[] { guzergahId }).TryGetValue(guzergahId, out n) ? (int?)n : null;
        }

        // "3 · Diyarbakır - İstanbul" gibi
        public static string Etiket(int? no, string ad)
        {
            return no.HasValue ? no.Value + " · " + ad : ad;
        }

        private static void Yaz(BuSeferEntities db, int guzergahId, int no)
        {
            db.Database.ExecuteSqlCommand("UPDATE dbo.Guzergah SET GuzergahNo = @no WHERE GuzergahID = @id",
                new SqlParameter("@no", no), new SqlParameter("@id", guzergahId));
        }

        /*
         * Firmanın numarasız güzergahlarına numara verir. Tam tersi olan güzergahla çift olarak numaralanır.
         * tersOlustur verilirse ters yönü olmayan güzergah için önce ters güzergah oluşturulur.
         */
        public static void Tamamla(BuSeferEntities db, int? firmaId, Func<int, int?> tersOlustur = null)
        {
            var guzIds = db.Guzergah.Where(g => g.FirmaID == firmaId).Select(g => g.GuzergahID).ToList();
            if (!guzIds.Any()) return;
            var nolar = Numaralar(db, guzIds);
            if (nolar.Count == guzIds.Count) return;

            var duraklar = db.GuzergahSehirleri.Where(gs => guzIds.Contains(gs.GuzergahID))
                .OrderBy(gs => gs.SiraNo).Select(gs => new { gs.GuzergahID, gs.SehirID }).ToList()
                .GroupBy(x => x.GuzergahID).ToDictionary(g => g.Key, g => g.Select(x => x.SehirID).ToList());
            Func<int, int?> tersBul = id =>
            {
                List<int> d;
                if (!duraklar.TryGetValue(id, out d) || d.Count < 2) return null;
                var ters = Enumerable.Reverse(d).ToList();
                return duraklar.Where(kv => kv.Key != id && kv.Value.SequenceEqual(ters)).Select(kv => (int?)kv.Key).OrderBy(x => x).FirstOrDefault();
            };
            var kullanilan = new HashSet<int>(nolar.Values);
            Func<int> yeniTek = () => { int n = 1; while (kullanilan.Contains(n) || kullanilan.Contains(n + 1)) n += 2; return n; };

            foreach (var id in guzIds.OrderBy(x => x).ToList())
            {
                if (nolar.ContainsKey(id)) continue;
                var tersId = tersBul(id);
                if (!tersId.HasValue && tersOlustur != null && duraklar.ContainsKey(id) && duraklar[id].Count >= 2)
                {
                    tersId = tersOlustur(id);
                    if (tersId.HasValue) duraklar[tersId.Value] = Enumerable.Reverse(duraklar[id]).ToList();
                }

                int no;
                if (tersId.HasValue && nolar.ContainsKey(tersId.Value))
                {
                    var t = nolar[tersId.Value];
                    var es = t % 2 == 1 ? t + 1 : t - 1;
                    no = (es > 0 && !kullanilan.Contains(es)) ? es : yeniTek();
                }
                else no = yeniTek();
                Yaz(db, id, no); nolar[id] = no; kullanilan.Add(no);

                if (tersId.HasValue && !nolar.ContainsKey(tersId.Value))
                {
                    var es = no % 2 == 1 ? no + 1 : no - 1;
                    var tNo = (es > 0 && !kullanilan.Contains(es)) ? es : yeniTek();
                    Yaz(db, tersId.Value, tNo); nolar[tersId.Value] = tNo; kullanilan.Add(tNo);
                }
            }
        }

        public class NoSatir
        {
            public int GuzergahID { get; set; }
            public int? GuzergahNo { get; set; }
        }
    }
}
