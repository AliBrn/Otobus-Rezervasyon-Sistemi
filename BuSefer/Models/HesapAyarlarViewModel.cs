using System;

namespace BuSefer.Models
{
    public class HesapAyarlarViewModel
    {
        // Profil
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string KullaniciAdi { get; set; }

        // Şifre güncelleme
        public string MevcutSifre { get; set; }
        public string YeniSifre { get; set; }
        public string YeniSifreTekrar { get; set; }
    }
}


