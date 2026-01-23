using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BuSefer.Infrastructure
{
    public static class GeoNeighbors
    {
        // Undirected adjacency: A listed as neighbor of B implies B neighbor of A (tek kayıt / çift yön kullanımına uygun)
        private static readonly Lazy<Dictionary<string, List<string>>> _map =
            new Lazy<Dictionary<string, List<string>>>(LoadMap, isThreadSafe: true);

        private static CultureInfo Tr => CultureInfo.GetCultureInfo("tr-TR");

        private static string Norm(string s)
        {
            return (s ?? string.Empty).Trim().ToLower(Tr);
        }

        private static Dictionary<string, List<string>> LoadMap()
        {
            // Dosya okuma yok: veri kodun içinde gömülü (localhost refused riskini azaltmak için IO/parse yok).
            return GeoNeighborsEmbedded.Build();
        }

        public static IReadOnlyCollection<string> AllCities
        {
            get
            {
                return _map.Value.Keys
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x.Trim())
                    .OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase)
                    .ToList();
            }
        }

        public static bool AreNeighbors(string cityA, string cityB)
        {
            var a = (cityA ?? "").Trim();
            var b = (cityB ?? "").Trim();
            if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b)) return false;
            if (Norm(a) == Norm(b)) return false;

            var map = _map.Value;
            var aKey = map.Keys.FirstOrDefault(k => Norm(k) == Norm(a));
            if (aKey == null) return false;
            List<string> neighbors;
            return map.TryGetValue(aKey, out neighbors) && neighbors.Any(x => Norm(x) == Norm(b));
        }

        public static List<string> GetNeighbors(string city)
        {
            var c = (city ?? "").Trim();
            if (string.IsNullOrWhiteSpace(c)) return new List<string>();

            var map = _map.Value;
            var key = map.Keys.FirstOrDefault(k => Norm(k) == Norm(c));
            if (key == null) return new List<string>();

            List<string> list;
            return map.TryGetValue(key, out list)
                ? list.Distinct(StringComparer.CurrentCultureIgnoreCase).OrderBy(x => x).ToList()
                : new List<string>();
        }
    }
}


