namespace BuSefer.Infrastructure
{
    // FirmaPersonel.YetkiTipi değerleri
    public static class YetkiTipleri
    {
        public const byte Yonetici = 1; // Firma paneline tam erişim
        public const byte Calisan = 2;  // Sadece kendi bilgileri
        public const byte Surucu = 3;   // Sadece kendi bilgileri + kendi otobüsü
        public const byte Yazihane = 4; // Sefer operasyonu: otobüs/şoför değişimi, bilet aktarma/satış

        public static bool Gecerli(byte yetkiTipi)
        {
            return yetkiTipi >= Yonetici && yetkiTipi <= Yazihane;
        }

        public static string Aciklama(byte yetkiTipi)
        {
            switch (yetkiTipi)
            {
                case Yonetici: return "Yönetici";
                case Calisan: return "Çalışan";
                case Surucu: return "Sürücü";
                case Yazihane: return "Yazıhane";
                default: return "Bilinmiyor";
            }
        }
    }
}
