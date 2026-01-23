using System;

namespace BuSefer.Models
{
    public class FirmaSeferBiletOzetViewModel
    {
        public int SeferID { get; set; }
        public string GuzergahAdi { get; set; }
        public string Plaka { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public TimeSpan KalkisZamani { get; set; }

        public string KoltukDuzeni { get; set; }
        public int KoltukSayisi { get; set; }

        public int DoluKoltukSayisi { get; set; }
        public int YolcuSayisi { get; set; }
        public decimal ToplamGelir { get; set; }

        public DateTime KalkisDateTime => BaslangicTarihi.Date.Add(KalkisZamani);
    }
}


