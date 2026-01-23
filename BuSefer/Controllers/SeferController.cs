using BuSefer;
using BuSefer.Models;
using BuSefer.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BuSefer.Controllers
{
    
    public class SeferController : Controller
    {
        // Entity Framework veritabanı bağlantısı
        BuSeferEntities db = new BuSeferEntities();

        // Aynı şehir adı birden fazla SehirID ile var olabilir (özellikle eski veri/manuel eklemelerde).
        // Arama akışını kırmamak için adı -> tüm olası ID listesine çeviriyoruz.
        private List<int> GetCityIdsByName(string sehirAdi)
        {
            sehirAdi = (sehirAdi ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(sehirAdi)) return new List<int>();

            // SQL'e çevrilebilen basit case-insensitive karşılaştırma
            var lowered = sehirAdi.ToLower();
            return db.Sehirler
                .Where(s => s.Sehir.ToLower() == lowered)
                .Select(s => s.SehirID)
                .Distinct()
                .ToList();
        }

        
        public ActionResult Index(string preset, DateTime? from, DateTime? to, bool showPast = false)
        {
            // Otobüs durumlarını 5 gün kuralına göre güncelle (Bakımda olanlar değişmez)
            if (Session["Rol"] as string == "FirmaYetkili" && Session["FirmaID"] != null)
                OtobusStatusService.RefreshUpcomingStatuses(db, (int)Session["FirmaID"]);
            else
                OtobusStatusService.RefreshUpcomingStatuses(db);

            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: Yetkili mi? (Sadece Admin ve FirmaYetkili)
            var rol = Session["Rol"] as string;
            if (rol != "Admin" && rol != "FirmaYetkili")
            {
                // Normal kullanıcıyı ana sayfaya yönlendir
                if (rol == "Kullanici")
                    return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            // Manuel JOIN ile sefer listesini oluştur
            var seferQuery = from s in db.Sefer
                            join o in db.Otobus on s.OtobusID equals o.OtobusID
                            join f in db.Firma on o.FirmaID equals f.FirmaID
                            join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                            join kalkis in db.Sehirler on s.KalkisYeriID equals kalkis.SehirID
                            join varis in db.Sehirler on s.VarisYeriID equals varis.SehirID
                            join om in db.OtobusModel on o.ModelID equals om.ModelID
                            select new { s, o, f, g, kalkis, varis, om };

            // FirmaYetkili ise sadece kendi firmasının seferlerini göster
            if (rol == "FirmaYetkili")
            {
                var firmaID = (int)Session["FirmaID"];
                seferQuery = seferQuery.Where(x => x.f.FirmaID == firmaID);
            }

            var seferListesi = (from item in seferQuery
                                select new SeferListeViewModel
                                {
                                    SeferID = item.s.SeferID,
                                    FirmaAdi = item.f.FirmaAdi,
                                    GuzergahAdi = item.g.GuzergahAdi,
                                    Plaka = item.o.Plaka,
                                    KalkisSehri = item.kalkis.Sehir,
                                    VarisSehri = item.varis.Sehir,
                                    BaslangicTarihi = item.s.BaslangicTarihi,
                                    KalkisZamani = item.s.KalkisZamani,
                                    KoltukSayisi = item.om.KoltukSayisi,
                                    OtobusDurumu = item.o.OtobusDurumu,
                                    OtobusDurumuMetin = item.o.OtobusDurumu == 1 ? "Aktif" : "Pasif"
                                }).ToList();

            // ------------------------------------------------------------
            // SEFER LİSTELEME KURALLARI (varsayılan: en yakın 25, geçmiş gizli)
            // Sıralama: Kalkış Tarihi + Saat (en yakın en üstte)
            // Filtreler: Bugün/Yarın/Bu Hafta + Tarih aralığı + Geçmişi göster
            // ------------------------------------------------------------
            var now = DateTime.Now;
            Func<SeferListeViewModel, DateTime> kalkisDateTime = x => x.BaslangicTarihi.Date.Add(x.KalkisZamani);

            // Preset -> tarih aralığı
            DateTime? rangeStart = from?.Date;
            DateTime? rangeEndExclusive = to?.Date.AddDays(1);
            if (!string.IsNullOrWhiteSpace(preset))
            {
                var key = preset.Trim().ToLowerInvariant();
                var today = DateTime.Today;
                if (key == "today" || key == "bugun")
                {
                    rangeStart = today;
                    rangeEndExclusive = today.AddDays(1);
                }
                else if (key == "tomorrow" || key == "yarin")
                {
                    rangeStart = today.AddDays(1);
                    rangeEndExclusive = today.AddDays(2);
                }
                else if (key == "week" || key == "buhafta")
                {
                    // Hafta bitişi: Pazar (TR için pratik)
                    var daysUntilSunday = ((int)DayOfWeek.Sunday - (int)today.DayOfWeek + 7) % 7;
                    var endOfWeek = today.AddDays(daysUntilSunday).AddDays(1); // exclusive
                    rangeStart = today;
                    rangeEndExclusive = endOfWeek;
                }
            }

            IEnumerable<SeferListeViewModel> filtered = seferListesi;

            // Tarih aralığı filtresi (varsa)
            if (rangeStart.HasValue)
                filtered = filtered.Where(x => kalkisDateTime(x) >= rangeStart.Value);
            if (rangeEndExclusive.HasValue)
                filtered = filtered.Where(x => kalkisDateTime(x) < rangeEndExclusive.Value);

            // Geçmiş seferler varsayılanda görünmesin (showPast=false ise)
            if (!showPast)
                filtered = filtered.Where(x => kalkisDateTime(x) >= now);

            // Sıralama: en yakın en üst
            filtered = filtered.OrderBy(x => kalkisDateTime(x));

            // Varsayılan gösterim: en yakın 25 (kullanıcı filtre kullansa da listemiz sade kalsın)
            // İstersen bu kuralı filtre varken genişletebiliriz; şimdilik her durumda 25 ile sınırla.
            filtered = filtered.Take(25);

            ViewBag.SeferListesi = filtered.ToList();

            // UI state
            ViewBag.FilterPreset = preset;
            ViewBag.FilterFrom = rangeStart?.ToString("yyyy-MM-dd");
            ViewBag.FilterTo = (rangeEndExclusive.HasValue ? rangeEndExclusive.Value.AddDays(-1) : (DateTime?)null)?.ToString("yyyy-MM-dd");
            ViewBag.ShowPast = showPast;
            
            // Firma listesi (modal için) - Rol bazlı filtreleme
            var firmaListesi = db.Firma.Where(f => f.Sil == true).ToList();
            
            // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasını göster
            if (rol == "FirmaYetkili")
            {
                var firmaID = (int)Session["FirmaID"];
                var kendiFirmasi = firmaListesi.FirstOrDefault(f => f.FirmaID == firmaID);
                if (kendiFirmasi != null)
                {
                    firmaListesi = new List<Firma> { kendiFirmasi };
                }
            }
            
            var firmaDropdownListesi = firmaListesi.Select(f => new SelectListItem
            {
                Value = f.FirmaID.ToString(),
                Text = f.FirmaAdi
            }).ToList();
            ViewBag.FirmaListesi = firmaDropdownListesi;
            
            // Güzergah listesi (modal için)
            var guzergahListesi = db.Guzergah.ToList().Select(g => new SelectListItem
            {
                Value = g.GuzergahID.ToString(),
                Text = g.GuzergahAdi
            }).ToList();
            ViewBag.GuzergahListesi = guzergahListesi;
            
            // Şehir listesi (modal için)
            var sehirListesi = db.Sehirler.ToList().Select(s => new SelectListItem
            {
                Value = s.SehirID.ToString(),
                Text = s.Sehir
            }).ToList();
            ViewBag.SehirListesi = sehirListesi;
            
            return View();
        }
        
        [HttpGet]
        public JsonResult FirmaOtobusleriGetir(int FirmaID)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." }, JsonRequestBehavior.AllowGet);
                }

                // GÜVENLİK KONTROLÜ: Admin veya FirmaYetkili rolü var mı?
                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." }, JsonRequestBehavior.AllowGet);
                }

                // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının otobüslerini görebilir
                if (rol == "FirmaYetkili")
                {
                    var kullaniciFirmaID = (int)Session["FirmaID"];
                    if (FirmaID != kullaniciFirmaID)
                    {
                        return Json(new { success = false, message = "Sadece kendi firmanızın otobüslerini görüntüleyebilirsiniz." }, JsonRequestBehavior.AllowGet);
                    }
                }

                // Otobüs durumlarını güncelle ve SADECE Dinlenmede (3) otobüsleri listele
                OtobusStatusService.RefreshUpcomingStatuses(db, FirmaID);

                var filtreliOtobusler = db.Otobus
                    .Where(o => o.FirmaID == FirmaID && o.OtobusDurumu == OtobusStatusService.Dinlenmede && o.Sil == true)
                    .ToList();
                
                // Manuel join ile OtobusModel bilgilerini alalım
                var otobusler = (from o in filtreliOtobusler
                                join om in db.OtobusModel on o.ModelID equals om.ModelID into modelJoin
                                from model in modelJoin.DefaultIfEmpty()
                                select new
                                {
                                    OtobusID = o.OtobusID,
                                    Plaka = o.Plaka,
                                    ModelAdi = model != null ? model.ModelAdi : "Model Bilgisi Yok",
                                    KoltukSayisi = model != null ? model.KoltukSayisi : 0,
                                    Durum = GetOtobusDurumuText(o.OtobusDurumu)
                                }).ToList();
                
                return Json(new { success = true, data = otobusler }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"FirmaOtobusleriGetir hatası: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                return Json(new { success = false, message = "Hata: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        
        [HttpPost]
        public JsonResult SeferEkle(int FirmaID, int OtobusID, int GuzergahID, DateTime BaslangicTarihi, 
                                   TimeSpan KalkisZamani, int KalkisYeriID, int VarisYeriID, 
                                   byte PeriyotGun, int PeriyotSuresi)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: Admin veya FirmaYetkili rolü var mı?
                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının seferlerini ekleyebilir
                if (rol == "FirmaYetkili")
                {
                    var kullaniciFirmaID = (int)Session["FirmaID"];
                    if (FirmaID != kullaniciFirmaID)
                    {
                        return Json(new { success = false, message = "Sadece kendi firmanıza sefer ekleyebilirsiniz." });
                    }

                    // Otobüs de aynı firmaya ait mi kontrol et
                    var otobus = db.Otobus.FirstOrDefault(o => o.OtobusID == OtobusID);
                    if (otobus != null && otobus.FirmaID != kullaniciFirmaID)
                    {
                        return Json(new { success = false, message = "Sadece kendi firmanızın otobüslerini kullanabilirsiniz." });
                    }
                }

                // BACKEND KURAL: Sefer eklerken sadece Dinlenmede (3) otobüs seçilebilir.
                // Bakımda (2) ise hiçbir şekilde sefer eklenemez.
                OtobusStatusService.RefreshUpcomingStatuses(db, FirmaID);
                var otobusEntity = db.Otobus.FirstOrDefault(o => o.OtobusID == OtobusID && o.Sil == true);
                if (otobusEntity == null)
                    return Json(new { success = false, message = "Otobüs bulunamadı." });
                if (otobusEntity.OtobusDurumu == OtobusStatusService.Bakimda)
                    return Json(new { success = false, message = "Otobüs bakımda olduğu için sefer eklenemez." });
                if (otobusEntity.OtobusDurumu != OtobusStatusService.Dinlenmede)
                    return Json(new { success = false, message = "Bu otobüs seferde olduğu için yeni sefer eklenemez. Sadece dinlenmede olan otobüsler seçilebilir." });

                var olusturulanSeferSayisi = 0;
                var baslangicTarihi = BaslangicTarihi;
                var bitisTarihi = BaslangicTarihi.AddDays(PeriyotSuresi * 7); // Hafta cinsinden
                
                // DÖNÜŞ için ters yön güzergahı garanti et
                // (Yön bağımlı kuralı: İstanbul→Diyarbakır ile Diyarbakır→İstanbul ayrı güzergah olmalı)
                var tersGuzergahID = GetOrCreateReverseGuzergahID(GuzergahID);
                
                // Periyot süresince gidiş-dönüş seferler oluştur
                while (baslangicTarihi <= bitisTarihi)
                {
                    // Gidiş seferi (KalkisYeriID → VarisYeriID)
                    var gidisSefer = new Sefer
                    {
                        GuzergahID = GuzergahID,
                        OtobusID = OtobusID,
                        BaslangicTarihi = baslangicTarihi,
                        KalkisZamani = KalkisZamani,
                        KalkisYeriID = KalkisYeriID,
                        VarisYeriID = VarisYeriID,
                        PeriyotGun = PeriyotGun,
                        PeriyotSuresi = PeriyotSuresi,
                        SeferOlusturulduMu = false
                    };
                    
                    db.Sefer.Add(gidisSefer);
                    olusturulanSeferSayisi++;
                    
                    // Dönüş seferi (VarisYeriID → KalkisYeriID) - Periyot günü sonra
                    var donusTarihi = baslangicTarihi.AddDays(PeriyotGun);
                    if (donusTarihi <= bitisTarihi)
                    {
                        var donusSefer = new Sefer
                        {
                            GuzergahID = tersGuzergahID,
                            OtobusID = OtobusID,
                            BaslangicTarihi = donusTarihi,
                            KalkisZamani = KalkisZamani,
                            KalkisYeriID = VarisYeriID, // Dönüş için ters yön
                            VarisYeriID = KalkisYeriID, // Dönüş için ters yön
                            PeriyotGun = PeriyotGun,
                            PeriyotSuresi = PeriyotSuresi,
                            SeferOlusturulduMu = false
                        };
                        
                        db.Sefer.Add(donusSefer);
                        olusturulanSeferSayisi++;
                    }
                    
                    // Sonraki periyot için tarihi ilerlet (2 periyot günü kadar)
                    baslangicTarihi = baslangicTarihi.AddDays(PeriyotGun * 2);
                }
                
                db.SaveChanges();

                // Sefer oluşturulduktan sonra otobüs durumunu 5 gün kuralına göre yeniden değerlendir
                OtobusStatusService.RefreshUpcomingStatuses(db, FirmaID);
                
                return Json(new { 
                    success = true, 
                    message = $"{olusturulanSeferSayisi} adet gidiş-dönüş sefer başarıyla oluşturuldu." 
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // Mevcut DB kayıtları için: dönüş seferleri yanlış güzergahID ile oluştuysa düzelt
        // Admin/FirmaYetkili kullanabilir (FirmaYetkili sadece kendi firmasının seferleri)
        [HttpPost]
        public JsonResult FixDonusGuzergahlar()
        {
            try
            {
                if (Session["KullaniciID"] == null)
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });

                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });

                IQueryable<Sefer> seferQuery = db.Sefer;
                if (rol == "FirmaYetkili")
                {
                    var firmaID = (int)Session["FirmaID"];
                    seferQuery = seferQuery.Where(s => s.Otobus.FirmaID == firmaID);
                }

                var seferler = seferQuery
                    .Include("Guzergah")
                    .Include("Guzergah.GuzergahSehirleri")
                    .ToList();

                int updated = 0;
                foreach (var sefer in seferler)
                {
                    var guzSehirleri = sefer.Guzergah.GuzergahSehirleri.OrderBy(gs => gs.SiraNo).ToList();
                    var kIndex = guzSehirleri.FindIndex(gs => gs.SehirID == sefer.KalkisYeriID);
                    var vIndex = guzSehirleri.FindIndex(gs => gs.SehirID == sefer.VarisYeriID);

                    // Eğer aynı güzergah üzerinde ters yönde kalıyorsa, ters güzergaha geçir
                    if (kIndex != -1 && vIndex != -1 && kIndex > vIndex)
                    {
                        var tersId = GetOrCreateReverseGuzergahID(sefer.GuzergahID);
                        if (tersId != sefer.GuzergahID)
                        {
                            sefer.GuzergahID = tersId;
                            updated++;
                        }
                    }
                }

                if (updated > 0)
                    db.SaveChanges();

                return Json(new { success = true, message = $"Düzeltme tamamlandı. Güncellenen sefer sayısı: {updated}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // Ters güzergahı bulur; yoksa aynı şehir listesini ters sırayla yeni güzergah olarak oluşturur.
        // İsim kilitli kuralı: yeni güzergah adı otomatik "{son} → {ilk}" olarak üretilir.
        private int GetOrCreateReverseGuzergahID(int guzergahID)
        {
            var g = db.Guzergah.Find(guzergahID);
            if (g == null) return guzergahID;

            var sehirler = db.GuzergahSehirleri
                .Where(gs => gs.GuzergahID == guzergahID)
                .OrderBy(gs => gs.SiraNo)
                .Select(gs => gs.SehirID)
                .ToList();

            if (sehirler.Count < 2) return guzergahID;

            // isim: son → ilk
            var ilkSehirAdi = db.Sehirler.Find(sehirler.First()) != null ? db.Sehirler.Find(sehirler.First()).Sehir : null;
            var sonSehirAdi = db.Sehirler.Find(sehirler.Last()) != null ? db.Sehirler.Find(sehirler.Last()).Sehir : null;
            var tersAd = ((sonSehirAdi ?? "Varış") + " → " + (ilkSehirAdi ?? "Kalkış")).Trim();

            // beklenen ters durak sırası
            var reversed = sehirler.AsEnumerable().Reverse().ToList();

            // aynı isimli ters güzergah var mı?
            var existing = db.Guzergah.FirstOrDefault(x => x.GuzergahAdi == tersAd);
            if (existing != null)
            {
                // VARSA BİLE: şehir listesi doğru mu kontrol et (bazı durumlarda isim var ama duraklar eksik/yanlış olabilir)
                var mevcutSirasi = db.GuzergahSehirleri
                    .Where(gs => gs.GuzergahID == existing.GuzergahID)
                    .OrderBy(gs => gs.SiraNo)
                    .Select(gs => gs.SehirID)
                    .ToList();

                if (!SequenceEqual(mevcutSirasi, reversed))
                {
                    // isim kilitli, ama duraklar düzeltilebilir: ters güzergahın duraklarını beklenen sıraya getir
                    ReplaceGuzergahSehirleri(existing.GuzergahID, reversed);
                }

                return existing.GuzergahID;
            }

            using (var tx = db.Database.BeginTransaction())
            {
                var yeni = new Guzergah { GuzergahAdi = tersAd };
                db.Guzergah.Add(yeni);
                db.SaveChanges();

                // ters sırayla durakları ekle
                for (int i = 0; i < reversed.Count; i++)
                {
                    db.GuzergahSehirleri.Add(new GuzergahSehirleri
                    {
                        GuzergahID = yeni.GuzergahID,
                        SehirID = reversed[i],
                        SiraNo = i + 1
                    });
                }

                db.SaveChanges();
                tx.Commit();
                return yeni.GuzergahID;
            }
        }

        private static bool SequenceEqual(List<int> a, List<int> b)
        {
            if (a == null || b == null) return false;
            if (a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }

        // Var olan güzergahın duraklarını tamamen verilen sıraya göre yeniden yazar (SiraNo=1..N)
        private void ReplaceGuzergahSehirleri(int guzergahId, List<int> sehirSirasi)
        {
            using (var tx = db.Database.BeginTransaction())
            {
                var eski = db.GuzergahSehirleri.Where(gs => gs.GuzergahID == guzergahId).ToList();
                db.GuzergahSehirleri.RemoveRange(eski);
                db.SaveChanges();

                for (int i = 0; i < sehirSirasi.Count; i++)
                {
                    db.GuzergahSehirleri.Add(new GuzergahSehirleri
                    {
                        GuzergahID = guzergahId,
                        SehirID = sehirSirasi[i],
                        SiraNo = i + 1
                    });
                }

                db.SaveChanges();
                tx.Commit();
            }
        }
        
        [HttpPost]
        public JsonResult SeferGuncelle(int SeferID, int GuzergahID, int OtobusID, DateTime BaslangicTarihi, 
                                       TimeSpan KalkisZamani, int KalkisYeriID, int VarisYeriID,
                                       byte PeriyotGun, int PeriyotSuresi)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: Admin veya FirmaYetkili rolü var mı?
                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                var sefer = db.Sefer.Find(SeferID);
                if (sefer != null)
                {
                    // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının seferlerini düzenleyebilir
                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        var seferOtobusu = db.Otobus.FirstOrDefault(o => o.OtobusID == sefer.OtobusID);
                        if (seferOtobusu != null && seferOtobusu.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın seferlerini düzenleyebilirsiniz." });
                        }

                        // Yeni otobüs de aynı firmada mı kontrol et
                        var yeniOtobus = db.Otobus.FirstOrDefault(o => o.OtobusID == OtobusID);
                        if (yeniOtobus != null && yeniOtobus.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Seferi başka firmaya transfer edemezsiniz." });
                        }
                    }

                    sefer.GuzergahID = GuzergahID;
                    sefer.OtobusID = OtobusID;
                    sefer.BaslangicTarihi = BaslangicTarihi;
                    sefer.KalkisZamani = KalkisZamani;
                    sefer.KalkisYeriID = KalkisYeriID;
                    sefer.VarisYeriID = VarisYeriID;
                    sefer.PeriyotGun = PeriyotGun;
                    sefer.PeriyotSuresi = PeriyotSuresi;

                    // YÖN KONTROLÜ: Seçilen güzergah bu kalkış/varış ile ters kalıyorsa, otomatik ters güzergaha geçir
                    var siralar = db.GuzergahSehirleri.Where(gs => gs.GuzergahID == GuzergahID).ToList();
                    var k = siralar.FirstOrDefault(x => x.SehirID == KalkisYeriID);
                    var v = siralar.FirstOrDefault(x => x.SehirID == VarisYeriID);
                    if (k != null && v != null && k.SiraNo > v.SiraNo)
                    {
                        sefer.GuzergahID = GetOrCreateReverseGuzergahID(GuzergahID);
                    }
                    
                    db.SaveChanges();
                    return Json(new { success = true, message = "Sefer başarıyla güncellendi." });
                }
                
                return Json(new { success = false, message = "Sefer bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
        
        [HttpPost]
        public JsonResult SeferSil(int SeferID)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: Admin veya FirmaYetkili rolü var mı?
                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                var sefer = db.Sefer.Find(SeferID);
                if (sefer != null)
                {
                    // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının seferlerini silebilir
                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        var seferOtobusu = db.Otobus.FirstOrDefault(o => o.OtobusID == sefer.OtobusID);
                        if (seferOtobusu != null && seferOtobusu.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın seferlerini silebilirsiniz." });
                        }
                    }

                    db.Sefer.Remove(sefer);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Sefer başarıyla silindi." });
                }
                
                return Json(new { success = false, message = "Sefer bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
        
        [HttpGet]
        public JsonResult SeferDetay(int SeferID)
        {
            try
            {
                var sefer = db.Sefer.Find(SeferID);
                
                if (sefer != null)
                {
                    var seferDetay = new
                    {
                        SeferID = sefer.SeferID,
                        GuzergahID = sefer.GuzergahID,
                        OtobusID = sefer.OtobusID,
                        KalkisYeriID = sefer.KalkisYeriID,
                        VarisYeriID = sefer.VarisYeriID,
                        BaslangicTarihi = sefer.BaslangicTarihi.ToString("dd.MM.yyyy"),
                        KalkisZamani = sefer.KalkisZamani.ToString(@"hh\:mm"),
                        PeriyotGun = sefer.PeriyotGun,
                        PeriyotSuresi = sefer.PeriyotSuresi,
                        SeferOlusturulduMu = sefer.SeferOlusturulduMu,
                        // İlişkili veriler
                        GuzergahAdi = sefer.Guzergah?.GuzergahAdi,
                        Plaka = sefer.Otobus?.Plaka,
                        KoltukSayisi = sefer.Otobus?.OtobusModel.KoltukSayisi,
                        OtobusDurumuMetin = GetOtobusDurumuText(sefer.Otobus?.OtobusDurumu ?? 0),
                        FirmaAdi = sefer.Otobus?.Firma?.FirmaAdi
                    };
                    
                    return Json(new { success = true, data = seferDetay }, JsonRequestBehavior.AllowGet);
                }
                
                return Json(new { success = false, message = "Sefer bulunamadı." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        
        [HttpGet]
        public JsonResult OtobusDurumuKontrol(int OtobusID)
        {
            try
            {
                var otobus = db.Otobus.Find(OtobusID);
                if (otobus != null)
                {
                    return Json(new { 
                        success = true, 
                        durum = otobus.OtobusDurumu,
                        durumText = GetOtobusDurumuText(otobus.OtobusDurumu)
                    }, JsonRequestBehavior.AllowGet);
                }
                
                return Json(new { success = false, message = "Otobüs bulunamadı." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        
        private string GetOtobusDurumuText(byte durum)
        {
            switch (durum)
            {
                case 1: return "Seferde";
                case 2: return "Bakımda";
                case 3: return "Dinlenmede";
                default: return "Bilinmiyor";
            }
        }

        

        // Burda  sabit fiyat yapıyoruz
        private decimal GetSeferFiyati(string kalkisYeri, string varisYeri)
        {
            // Şehir isimlerini küçük harfe çevir ve boşlukları temizle
            string kalkis = kalkisYeri.ToLower().Trim();
            string varis = varisYeri.ToLower().Trim();

            // Samsun ↔ Diyarbakır: 1200₺
            if ((kalkis == "samsun" && varis == "diyarbakır") || 
                (kalkis == "diyarbakır" && varis == "samsun"))
            {
                return 1200;
            }

            // İstanbul ↔ Diyarbakır: 1800₺
            if ((kalkis == "istanbul" && varis == "diyarbakır") || 
                (kalkis == "diyarbakır" && varis == "istanbul"))
            {
                return 1800;
            }

            // Diğer rotalar için varsayılan fiyat
            return 1000;
        }

        // Sefer  Arama - GÜZERGAH SİSTEMİ İLE GÜNCELLENDİ
        [HttpGet]
        public ActionResult Arama(string Nereden, string Nereye, DateTime Tarih)
        {
            // Debug log
            Nereden = (Nereden ?? string.Empty).Trim();
            Nereye = (Nereye ?? string.Empty).Trim();
            System.Diagnostics.Debug.WriteLine($"Arama çağrıldı: {Nereden} → {Nereye} ({Tarih})");

            // Arama sırasında otobüs durumlarını güncel tut (Bakımda olan seferler listelenmesin)
            OtobusStatusService.RefreshUpcomingStatuses(db);
            
            var kalkisIds = GetCityIdsByName(Nereden);
            var varisIds = GetCityIdsByName(Nereye);

            System.Diagnostics.Debug.WriteLine($"Kalkış şehir ID adayları: {(kalkisIds.Any() ? string.Join(",", kalkisIds) : "Yok")}");
            System.Diagnostics.Debug.WriteLine($"Varış şehir ID adayları: {(varisIds.Any() ? string.Join(",", varisIds) : "Yok")}");

            if (!kalkisIds.Any() || !varisIds.Any())
            {
                TempData["Mesaj"] = "Şehir bulunamadı.";
                return RedirectToAction("Index", "Anasayfa");
            }

            // Debug log
            System.Diagnostics.Debug.WriteLine($"Kalkış ID sayısı: {kalkisIds.Count}, Varış ID sayısı: {varisIds.Count}");

            // GÜZERGAH SİSTEMİ İLE SEFER ARAMA
            System.Diagnostics.Debug.WriteLine("Güzergah sistemi ile sefer araması yapılıyor...");
            
            // 1. Önce direkt sefer araması (mevcut sistem)
            var direktSeferler = db.Sefer
                .Include("Otobus")
                .Where(s =>
                    kalkisIds.Contains(s.KalkisYeriID) &&
                    varisIds.Contains(s.VarisYeriID) &&
                    DbFunctions.TruncateTime(s.BaslangicTarihi) == Tarih.Date &&
                    (s.Otobus.Sil == true) &&
                    (s.Otobus.OtobusDurumu != OtobusStatusService.Bakimda))
                .ToList();

            // 2. Güzergah sistemi ile ara durak seferleri arama
            var guzergahSeferleri = new List<Sefer>();
            
            // Tüm seferleri al ve güzergahlarını kontrol et
            var tumSeferler = db.Sefer
                .Include("Otobus")
                .Include("Guzergah")
                .Include("Guzergah.GuzergahSehirleri")
                .Include("Guzergah.GuzergahSehirleri.Sehirler")
                .Where(s => 
                    DbFunctions.TruncateTime(s.BaslangicTarihi) == Tarih.Date &&
                    (s.Otobus.Sil == true) &&
                    (s.Otobus.OtobusDurumu != OtobusStatusService.Bakimda))
                .ToList();

            foreach (var sefer in tumSeferler)
            {
                // Bu seferin güzergahında kalkış ve varış şehirleri var mı?
                var guzergahSehirleri = sefer.Guzergah.GuzergahSehirleri
                    .OrderBy(gs => gs.SiraNo)
                    .ToList();

                var kalkisIndex = guzergahSehirleri.FindIndex(gs => kalkisIds.Contains(gs.SehirID));
                var varisIndex = guzergahSehirleri.FindIndex(gs => varisIds.Contains(gs.SehirID));

                // Kalkış şehri varış şehrinden önce geliyorsa bu sefer uygun
                if (kalkisIndex != -1 && varisIndex != -1 && kalkisIndex < varisIndex)
                {
                    guzergahSeferleri.Add(sefer);
                }
            }

            // 3. Direkt seferler ve güzergah seferlerini birleştir (tekrar edenleri çıkar)
            var tumUygunSeferler = direktSeferler.Union(guzergahSeferleri, new SeferComparer()).ToList();
            
            System.Diagnostics.Debug.WriteLine($"Bulunan toplam sefer sayısı: {tumUygunSeferler.Count}");
            System.Diagnostics.Debug.WriteLine($"Direkt sefer sayısı: {direktSeferler.Count}");
            System.Diagnostics.Debug.WriteLine($"Güzergah sefer sayısı: {guzergahSeferleri.Count}");

            // Seferler listesinin boş olup olmadığını kontrol et
            if (!tumUygunSeferler.Any())
            {
                TempData["Mesaj"] = "Bu tarihte uygun sefer bulunamadı.";
                return RedirectToAction("Index", "Anasayfa");
            }

            // ViewModel'e dönüştür (FİYAT: güzergah üzerindeki komşu segmentlerden anlık hesaplanır)
            var seferViewModelList = new List<SeferViewModel>();
            int fiyatEksikSeferSayisi = 0;
            string ilkEksikSegmentMesaji = null;

            foreach (var s in tumUygunSeferler)
            {
                // Bu seferin güzergahında gerçekten geçen kalkış/varış ID'lerini seç
                var guzergahSirasi = db.GuzergahSehirleri
                    .Where(gs => gs.GuzergahID == s.GuzergahID)
                    .OrderBy(gs => gs.SiraNo)
                    .Select(gs => gs.SehirID)
                    .ToList();

                var basId = guzergahSirasi.FirstOrDefault(id => kalkisIds.Contains(id));
                var varId = guzergahSirasi.FirstOrDefault(id => varisIds.Contains(id));
                if (basId == 0 || varId == 0) continue;

                decimal toplamFiyat;
                string hata;
                if (!TryCalculateRoutePrice(s.GuzergahID, basId, varId, DateTime.Now, out toplamFiyat, out hata))
                {
                    fiyatEksikSeferSayisi++;
                    if (ilkEksikSegmentMesaji == null) ilkEksikSegmentMesaji = hata;
                    continue;
                }

                seferViewModelList.Add(new SeferViewModel
                {
                    SeferID = s.SeferID,
                    GuzergahID = s.GuzergahID,
                    BaslangicSehirID = basId,
                    VarisSehirID = varId,
                    FirmaAdi = s.Otobus.Firma.FirmaAdi,
                    KalkisYeri = Nereden,
                    VarisYeri = Nereye,
                    KalkisSaati = s.KalkisZamani.ToString(@"hh\:mm"),
                    Tarih = Tarih.ToString("dd.MM.yyyy"),
                    OtobusPlaka = s.Otobus.Plaka,
                    Saat = s.BaslangicTarihi,
                    Fiyat = toplamFiyat
                });
            }

            if (!seferViewModelList.Any())
            {
                TempData["Mesaj"] = "Seçilen güzergah için fiyat tanımı eksik. " + (ilkEksikSegmentMesaji ?? "");
                return RedirectToAction("Index", "Anasayfa");
            }

            if (fiyatEksikSeferSayisi > 0)
            {
                TempData["Mesaj"] = $"{fiyatEksikSeferSayisi} sefer, segment fiyatı eksik olduğu için listelenmedi.";
            }

            TempData["SeferListesi"] = seferViewModelList;
            return RedirectToAction("OtobusSecme", "Anasayfa");
        }

        // ==========================================
        // FİYAT HESAPLAMA (KOMŞU ŞEHİR SEGMENT TOPLAMI)
        // ==========================================
        // - SehirFiyat tablosunda sadece komşu (tek segment) şehir çiftleri saklanır
        // - Gidiş/dönüş için tek kayıt kullanılır (ters yön aynı kaydı kullanır)
        // - Toplam fiyat runtime hesaplanır, DB'ye yazılmaz
        private bool TryCalculateRoutePrice(int guzergahID, int baslangicSehirID, int varisSehirID, DateTime atTime, out decimal toplamFiyat, out string hata)
        {
            toplamFiyat = 0;
            hata = null;

            try
            {
                var guzergahSehirleri = db.GuzergahSehirleri
                    .Where(gs => gs.GuzergahID == guzergahID)
                    .OrderBy(gs => gs.SiraNo)
                    .Select(gs => gs.SehirID)
                    .ToList();

                if (guzergahSehirleri.Count < 2)
                {
                    hata = "Güzergah durakları tanımlı değil.";
                    return false;
                }

                var basIndex = guzergahSehirleri.FindIndex(id => id == baslangicSehirID);
                var varIndex = guzergahSehirleri.FindIndex(id => id == varisSehirID);
                if (basIndex == -1 || varIndex == -1)
                {
                    hata = "Seçilen şehirler bu güzergah üzerinde bulunamadı.";
                    return false;
                }

                // Segment listesi (komşu şehir çiftleri)
                int step = basIndex < varIndex ? 1 : -1;
                var segmentPairs = new List<Tuple<int, int>>();
                for (int i = basIndex; i != varIndex; i += step)
                {
                    int a = guzergahSehirleri[i];
                    int b = guzergahSehirleri[i + step];
                    segmentPairs.Add(Tuple.Create(a, b));
                }

                var involvedSet = new HashSet<int>();
                foreach (var p in segmentPairs)
                {
                    involvedSet.Add(p.Item1);
                    involvedSet.Add(p.Item2);
                }
                var involved = involvedSet.ToList();

                var fiyatKayitlari = db.SehirFiyat
                    .Where(sf => involved.Contains(sf.BaslangicSehirID) && involved.Contains(sf.VarisSehirID)
                                 && sf.BaslangicTarihi <= atTime && sf.BitisTarihi >= atTime)
                    .ToList();

                // Unordered key => fiyat (tek kayıt kuralı)
                var fiyatMap = new Dictionary<string, decimal>();
                foreach (var sf in fiyatKayitlari)
                {
                    int min = Math.Min(sf.BaslangicSehirID, sf.VarisSehirID);
                    int max = Math.Max(sf.BaslangicSehirID, sf.VarisSehirID);
                    var key = $"{min}-{max}";
                    if (!fiyatMap.ContainsKey(key))
                        fiyatMap[key] = sf.Fiyat;
                }

                foreach (var p in segmentPairs)
                {
                    var a = p.Item1;
                    var b = p.Item2;
                    int min = Math.Min(a, b);
                    int max = Math.Max(a, b);
                    var key = $"{min}-{max}";
                    decimal segFiyat;
                    if (!fiyatMap.TryGetValue(key, out segFiyat))
                    {
                        // FALLBACK: Aynı şehir adı farklı SehirID ile var olabilir.
                        // Bu yüzden fiyatı şehir isimlerinden (iki yönlü) aramayı dene.
                        if (!TryGetSegmentPriceByCityNames(a, b, atTime, out segFiyat))
                        {
                            var aEntity = db.Sehirler.Find(a);
                            var bEntity = db.Sehirler.Find(b);
                            var aName = (aEntity != null ? aEntity.Sehir : a.ToString());
                            var bName = (bEntity != null ? bEntity.Sehir : b.ToString());
                            hata = $"Eksik segment fiyatı: {aName} ↔ {bName}";
                            return false;
                        }
                    }
                    toplamFiyat += segFiyat;
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Fiyat hesaplama hatası: {ex.Message}");
                hata = "Fiyat hesaplama hatası.";
                toplamFiyat = 0;
                return false;
            }
        }

        // Segment fiyatı ararken, SehirID uyuşmazlıklarını tolere etmek için isim bazlı (iki yönlü) arama.
        private bool TryGetSegmentPriceByCityNames(int sehirAId, int sehirBId, DateTime atTime, out decimal fiyat)
        {
            fiyat = 0;
            try
            {
                var a = db.Sehirler.Find(sehirAId);
                var b = db.Sehirler.Find(sehirBId);
                if (a == null || b == null) return false;

                var aLower = (a.Sehir ?? "").Trim().ToLower();
                var bLower = (b.Sehir ?? "").Trim().ToLower();
                if (string.IsNullOrWhiteSpace(aLower) || string.IsNullOrWhiteSpace(bLower)) return false;

                var rec = db.SehirFiyat.FirstOrDefault(sf =>
                    sf.BaslangicTarihi <= atTime && sf.BitisTarihi >= atTime &&
                    (
                        (sf.Sehirler.Sehir.ToLower() == aLower && sf.Sehirler1.Sehir.ToLower() == bLower) ||
                        (sf.Sehirler.Sehir.ToLower() == bLower && sf.Sehirler1.Sehir.ToLower() == aLower)
                    ));

                if (rec == null) return false;
                fiyat = rec.Fiyat;
                return true;
            }
            catch
            {
                return false;
            }
        }

        // GÜZERGAH BAZLI FİYAT HESAPLAMA
        private decimal GetSeferFiyatiGuzergah(string kalkisYeri, string varisYeri, int guzergahID)
        {
            try
            {
                // Yeni politika: güzergah üzerindeki segmentlerden runtime hesapla
                var kalkisSehir = db.Sehirler.FirstOrDefault(s => s.Sehir == kalkisYeri);
                var varisSehir = db.Sehirler.FirstOrDefault(s => s.Sehir == varisYeri);

                if (kalkisSehir != null && varisSehir != null)
                {
                    decimal toplam;
                    string ignoredHata;
                    if (TryCalculateRoutePrice(guzergahID, kalkisSehir.SehirID, varisSehir.SehirID, DateTime.Now, out toplam, out ignoredHata))
                    {
                        return toplam;
                    }
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Fiyat hesaplama hatası: {ex.Message}");
            }

            // Hata durumunda varsayılan fiyat
            return GetSeferFiyati(kalkisYeri, varisYeri);
        }

        // SEFER KARŞILAŞTIRICI (Union için)
        private class SeferComparer : IEqualityComparer<Sefer>
        {
            public bool Equals(Sefer x, Sefer y)
            {
                if (ReferenceEquals(x, y)) return true;
                if (ReferenceEquals(x, null)) return false;
                if (ReferenceEquals(y, null)) return false;
                return x.SeferID == y.SeferID;
            }

            public int GetHashCode(Sefer obj)
            {
                return obj.SeferID.GetHashCode();
            }
        }





    }
    }
