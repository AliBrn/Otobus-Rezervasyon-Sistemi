using System;
using System.Collections.Generic;

namespace BuSefer.Models
{
    public class GiderAnaliziViewModel
    {
        public string FirmaAdi { get; set; }
        public bool IsAdminView { get; set; }

        public decimal ToplamGider { get; set; }
        public decimal ToplamOtobusGideri { get; set; }
        public decimal ToplamFirmaGideri { get; set; }

        public int OtobusGiderAdet { get; set; }
        public int KisiselGiderAdet { get; set; }

        // Firma giderleri altında ayrıca göstermek için (FirmaPersonel.Maas toplamı)
        public int AktifPersonelSayisi { get; set; }
        public decimal AylikPersonelUcretToplami { get; set; }
        public List<PersonelMaasItemViewModel> PersonelMaaslari { get; set; }

        // Kişisel harcamalar personel bazlı toplam
        public Dictionary<string, decimal> KisiselPersonelToplamlari { get; set; }

        public List<GiderKalemViewModel> OtobusGiderleri { get; set; }
        public List<GiderKalemViewModel> FirmaGiderleri { get; set; }

        public Dictionary<string, decimal> OtobusKategoriToplamlari { get; set; }
        public Dictionary<string, decimal> FirmaKategoriToplamlari { get; set; }

        // Admin: firma bazlı özet
        public List<FirmaGiderOzetViewModel> FirmaOzetleri { get; set; }

        public GiderAnaliziViewModel()
        {
            OtobusGiderleri = new List<GiderKalemViewModel>();
            FirmaGiderleri = new List<GiderKalemViewModel>();
            OtobusKategoriToplamlari = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            FirmaKategoriToplamlari = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            PersonelMaaslari = new List<PersonelMaasItemViewModel>();
            KisiselPersonelToplamlari = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            FirmaOzetleri = new List<FirmaGiderOzetViewModel>();
        }
    }

    public class GiderKalemViewModel
    {
        public int HarcamaID { get; set; }
        public DateTime Tarih { get; set; }
        public string HarcamaTuru { get; set; }
        public string Kategori { get; set; }
        public decimal Tutar { get; set; }
        public string Aciklama { get; set; }

        public int? OtobusID { get; set; }
        public string OtobusPlaka { get; set; } // null ise "Otobüs yok/atanmadı"

        public string PersonelAdi { get; set; }
    }

    public class PersonelMaasItemViewModel
    {
        public string PersonelAdi { get; set; }
        public decimal Maas { get; set; }
    }

    public class FirmaGiderOzetViewModel
    {
        public int FirmaID { get; set; }
        public string FirmaAdi { get; set; }
        public decimal ToplamGider { get; set; }
        public decimal ToplamOtobusGideri { get; set; }
        public decimal ToplamFirmaGideri { get; set; }
        public decimal AylikPersonelUcretToplami { get; set; }
        public int HarcamaAdet { get; set; }
        public int AktifPersonelSayisi { get; set; }
    }
}


