namespace BuSefer.Models
{
    public class KullaniciIslemleriListItemViewModel
    {
        public int KullaniciID { get; set; }
        public string AdSoyad { get; set; }
        public string KullaniciAdi { get; set; }
        public string Email { get; set; }
        public string Telefon { get; set; }

        // Rol: "Admin" | "FirmaYetkili" | "Kullanici"
        public string Rol { get; set; }
        public int? FirmaID { get; set; }
        public string FirmaAdi { get; set; }
    }
}


