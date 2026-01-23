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

    }
}