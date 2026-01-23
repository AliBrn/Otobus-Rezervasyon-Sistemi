using System;
using System.Collections.Generic;
using System.Linq;

namespace BuSefer.Infrastructure
{
    internal static class GeoNeighborsEmbedded
    {
        // Kaynak: kullanıcı tarafından sağlanan il-komşu listesi (JSON’dan gömüldü)
        private static readonly Dictionary<string, string[]> Raw = new Dictionary<string, string[]>(StringComparer.CurrentCultureIgnoreCase)
        {
            { "Adana", new[] { "Mersin", "Niğde", "Kayseri", "Kahramanmaraş", "Osmaniye", "Hatay" } },
            { "Adıyaman", new[] { "Malatya", "Kahramanmaraş", "Gaziantep", "Şanlıurfa", "Diyarbakır" } },
            { "Afyonkarahisar", new[] { "Kütahya", "Uşak", "Denizli", "Burdur", "Isparta", "Konya", "Eskişehir" } },
            { "Ağrı", new[] { "Iğdır", "Kars", "Erzurum", "Muş", "Bitlis", "Van" } },
            { "Amasya", new[] { "Samsun", "Tokat", "Yozgat", "Çorum" } },
            { "Ankara", new[] { "Çankırı", "Kırıkkale", "Kırşehir", "Aksaray", "Konya", "Eskişehir", "Bolu" } },
            { "Antalya", new[] { "Muğla", "Burdur", "Isparta", "Konya", "Karaman", "Mersin" } },
            { "Artvin", new[] { "Rize", "Erzurum", "Ardahan" } },
            { "Aydın", new[] { "İzmir", "Manisa", "Denizli", "Muğla" } },
            { "Balıkesir", new[] { "Çanakkale", "Bursa", "Kütahya", "Manisa", "İzmir" } },
            { "Bilecik", new[] { "Sakarya", "Bolu", "Eskişehir", "Kütahya", "Bursa" } },
            { "Bingöl", new[] { "Erzurum", "Muş", "Diyarbakır", "Elazığ", "Tunceli", "Erzincan" } },
            { "Bitlis", new[] { "Ağrı", "Van", "Siirt", "Batman", "Muş" } },
            { "Bolu", new[] { "Zonguldak", "Karabük", "Çankırı", "Ankara", "Eskişehir", "Bilecik", "Sakarya", "Düzce" } },
            { "Burdur", new[] { "Afyonkarahisar", "Isparta", "Antalya", "Muğla", "Denizli" } },
            { "Bursa", new[] { "Yalova", "Kocaeli", "Sakarya", "Bilecik", "Kütahya", "Balıkesir" } },
            { "Çanakkale", new[] { "Edirne", "Tekirdağ", "Balıkesir" } },
            { "Çankırı", new[] { "Kastamonu", "Çorum", "Kırıkkale", "Ankara", "Bolu", "Karabük" } },
            { "Çorum", new[] { "Sinop", "Samsun", "Amasya", "Yozgat", "Kırıkkale", "Çankırı", "Kastamonu" } },
            { "Denizli", new[] { "Manisa", "Uşak", "Afyonkarahisar", "Isparta", "Burdur", "Muğla", "Aydın" } },
            { "Diyarbakır", new[] { "Bingöl", "Muş", "Batman", "Mardin", "Şanlıurfa", "Adıyaman", "Elazığ" } },
            { "Edirne", new[] { "Kırklareli", "Tekirdağ", "Çanakkale" } },
            { "Elazığ", new[] { "Tunceli", "Bingöl", "Diyarbakır", "Adıyaman", "Malatya", "Erzincan" } },
            { "Erzincan", new[] { "Giresun", "Gümüşhane", "Bayburt", "Erzurum", "Bingöl", "Tunceli", "Elazığ", "Malatya", "Sivas" } },
            { "Erzurum", new[] { "Rize", "Artvin", "Ardahan", "Kars", "Ağrı", "Muş", "Bingöl", "Erzincan", "Bayburt" } },
            { "Eskişehir", new[] { "Bolu", "Ankara", "Konya", "Afyonkarahisar", "Kütahya", "Bilecik" } },
            { "Gaziantep", new[] { "Kahramanmaraş", "Adıyaman", "Şanlıurfa", "Kilis", "Hatay" } },
            { "Giresun", new[] { "Ordu", "Sivas", "Erzincan", "Gümüşhane", "Trabzon" } },
            { "Gümüşhane", new[] { "Trabzon", "Giresun", "Erzincan", "Bayburt" } },
            { "Hakkari", new[] { "Van", "Şırnak" } },
            { "Hatay", new[] { "Adana", "Osmaniye", "Gaziantep" } },
            { "Isparta", new[] { "Afyonkarahisar", "Konya", "Antalya", "Burdur" } },
            { "Mersin", new[] { "Antalya", "Karaman", "Konya", "Niğde", "Adana" } },
            { "İstanbul", new[] { "Kocaeli", "Tekirdağ" } },
            { "İzmir", new[] { "Manisa", "Aydın", "Balıkesir" } },
            { "Kars", new[] { "Ardahan", "Iğdır", "Ağrı", "Erzurum" } },
            { "Kastamonu", new[] { "Sinop", "Çorum", "Çankırı", "Karabük", "Bartın" } },
            { "Kayseri", new[] { "Yozgat", "Sivas", "Kahramanmaraş", "Adana", "Niğde", "Nevşehir", "Kırşehir" } },
            { "Kırklareli", new[] { "Edirne", "Tekirdağ" } },
            { "Kırşehir", new[] { "Kırıkkale", "Yozgat", "Kayseri", "Nevşehir", "Aksaray", "Ankara" } },
            { "Kocaeli", new[] { "İstanbul", "Yalova", "Bursa", "Sakarya" } },
            { "Konya", new[] { "Ankara", "Kırşehir", "Aksaray", "Niğde", "Mersin", "Karaman", "Antalya", "Isparta", "Afyonkarahisar", "Eskişehir" } },
            { "Kütahya", new[] { "Bursa", "Bilecik", "Eskişehir", "Afyonkarahisar", "Uşak", "Manisa", "Balıkesir" } },
            { "Malatya", new[] { "Erzincan", "Elazığ", "Adıyaman", "Kahramanmaraş", "Sivas" } },
            { "Manisa", new[] { "Balıkesir", "Kütahya", "Uşak", "Denizli", "Aydın", "İzmir" } },
            { "Kahramanmaraş", new[] { "Sivas", "Malatya", "Adıyaman", "Gaziantep", "Osmaniye", "Adana", "Kayseri" } },
            { "Mardin", new[] { "Şanlıurfa", "Diyarbakır", "Batman", "Siirt", "Şırnak" } },
            { "Muğla", new[] { "Aydın", "Denizli", "Burdur", "Antalya" } },
            { "Muş", new[] { "Erzurum", "Ağrı", "Bitlis", "Batman", "Diyarbakır", "Bingöl" } },
            { "Nevşehir", new[] { "Kırşehir", "Kayseri", "Niğde", "Aksaray" } },
            { "Niğde", new[] { "Nevşehir", "Kayseri", "Adana", "Mersin", "Konya", "Aksaray" } },
            { "Ordu", new[] { "Samsun", "Tokat", "Sivas", "Giresun" } },
            { "Rize", new[] { "Artvin", "Erzurum", "Bayburt", "Trabzon" } },
            { "Sakarya", new[] { "Düzce", "Bolu", "Bilecik", "Bursa", "Kocaeli" } },
            { "Samsun", new[] { "Sinop", "Çorum", "Amasya", "Tokat", "Ordu" } },
            { "Siirt", new[] { "Batman", "Bitlis", "Van", "Şırnak", "Mardin" } },
            { "Sinop", new[] { "Kastamonu", "Çorum", "Samsun" } },
            { "Sivas", new[] { "Ordu", "Giresun", "Erzincan", "Malatya", "Kahramanmaraş", "Kayseri", "Yozgat", "Tokat" } },
            { "Tekirdağ", new[] { "Edirne", "Kırklareli", "İstanbul", "Çanakkale" } },
            { "Tokat", new[] { "Samsun", "Ordu", "Sivas", "Yozgat", "Amasya" } },
            { "Trabzon", new[] { "Rize", "Bayburt", "Gümüşhane", "Giresun" } },
            { "Tunceli", new[] { "Erzincan", "Bingöl", "Elazığ" } },
            { "Şanlıurfa", new[] { "Gaziantep", "Adıyaman", "Diyarbakır", "Mardin" } },
            { "Uşak", new[] { "Kütahya", "Afyonkarahisar", "Denizli", "Manisa" } },
            { "Van", new[] { "Ağrı", "Iğdır", "Hakkari", "Şırnak", "Siirt", "Bitlis" } },
            { "Yozgat", new[] { "Çorum", "Amasya", "Tokat", "Sivas", "Kayseri", "Kırşehir", "Kırıkkale" } },
            { "Zonguldak", new[] { "Düzce", "Bolu", "Karabük", "Bartın" } },
            { "Aksaray", new[] { "Kırşehir", "Nevşehir", "Niğde", "Konya", "Ankara" } },
            { "Bayburt", new[] { "Trabzon", "Rize", "Erzurum", "Erzincan", "Gümüşhane" } },
            { "Karaman", new[] { "Konya", "Mersin", "Antalya" } },
            { "Kırıkkale", new[] { "Çankırı", "Çorum", "Yozgat", "Kırşehir", "Ankara" } },
            { "Batman", new[] { "Muş", "Bitlis", "Siirt", "Mardin", "Diyarbakır" } },
            { "Şırnak", new[] { "Siirt", "Van", "Hakkari", "Mardin" } },
            { "Bartın", new[] { "Zonguldak", "Karabük", "Kastamonu" } },
            { "Ardahan", new[] { "Artvin", "Erzurum", "Kars" } },
            { "Iğdır", new[] { "Kars", "Ağrı", "Van" } },
            { "Yalova", new[] { "Kocaeli", "Bursa" } },
            { "Karabük", new[] { "Bartın", "Kastamonu", "Çankırı", "Bolu", "Zonguldak" } },
            { "Kilis", new[] { "Gaziantep" } },
            { "Osmaniye", new[] { "Kahramanmaraş", "Gaziantep", "Hatay", "Adana" } },
            { "Düzce", new[] { "Zonguldak", "Bolu", "Sakarya" } }
        };

        public static Dictionary<string, List<string>> Build()
        {
            var adj = new Dictionary<string, HashSet<string>>(StringComparer.CurrentCultureIgnoreCase);

            foreach (var kv in Raw)
            {
                EnsureNode(adj, kv.Key);
                var arr = kv.Value ?? new string[0];
                for (var i = 0; i < arr.Length; i++)
                {
                    AddUndirectedEdge(adj, kv.Key, arr[i]);
                }
            }

            return adj.ToDictionary(
                kv => kv.Key,
                kv => kv.Value.OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase).ToList(),
                StringComparer.CurrentCultureIgnoreCase
            );
        }

        private static void EnsureNode(Dictionary<string, HashSet<string>> adj, string n)
        {
            if (adj == null) return;
            if (string.IsNullOrWhiteSpace(n)) return;
            n = n.Trim();
            if (!adj.ContainsKey(n))
                adj[n] = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);
        }

        private static void AddUndirectedEdge(Dictionary<string, HashSet<string>> adj, string a, string b)
        {
            if (adj == null) return;
            a = (a ?? "").Trim();
            b = (b ?? "").Trim();
            if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b)) return;
            if (string.Equals(a, b, StringComparison.CurrentCultureIgnoreCase)) return;

            EnsureNode(adj, a);
            EnsureNode(adj, b);
            adj[a].Add(b);
            adj[b].Add(a);
        }
    }
}


