using System;
using System.Collections.Generic;

namespace BuSefer.Models
{
    public class GelirAnaliziViewModel
    {
        public string FirmaAdi { get; set; }

        // A = Net (aktif biletler)
        public int NetYolcuSayisi { get; set; }
        public decimal NetGelir { get; set; }

        // B = Brüt (tüm biletler)
        public int BrutYolcuSayisi { get; set; }
        public decimal BrutGelir { get; set; }

        // İptaller (BiletDurumu == false)
        public int IptalAdet { get; set; }
        public decimal IptalTutar { get; set; }

        public List<GelirOtobusSatirViewModel> OtobusBazli { get; set; }
        public List<IptalDetayViewModel> IptalDetaylari { get; set; }

        public GelirAnaliziViewModel()
        {
            OtobusBazli = new List<GelirOtobusSatirViewModel>();
            IptalDetaylari = new List<IptalDetayViewModel>();
        }
    }

    public class GelirOtobusSatirViewModel
    {
        public int OtobusID { get; set; }
        public string Plaka { get; set; }

        public int SeferSayisi { get; set; }
        public int YolcuSayisiNet { get; set; }
        public int YolcuSayisiBrut { get; set; }

        public decimal NetGelir { get; set; }
        public decimal BrutGelir { get; set; }

        public int IptalAdet { get; set; }
        public decimal IptalTutar { get; set; }
    }

    public class IptalDetayViewModel
    {
        public int BiletID { get; set; }
        public string PNR { get; set; }
        public string YolcuAdi { get; set; }
        public string Telefon { get; set; }
        public string Plaka { get; set; }
        public string GuzergahAdi { get; set; }
        public DateTime SeferTarihi { get; set; }
        public TimeSpan KalkisZamani { get; set; }
        public string KoltukNo { get; set; }
        public string Nereden { get; set; }
        public string Nereye { get; set; }
        public decimal BiletFiyati { get; set; }
        public DateTime? IptalTarihi { get; set; }
        public string IptalNedeni { get; set; }
    }
}


