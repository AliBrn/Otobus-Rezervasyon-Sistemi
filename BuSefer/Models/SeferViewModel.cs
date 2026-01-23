using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BuSefer.Models
{

    // Koltuk Sıralama yapma için
    public class SeferViewModel
    {
        public int SeferID { get; set; }
        public int GuzergahID { get; set; }
        public int BaslangicSehirID { get; set; }
        public int VarisSehirID { get; set; }
        public string FirmaAdi { get; set; }
        public string KalkisYeri { get; set; }
        public string VarisYeri { get; set; }
        public string KalkisSaati { get; set; }
        public string Tarih { get; set; }
        public string OtobusPlaka { get; set; }
        public DateTime Saat { get; set; }
        public string KoltukDuzeni { get; set; }
        public int KoltukSayisi { get; set; }
        public decimal Fiyat { get; set; }
        public List<int> DoluKoltuklar { get; set; } = new List<int>();
    }





    // Sefer Index sayfası için ViewModel
    public class SeferListeViewModel
    {
        public int SeferID { get; set; }
        public string FirmaAdi { get; set; }
        public string GuzergahAdi { get; set; }
        public string Plaka { get; set; }
        public string KalkisSehri { get; set; }
        public string VarisSehri { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public TimeSpan KalkisZamani { get; set; }
        public int KoltukSayisi { get; set; }
        public byte OtobusDurumu { get; set; }
        public string OtobusDurumuMetin { get; set; }
    }
}