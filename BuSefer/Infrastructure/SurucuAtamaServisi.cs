using System.Collections.Generic;
using System.Linq;

namespace BuSefer.Infrastructure
{
    // Otobüs - şoför ataması kuralları (tek yerde):
    // - Atanan kişi otobüsle aynı firmada, aktif ve Sürücü (YetkiTipi = 3) olmalı
    // - Bir şoför aynı anda sadece bir otobüse kayıtlı olabilir (bir otobüs = bir şoför)
    public static class SurucuAtamaServisi
    {
        // Hata varsa mesajını, yoksa null döner
        public static string SurucuDogrula(BuSeferEntities db, int surucuId, int firmaId)
        {
            var surucu = db.FirmaPersonel.FirstOrDefault(fp => fp.PersonelID == surucuId);
            if (surucu == null)
                return "Seçilen şoför bulunamadı.";
            if (surucu.FirmaID != firmaId)
                return "Seçilen şoför bu otobüsün firmasında çalışmıyor.";
            if (!surucu.AktifMi)
                return "Seçilen şoför aktif değil.";
            if (surucu.YetkiTipi != YetkiTipleri.Surucu)
                return "Seçilen personel Sürücü değil. Sadece Sürücü yetkisindeki personel otobüse atanabilir.";
            return null;
        }

        // Şoförü otobüse atar. Şoför başka bir otobüse kayıtlıysa oradan alır.
        // Kullanıcıya gösterilecek bilgi mesajlarını döner (örn. "X şoförü Y otobüsünden alındı").
        // Şoför başka otobüsten alınıyorsa ara kayıt yapar; çağıran transaction açmalı ve sonunda kaydetmeli.
        public static List<string> Ata(BuSeferEntities db, Otobus otobus, int? surucuId)
        {
            var notlar = new List<string>();
            int? yeniSurucu = (surucuId.HasValue && surucuId.Value > 0) ? surucuId : null;

            if (yeniSurucu.HasValue)
            {
                var digerOtobusler = db.Otobus
                    .Where(o => o.SurucuID == yeniSurucu.Value && o.OtobusID != otobus.OtobusID)
                    .ToList();

                var surucuAd = (from fp in db.FirmaPersonel
                                join k in db.Kullanici on fp.KullaniciID equals k.KullaniciID
                                where fp.PersonelID == yeniSurucu.Value
                                select k.Ad + " " + k.Soyad).FirstOrDefault() ?? "Şoför";
                foreach (var eski in digerOtobusler)
                {
                    eski.SurucuID = null;
                    notlar.Add(surucuAd + " artık " + otobus.Plaka + " otobüsünün şoförü. "
                               + "Önceki otobüsü " + eski.Plaka + " şu an şoförsüz; ona yeni bir şoför atamayı unutmayın.");
                }

                // DB'de "bir şoför = bir otobüs" tekil indeksi var (UX_Otobus_SurucuID).
                // Eski otobüsten çıkarma, yeni otobüse atamadan ÖNCE yazılmalı; çağıran işlemi transaction içinde yapar.
                if (digerOtobusler.Any())
                    db.SaveChanges();
            }

            // Otobüsün önceki şoförü varsa otobüssüz kalır (bir otobüs = bir şoför)
            if (otobus.SurucuID.HasValue && otobus.SurucuID != yeniSurucu)
            {
                var oncekiId = otobus.SurucuID.Value;
                var oncekiAd = (from fp in db.FirmaPersonel
                                join k in db.Kullanici on fp.KullaniciID equals k.KullaniciID
                                where fp.PersonelID == oncekiId
                                select k.Ad + " " + k.Soyad).FirstOrDefault();
                notlar.Add((oncekiAd ?? "Önceki şoför") + " artık " + otobus.Plaka + " otobüsünde değil; şu an otobüssüz.");
            }

            otobus.SurucuID = yeniSurucu;
            return notlar;
        }

        // Personel pasif yapıldığında veya artık Sürücü değilse kayıtlı olduğu otobüslerden çıkarılır.
        // SaveChanges çağırmaz; çağıran kaydeder. Şoförü alınan otobüslerin plakalarını döner.
        public static List<string> OtobuslerdenCikar(BuSeferEntities db, int personelId)
        {
            var otobusler = db.Otobus.Where(o => o.SurucuID == personelId).ToList();
            foreach (var o in otobusler)
                o.SurucuID = null;
            return otobusler.Select(o => o.Plaka).ToList();
        }
    }
}
