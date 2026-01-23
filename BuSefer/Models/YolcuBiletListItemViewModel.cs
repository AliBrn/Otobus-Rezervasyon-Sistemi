using System;

namespace BuSefer.Models
{
    public class YolcuBiletListItemViewModel
    {
        public int BiletID { get; set; }
        public string PNR { get; set; }
        public string KoltukNo { get; set; }
        public bool BiletDurumu { get; set; }

        public string YolcuAdi { get; set; }
        public string Telefon { get; set; }

        public DateTime AlisTarihi { get; set; }
        public decimal BiletFiyati { get; set; }

        public int SeferID { get; set; }
        public DateTime SeferTarihi { get; set; }
        public TimeSpan KalkisZamani { get; set; }
        public string GuzergahAdi { get; set; }
        public string Plaka { get; set; }

        public string Nereden { get; set; }
        public string Nereye { get; set; }
    }
}


