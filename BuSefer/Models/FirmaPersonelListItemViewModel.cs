using System;

namespace BuSefer.Models
{
    public class FirmaPersonelListItemViewModel
    {
        public int PersonelID { get; set; }
        public int FirmaID { get; set; }
        public string FirmaAdi { get; set; }

        public int KullaniciID { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }

        public byte YetkiTipi { get; set; }
        public string YetkiTipiAciklama { get; set; }

        public decimal Maas { get; set; }
        public bool AktifMi { get; set; }

        // Sürücünün varsayılan (atanmış) otobüsü
        public int? OtobusID { get; set; }
        public string OtobusPlaka { get; set; }
    }
}


