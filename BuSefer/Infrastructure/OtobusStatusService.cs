using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace BuSefer.Infrastructure
{
    public static class OtobusStatusService
    {
        public const byte Seferde = 1;
        public const byte Bakimda = 2;
        public const byte Dinlenmede = 3;

        // Gerçek zamanlı durum: kalkış saati gelmiş ve henüz varmamış aktif seferi olan otobüs "Seferde",
        // diğerleri "Dinlenmede". Bakımdaki otobüse dokunulmaz.
        public static void RefreshUpcomingStatuses(BuSeferEntities db, int? firmaId = null, DateTime? now = null)
        {
            if (db == null) return;
            var simdi = now ?? DateTime.Now;
            var otobusler = AnlikDurumlar(db, firmaId, simdi);
            if (!otobusler.Any()) return;

            var kayitlar = db.Otobus.Where(o => o.Sil == true && o.OtobusDurumu != Bakimda && (!firmaId.HasValue || o.FirmaID == firmaId.Value)).ToList();
            var changed = false;
            foreach (var o in kayitlar)
            {
                var desired = otobusler.ContainsKey(o.OtobusID) ? Seferde : Dinlenmede;
                if (o.OtobusDurumu != desired) { o.OtobusDurumu = desired; changed = true; }
            }
            if (changed) db.SaveChanges();
        }

        // Şu an yolda olan seferler: OtobusID -> SeferID
        public static Dictionary<int, int> AnlikDurumlar(BuSeferEntities db, int? firmaId, DateTime simdi)
        {
            var dun = simdi.Date.AddDays(-4);
            var bugun = simdi.Date;
            var adaylar = (from s in db.Sefer
                           join o in db.Otobus on s.OtobusID equals o.OtobusID
                           join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                           where s.Durum == SeferDurumlari.Aktif && s.BaslangicTarihi >= dun && s.BaslangicTarihi <= bugun
                                 && (!firmaId.HasValue || o.FirmaID == firmaId.Value)
                           select new { s, g.SureSaat }).ToList();
            var sonuc = new Dictionary<int, int>();
            foreach (var a in adaylar)
            {
                var kalkis = SeferPlanlayici.KalkisZamani(a.s);
                var varis = SeferPlanlayici.VarisZamani(a.s, a.SureSaat);
                if (kalkis <= simdi && simdi < varis) sonuc[a.s.OtobusID] = a.s.SeferID;
            }
            return sonuc;
        }
    }
}


