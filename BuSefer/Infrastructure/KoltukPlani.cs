using System;
using System.Collections.Generic;

namespace BuSefer.Infrastructure
{
    // Otobüs koltuk planı: koltuk düzenine (2+1, 2+2) ve koltuk sayısına göre yatay otobüs görünümü üretir.
    // Ön taraf solda, şoför sol tarafta (görünümün altında).
    // Her sütun bir koltuk sırasıdır. Numaralama: önce sol taraf (cam → koridor), sonra sağ taraf (koridor → cam).
    //   2+1: 1 tekli (sol), 2-3 ikili (sağ) | 2+2: 1-2 sol, 3-4 sağ
    // Satırlar (yukarıdan aşağı): sağ cam ... sağ koridor, KORİDOR, sol koridor ... sol cam.
    public class KoltukPlani
    {
        public List<int?[]> Satirlar { get; private set; }
        public int KoridorSatiri { get; private set; }
        public int SutunSayisi { get; private set; }
        public int Sol { get; private set; }
        public int Sag { get; private set; }
        public string Duzen { get { return Sag + "+" + Sol; } }

        public static KoltukPlani Olustur(string koltukDuzeni, int koltukSayisi)
        {
            int sag = 2, sol = 2;
            var parcalar = (koltukDuzeni ?? "").Replace(" ", "").Split('+');
            int a, b;
            if (parcalar.Length == 2 && int.TryParse(parcalar[0], out a) && int.TryParse(parcalar[1], out b))
            {
                sag = Math.Max(1, Math.Min(3, a));
                sol = Math.Max(1, Math.Min(3, b));
            }
            var sayi = Math.Max(0, Math.Min(80, koltukSayisi));
            var sirada = sol + sag;
            var tam = sayi / sirada;
            var kalan = sayi % sirada;

            // Tek koltuk artıyorsa son sıranın koridoruna konur (arka sıra); fazlası yeni yarım sıra olur
            var arkaKoridor = kalan == 1 && tam > 0;
            var sutun = tam + (kalan > 0 && !arkaKoridor ? 1 : 0);

            var satirSayisi = sag + 1 + sol;
            var satirlar = new List<int?[]>();
            for (int i = 0; i < satirSayisi; i++) satirlar.Add(new int?[sutun]);

            int no = 1;
            for (int c = 0; c < sutun && no <= sayi; c++)
            {
                // sol taraf: cam (en alt satır) → koridor
                for (int k = 0; k < sol && no <= sayi; k++)
                {
                    var satir = satirSayisi - 1 - k;
                    satirlar[satir][c] = no++;
                }
                // sağ taraf: koridor → cam (en üst satır)
                for (int k = 0; k < sag && no <= sayi; k++)
                {
                    var satir = sag - 1 - k;
                    satirlar[satir][c] = no++;
                }
                if (arkaKoridor && c == sutun - 1 && no <= sayi)
                    satirlar[sag][c] = no++;
            }

            return new KoltukPlani { Satirlar = satirlar, KoridorSatiri = sag, SutunSayisi = sutun, Sol = sol, Sag = sag };
        }
    }

    // Koltuk planı partial görünümünün modeli
    public class KoltukPlaniGorunum
    {
        public KoltukPlani Plan { get; set; }
        public int SeferID { get; set; }
        public HashSet<int> Dolu { get; set; } = new HashSet<int>();
        public Dictionary<int, int> BiletSayisi { get; set; } = new Dictionary<int, int>();
        public string BosSinif { get; set; } = "available";
        public string DoluSinif { get; set; } = "occupied";
    }
}
