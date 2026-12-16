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

        // Yolcu araması: seçilen biniş/iniş ilindeki tahmini saatler, süre, boş koltuk ve güzergah durakları
        public DateTime BinisZamani { get; set; }
        public DateTime InisZamani { get; set; }
        public string SureMetni { get; set; }
        public int BosKoltuk { get; set; }
        public string GuzergahMetni { get; set; }
        public List<DurakSecenek> Duraklar { get; set; } = new List<DurakSecenek>();
    }

    // Ödeme tamamlandı sayfasındaki bilet özeti
    // Profilim > Biletlerim satırı (ViewBag'de anonim tip çalışmadığı için tipli sınıf)
    public class ProfilBilet
    {
        public int BiletID { get; set; }
        public string PNR { get; set; }
        public string YolcuAd { get; set; }
        public string YolcuSoyad { get; set; }
        public string FirmaAdi { get; set; }
        public string KoltukNo { get; set; }
        public decimal BiletFiyati { get; set; }
        public DateTime AlisTarihi { get; set; }
        public DateTime SeferTarihi { get; set; }
        public bool BiletDurumu { get; set; }
        public TimeSpan KalkisZamani { get; set; }
        public string Guzergah { get; set; }
        public bool IptalEdilebilir { get; set; }
    }

    // Bilet Sorgula sonucu (ViewBag'de anonim tip çalışmadığı için tipli sınıf)
    public class SorguBilet
    {
        public int BiletID { get; set; }
        public string PNR { get; set; }
        public string KoltukNo { get; set; }
        public decimal BiletFiyati { get; set; }
        public bool BiletDurumu { get; set; }
        public DateTime AlisTarihi { get; set; }
        public string YolcuAd { get; set; }
        public string YolcuSoyad { get; set; }
        public string FirmaAdi { get; set; }
        public string Plaka { get; set; }
        public string KalkisSehir { get; set; }
        public string VarisSehir { get; set; }
        public DateTime SeferTarihi { get; set; }
        public TimeSpan KalkisZamani { get; set; }
    }

    public class BiletOzet
    {
        public string PNR { get; set; }
        public string Firma { get; set; }
        public string Logo { get; set; }
        public string Plaka { get; set; }
        public string Nereden { get; set; }
        public string Nereye { get; set; }
        public DateTime Binis { get; set; }
        public DateTime? Inis { get; set; }
        public string Koltuklar { get; set; }
        public string Yolcu { get; set; }
        public decimal Tutar { get; set; }
        public decimal Indirim { get; set; }
    }

    public class DurakSecenek
    {
        public int SehirID { get; set; }
        public string Ad { get; set; }
        public string Saat { get; set; }
    }





    // Sefer Index sayfası için ViewModel
    public class SeferListeViewModel
    {
        public int SeferID { get; set; }
        public int? GuzergahNo { get; set; }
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
        public int? SurucuID { get; set; }
        public string SurucuAdi { get; set; }

        // Sefer planlama alanları
        public byte Durum { get; set; }
        public DateTime KalkisTarihSaat { get; set; }
        public DateTime VarisTarihSaat { get; set; }
        public int GecikmeDakika { get; set; }
        public string IptalNedeni { get; set; }
        public int? SeferPlanID { get; set; }
        public int BiletSayisi { get; set; }
        public int OtobusID { get; set; }
        public int GuzergahID { get; set; }
        public int KalkisYeriID { get; set; }
        public int VarisYeriID { get; set; }
        public string Uyari { get; set; }
    }
}