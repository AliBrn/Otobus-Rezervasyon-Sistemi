using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BuSefer.Models
{
    public class Degerler
    {
        public int ToplamFirma { get; set; }
        public int ToplamCalisan { get; set; }
        public int ToplamOtobus { get; set; }
        public int TanimliGuzergah { get; set; }
        public decimal EnDusukFiyat { get; set; }
        public decimal EnYuksekFiyat { get; set; }
        public int ToplamSehir { get; set; }
        public int ToplamKullanici { get; set; }
        public int ToplamBilet { get; set; }
        // Kayıt adedi (firma paneli de kullanıyor)
        public int ToplamHarcama { get; set; }
        // Tutar toplamı (admin dashboard)
        public decimal ToplamHarcamaTutar { get; set; }
        public decimal GelirHarcama { get; set; }
        public decimal GiderHarcama { get; set; }
        public int ToplamFatura { get; set; }

        public int FirmaCalisan { get; set; }

        // Admin dashboard ek kartları
        // “Aktif sefer” admin dashboard tanımı: sistemde oluşturulmuş toplam sefer sayısı
        public int AktifSefer { get; set; }
        public int AktifGuzergah { get; set; }
        public int PasifGuzergah { get; set; }
        public decimal ToplamGelir { get; set; }
        // “Toplam gider” yerine gösterilecek: toplam personel maaş
        public decimal ToplamPersonelMaas { get; set; }
        // “Toplam fatura” yerine gösterilecek: bugün kalkan sefer sayısı
        public int BugunKalkanSefer { get; set; }
        
    }
}