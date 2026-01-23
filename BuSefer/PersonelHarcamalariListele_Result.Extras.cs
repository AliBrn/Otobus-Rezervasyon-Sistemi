using System;

namespace BuSefer
{
    // EDMX/SP complex type'larını LINQ ile map'lediğimiz için ek alanları partial ile genişletiyoruz.
    // Böylece EDMX regenerate olsa bile bu dosya kalır.
    public partial class PersonelHarcamalariListele_Result
    {
        public int? OtobusID { get; set; }
        public string OtobusPlaka { get; set; }
        public DateTime Tarih { get; set; }
    }
}


