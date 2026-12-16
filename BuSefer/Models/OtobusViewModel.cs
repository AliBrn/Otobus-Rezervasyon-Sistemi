using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BuSefer.Models
{
    public class OtobusViewModel
    {
        public int OtobusID { get; set; }       // Güncellemede lazım, eklemede 0 olabilir
        public string Plaka { get; set; }
        public int OtobusDurumu { get; set; }
        public int FirmaID { get; set; }        // Foreign Key
        public string FirmaAdi { get; set; }    // Gösterim için (zorunlu değil)
        public int ModelID { get; set; }        // Foreign Key
        public string KoltukDuzeni { get; set; }
        public int KoltukSayisi { get; set; }
        public string Marka { get; set; }
        public bool Tv { get; set; }
        public bool Klima { get; set; }
        public bool Internet { get; set; }
        public string SarjTipi { get; set; }
        public string ModelAdi { get; set; }    

        public string BankaHesapNo { get; set; }
        public int? SurucuID { get; set; }
        public string SurucuAdi { get; set; }
        // Anlık durum (FiloServisi): Seferde / Dinlenmede (sefer arası) / Boşta (park) / Bakımda
        public string DurumMetin { get; set; }
        public string DurumAlt { get; set; }
        public string DurumRenk { get; set; }
        public string Konum { get; set; }
        public string Renk { get; set; }

    }
}