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

        // 5 gün kuralı ile otomatik durum güncelleme (Bakımda olanlar asla değişmez)
        public static void RefreshUpcomingStatuses(BuSeferEntities db, int? firmaId = null, DateTime? now = null)
        {
            if (db == null) return;

            var today = (now ?? DateTime.Now).Date;
            var end = today.AddDays(5);

            var otobusQuery = db.Otobus.Where(o => o.Sil == true && o.OtobusDurumu != Bakimda);
            if (firmaId.HasValue)
                otobusQuery = otobusQuery.Where(o => o.FirmaID == firmaId.Value);

            var otobusler = otobusQuery.ToList();
            if (!otobusler.Any()) return;

            var otobusIds = otobusler.Select(o => o.OtobusID).ToList();

            var upcomingIds = db.Sefer
                .Where(s =>
                    otobusIds.Contains(s.OtobusID) &&
                    DbFunctions.TruncateTime(s.BaslangicTarihi) >= today &&
                    DbFunctions.TruncateTime(s.BaslangicTarihi) <= end)
                .Select(s => s.OtobusID)
                .Distinct()
                .ToList();

            var upcomingSet = new HashSet<int>(upcomingIds);
            var changed = false;

            foreach (var o in otobusler)
            {
                var desired = upcomingSet.Contains(o.OtobusID) ? Seferde : Dinlenmede;
                if (o.OtobusDurumu != desired)
                {
                    o.OtobusDurumu = desired;
                    changed = true;
                }
            }

            if (changed)
                db.SaveChanges();
        }
    }
}


