using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BuSefer.Models
{
    public class OdemeViewModel
    {
        // Sefer Bilgileri
        public int SeferId { get; set; }
        public string FirmaAdi { get; set; }
        public string KalkisYeri { get; set; }
        public string VarisYeri { get; set; }
        public string KalkisSaati { get; set; }
        public string Tarih { get; set; }
        public string Koltuklar { get; set; }
        public string KoltukDetaylari { get; set; }
        public decimal Fiyat { get; set; }

        // Yolcu Bilgileri
        public string YolcuAd { get; set; }
        public string YolcuSoyad { get; set; }
        public string YolcuTC { get; set; }
        public string YolcuTelefon { get; set; }

        // Ödeme Bilgileri
        public string KartAdSoyad { get; set; }
        public string KartTelefon { get; set; }
        public string KartEmail { get; set; }
        public string KartNumara { get; set; }
        public string KartSonKullanma { get; set; }
        public string KartCVV { get; set; }
    }
}