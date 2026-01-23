using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using BuSefer.Models;
using System.Globalization;

namespace BuSefer.Controllers
{
    /*
     * ===========================================
     * GÜZERGAH CONTROLLER - GÜZERGAH YÖNETİMİ
     * ===========================================
     * 
     * Bu controller güzergah (rota) yönetimi için kullanılır:
     * 
     * 1. GÜZERGAH LİSTELEME:
     *    - Index(): GuzergahBilgi() stored procedure ile güzergah listesi
     * 
     * 2. ŞEHİR SIRASI:
     *    - GuzergahSehirSirasi(): AJAX ile güzergahtaki şehir sırasını getirme
     *    - Stored procedure kullanımı, JSON response döndürme
     */
    public class GuzergahController : Controller
    {
        // Entity Framework veritabanı bağlantısı
        BuSeferEntities db = new BuSeferEntities();

        private bool IsAuthorizedAdminOrFirmaYetkili()
        {
            if (Session["KullaniciID"] == null) return false;
            var rol = Session["Rol"] as string;
            return rol == "Admin" || rol == "FirmaYetkili";
        }
        
        // GET: Guzergah - Güzergah listesi (Stored Procedure kullanır)
        public ActionResult Index()
        {
            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: Admin veya FirmaYetkili rolü var mı?
            var rol = Session["Rol"] as string;
            if (rol != "Admin" && rol != "FirmaYetkili")
            {
                // Diğer rolleri kendi panellerine yönlendir
                if (rol == "Kullanici")
                    return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            var guzergahlar = db.Guzergah
                .Select(g => new GuzergahListItemViewModel
                {
                    GuzergahID = g.GuzergahID,
                    GuzergahAdi = g.GuzergahAdi,
                    MesafeKm = g.MesafeKm,
                    SureSaat = g.SureSaat,
                    AktifMi = g.AktifMi,
                    DurakSayisi = g.GuzergahSehirleri.Count(),
                    MinFiyat = 0,
                    MaxFiyat = 0
                })
                .OrderBy(x => x.GuzergahAdi)
                .ToList();

            // Fiyat aralığı: min = en ucuz komşu segment, max = ilk→son toplam segment
            // Durak yoksa (2'den az) => 0 / 0
            var guzergahIds = guzergahlar.Select(x => x.GuzergahID).ToList();
            var sehirRows = db.GuzergahSehirleri
                .Where(gs => guzergahIds.Contains(gs.GuzergahID))
                .OrderBy(gs => gs.GuzergahID)
                .ThenBy(gs => gs.SiraNo)
                .Select(gs => new { gs.GuzergahID, gs.SehirID })
                .ToList();

            var groups = sehirRows.GroupBy(x => x.GuzergahID).ToDictionary(g => g.Key, g => g.Select(x => x.SehirID).ToList());
            var now = DateTime.Now;
            foreach (var item in guzergahlar)
            {
                List<int> ordered;
                if (!groups.TryGetValue(item.GuzergahID, out ordered) || ordered == null || ordered.Count < 2)
                {
                    item.MinFiyat = 0;
                    item.MaxFiyat = 0;
                    continue;
                }

                decimal minSeg;
                decimal total;
                string ignored;
                if (TryCalculateMinAndTotalPriceFromCityList(ordered, now, out minSeg, out total, out ignored))
                {
                    item.MinFiyat = minSeg;
                    item.MaxFiyat = total;
                }
                else
                {
                    item.MinFiyat = 0;
                    item.MaxFiyat = 0;
                }
            }

            ViewBag.AktifGuzergahSayisi = guzergahlar.Count(x => x.AktifMi);
            ViewBag.PasifGuzergahSayisi = guzergahlar.Count(x => !x.AktifMi);
            ViewBag.ToplamDurakSayisi = guzergahlar.Sum(x => x.DurakSayisi);

            // Şehir dropdown'ını DB'den doldur (UI hardcode olmasın)
            ViewBag.SehirList = db.Sehirler
                .OrderBy(s => s.Sehir)
                .Select(s => new SelectListItem
                {
                    Value = s.SehirID.ToString(),
                    Text = s.Sehir
                })
                .ToList();

            return View(guzergahlar);
        }


        [HttpPost]
        public JsonResult GuzergahSehirSirasi(int guzergahId)
        {
            // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return Json(new { basarili = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
            }

            // GÜVENLİK KONTROLÜ: Admin veya FirmaYetkili rolü var mı?
            var rol = Session["Rol"] as string;
            if (rol != "Admin" && rol != "FirmaYetkili")
            {
                return Json(new { basarili = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
            }

            // Şehirleri LINQ ile GuzergahSehirleri tablosundan çek (SiraNo artan)
            var sehirler = db.GuzergahSehirleri
                .Where(gs => gs.GuzergahID == guzergahId)
                .OrderBy(gs => gs.SiraNo)
                .Select(gs => new { gs.SiraNo, gs.SehirID, Sehir = gs.Sehirler.Sehir })
                .ToList();

            return Json(new
            {
                basarili = true,
                sehirler
            });
        }

        // =========================
        // GÜZERGAH OLUŞTURMA / GÜNCELLEME (Modal Kaydet)
        // =========================

        private static string NormalizeGuzergahAdi(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            var s = input.Trim();
            // farklı ayraçları tek forma indir
            s = s.Replace("->", "→");
            s = s.Replace("-", "→");
            // fazla boşlukları sadeleştir
            while (s.Contains("  ")) s = s.Replace("  ", " ");
            s = s.Replace(" →", "→").Replace("→ ", "→");
            s = s.Replace("→", " → ");
            while (s.Contains("  ")) s = s.Replace("  ", " ");
            return s.Trim();
        }

        // Yeni güzergah ekle:
        // - GuzergahAdi zorunlu
        // - Aynı isim (normalize + case-insensitive) tekrar eklenemez
        // - Şehirler benzersiz olmalı
        [HttpPost]
        public JsonResult GuzergahOlustur(string guzergahAdi, int[] sehirIdSirasi, int mesafeKm, string sureSaat, bool aktifMi)
        {
            if (!IsAuthorizedAdminOrFirmaYetkili())
                return Json(new { success = false, message = "Bu işlem için giriş yapmalı ve yetkili olmalısınız." });

            try
            {
                decimal sureSaatValue;
                if (!TryParseDecimalFlexible(sureSaat, out sureSaatValue))
                    return Json(new { success = false, message = "Süre değeri geçersiz. Örn: 5,5 veya 5.5" });

                var normalized = NormalizeGuzergahAdi(guzergahAdi);
                if (string.IsNullOrWhiteSpace(normalized))
                    return Json(new { success = false, message = "Güzergah adı zorunludur." });

                if (sehirIdSirasi == null || sehirIdSirasi.Length < 2)
                    return Json(new { success = false, message = "En az 2 şehir seçmelisiniz." });

                if (sehirIdSirasi.Distinct().Count() != sehirIdSirasi.Length)
                    return Json(new { success = false, message = "Aynı şehir birden fazla kez eklenemez." });

                if (mesafeKm < 0) mesafeKm = 0;
                if (sureSaatValue < 0) sureSaatValue = 0;

                var normalizedLower = normalized.ToLower();
                var isimVarMi = db.Guzergah.Any(g => g.GuzergahAdi.ToLower() == normalizedLower);
                if (isimVarMi)
                    return Json(new { success = false, message = "Bu güzergah zaten kayıtlı: " + normalized });

                // Şehir id'leri gerçekten var mı?
                var existingCityIds = new HashSet<int>(db.Sehirler.Where(s => sehirIdSirasi.Contains(s.SehirID)).Select(s => s.SehirID).ToList());
                if (!sehirIdSirasi.All(id => existingCityIds.Contains(id)))
                    return Json(new { success = false, message = "Seçilen şehirlerden bazıları veritabanında bulunamadı." });

                using (var tx = db.Database.BeginTransaction())
                {
                    var guz = new Guzergah
                    {
                        GuzergahAdi = normalized,
                        MesafeKm = mesafeKm,
                        SureSaat = sureSaatValue,
                        AktifMi = aktifMi
                    };
                    db.Guzergah.Add(guz);
                    db.SaveChanges();

                    for (int i = 0; i < sehirIdSirasi.Length; i++)
                    {
                        db.GuzergahSehirleri.Add(new GuzergahSehirleri
                        {
                            GuzergahID = guz.GuzergahID,
                            SehirID = sehirIdSirasi[i],
                            SiraNo = i + 1
                        });
                    }

                    db.SaveChanges();

                    // Ters güzergahı otomatik oluştur / düzelt
                    EnsureReverseGuzergah(guz.GuzergahID, sehirIdSirasi, mesafeKm, sureSaatValue, aktifMi);

                    tx.Commit();
                }

                return Json(new { success = true, message = "Güzergah başarıyla eklendi. Ters güzergah da otomatik oluşturuldu/güncellendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // Düzenlemede isim kilitli: sadece şehir listesi ve sırası güncellenir.
        [HttpPost]
        public JsonResult GuzergahDuraklariGuncelle(int guzergahId, int[] sehirIdSirasi, int mesafeKm, string sureSaat, bool aktifMi)
        {
            if (!IsAuthorizedAdminOrFirmaYetkili())
                return Json(new { success = false, message = "Bu işlem için giriş yapmalı ve yetkili olmalısınız." });

            try
            {
                decimal sureSaatValue;
                if (!TryParseDecimalFlexible(sureSaat, out sureSaatValue))
                    return Json(new { success = false, message = "Süre değeri geçersiz. Örn: 5,5 veya 5.5" });

                var guz = db.Guzergah.Find(guzergahId);
                if (guz == null)
                    return Json(new { success = false, message = "Güzergah bulunamadı." });

                if (sehirIdSirasi == null || sehirIdSirasi.Length < 2)
                    return Json(new { success = false, message = "En az 2 şehir seçmelisiniz." });

                if (sehirIdSirasi.Distinct().Count() != sehirIdSirasi.Length)
                    return Json(new { success = false, message = "Aynı şehir birden fazla kez eklenemez." });

                var existingCityIds = new HashSet<int>(db.Sehirler.Where(s => sehirIdSirasi.Contains(s.SehirID)).Select(s => s.SehirID).ToList());
                if (!sehirIdSirasi.All(id => existingCityIds.Contains(id)))
                    return Json(new { success = false, message = "Seçilen şehirlerden bazıları veritabanında bulunamadı." });

                using (var tx = db.Database.BeginTransaction())
                {
                    if (mesafeKm < 0) mesafeKm = 0;
                    if (sureSaatValue < 0) sureSaatValue = 0;

                    guz.MesafeKm = mesafeKm;
                    guz.SureSaat = sureSaatValue;
                    guz.AktifMi = aktifMi;

                    var eski = db.GuzergahSehirleri.Where(gs => gs.GuzergahID == guzergahId).ToList();
                    db.GuzergahSehirleri.RemoveRange(eski);
                    db.SaveChanges();

                    for (int i = 0; i < sehirIdSirasi.Length; i++)
                    {
                        db.GuzergahSehirleri.Add(new GuzergahSehirleri
                        {
                            GuzergahID = guzergahId,
                            SehirID = sehirIdSirasi[i],
                            SiraNo = i + 1
                        });
                    }
                    db.SaveChanges();

                    // Ters güzergahı da aynı mantıkla güncelle
                    EnsureReverseGuzergah(guz.GuzergahID, sehirIdSirasi, guz.MesafeKm, guz.SureSaat, guz.AktifMi);

                    tx.Commit();
                }

                return Json(new { success = true, message = "Duraklar başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        private static bool TryParseDecimalFlexible(string input, out decimal value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;
            var s = input.Trim();

            // Kritik: tr-TR kültüründe "13.5" -> "135" gibi okunabiliyor ('.' binlik ayırıcı sanılıyor).
            // Bu yüzden '.' içerip ',' içermiyorsa önce Invariant dene.
            decimal v;
            bool hasDot = s.Contains(".");
            bool hasComma = s.Contains(",");

            if (hasDot && !hasComma)
            {
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out v))
                {
                    value = v;
                    return true;
                }
                // Invariant olmadıysa TR de dene
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out v))
                {
                    value = v;
                    return true;
                }
            }
            else if (hasComma && !hasDot)
            {
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out v))
                {
                    value = v;
                    return true;
                }
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out v))
                {
                    value = v;
                    return true;
                }
            }
            else
            {
                // genel durum: her iki kültürü de dene
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out v))
                {
                    value = v;
                    return true;
                }
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out v))
                {
                    value = v;
                    return true;
                }
            }

            // son çare: virgülü noktaya çevir (kopyala-yapıştır senaryosu)
            s = s.Replace(',', '.');
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out v))
            {
                value = v;
                return true;
            }
            return false;
        }

        [HttpPost]
        public JsonResult FiyatOzetHesapla(int[] sehirIdSirasi)
        {
            if (!IsAuthorizedAdminOrFirmaYetkili())
                return Json(new { success = false, message = "Yetkisiz." });

            try
            {
                if (sehirIdSirasi == null || sehirIdSirasi.Length < 2)
                    return Json(new { success = true, minFiyat = 0m, maxFiyat = 0m });

                decimal minSeg;
                decimal total;
                string hata;
                if (!TryCalculateMinAndTotalPriceFromCityList(sehirIdSirasi.ToList(), DateTime.Now, out minSeg, out total, out hata))
                {
                    return Json(new { success = true, minFiyat = 0m, maxFiyat = 0m, message = hata });
                }

                return Json(new { success = true, minFiyat = minSeg, maxFiyat = total });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        private bool TryCalculateMinAndTotalPriceFromCityList(List<int> orderedCityIds, DateTime atTime, out decimal minSegment, out decimal total, out string hata)
        {
            minSegment = 0;
            total = 0;
            hata = null;

            try
            {
                if (orderedCityIds == null || orderedCityIds.Count < 2)
                {
                    minSegment = 0;
                    total = 0;
                    return true;
                }

                // komşu segmentler (1->2, 2->3, ...)
                var segmentPairs = new List<Tuple<int, int>>();
                for (int i = 0; i < orderedCityIds.Count - 1; i++)
                {
                    segmentPairs.Add(Tuple.Create(orderedCityIds[i], orderedCityIds[i + 1]));
                }

                var involvedSet = new HashSet<int>(orderedCityIds);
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
                    var key = min + "-" + max;
                    if (!fiyatMap.ContainsKey(key))
                        fiyatMap[key] = sf.Fiyat;
                }

                decimal minFound = decimal.MaxValue;
                decimal totalFound = 0;
                foreach (var p in segmentPairs)
                {
                    var a = p.Item1;
                    var b = p.Item2;
                    int min = Math.Min(a, b);
                    int max = Math.Max(a, b);
                    var key = min + "-" + max;

                    decimal segFiyat;
                    if (!fiyatMap.TryGetValue(key, out segFiyat))
                    {
                        // isim bazlı fallback (duplicate SehirID senaryosu)
                        if (!TryGetSegmentPriceByCityNames(a, b, atTime, out segFiyat))
                        {
                            hata = "Eksik segment fiyatı bulundu.";
                            return false;
                        }
                    }

                    if (segFiyat < minFound) minFound = segFiyat;
                    totalFound += segFiyat;
                }

                minSegment = (minFound == decimal.MaxValue) ? 0 : minFound;
                total = totalFound;
                return true;
            }
            catch
            {
                hata = "Fiyat hesaplanamadı.";
                minSegment = 0;
                total = 0;
                return false;
            }
        }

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

        [HttpPost]
        public JsonResult GuzergahAktiflikGuncelle(int guzergahId, bool aktifMi)
        {
            if (!IsAuthorizedAdminOrFirmaYetkili())
                return Json(new { success = false, message = "Bu işlem için giriş yapmalı ve yetkili olmalısınız." });

            try
            {
                var guz = db.Guzergah.Find(guzergahId);
                if (guz == null)
                    return Json(new { success = false, message = "Güzergah bulunamadı." });

                guz.AktifMi = aktifMi;
                db.SaveChanges();

                // Ters güzergah varsa aynı aktifliği uygula
                var sehirSirasi = db.GuzergahSehirleri
                    .Where(gs => gs.GuzergahID == guzergahId)
                    .OrderBy(gs => gs.SiraNo)
                    .Select(gs => gs.SehirID)
                    .ToList();
                if (sehirSirasi.Count >= 2)
                    EnsureReverseGuzergah(guz.GuzergahID, sehirSirasi.ToArray(), guz.MesafeKm, guz.SureSaat, guz.AktifMi);

                return Json(new { success = true, message = "Güzergah durumu güncellendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        private void EnsureReverseGuzergah(int forwardGuzergahId, int[] forwardCityIds, int mesafeKm, decimal sureSaat, bool aktifMi)
        {
            if (forwardCityIds == null || forwardCityIds.Length < 2) return;

            var reversed = forwardCityIds.Reverse().ToList();

            // ters ad: son → ilk
            var firstCity = db.Sehirler.Find(forwardCityIds.First());
            var lastCity = db.Sehirler.Find(forwardCityIds.Last());
            var reverseName = ((lastCity != null ? lastCity.Sehir : "Varış") + " → " + (firstCity != null ? firstCity.Sehir : "Kalkış")).Trim();
            var reverseNameLower = NormalizeGuzergahAdi(reverseName).ToLower();

            // önce isimden bul
            var reverse = db.Guzergah.FirstOrDefault(g => g.GuzergahAdi.ToLower() == reverseNameLower);

            // isimle yoksa, şehir sırasına göre ara (kısıtlı aday)
            if (reverse == null)
            {
                var firstId = reversed.First();
                var lastId2 = reversed.Last();
                var candidateIds = db.GuzergahSehirleri
                    .Where(gs => (gs.SehirID == firstId || gs.SehirID == lastId2))
                    .Select(gs => gs.GuzergahID)
                    .Distinct()
                    .ToList();

                foreach (var cid in candidateIds)
                {
                    if (cid == forwardGuzergahId) continue;
                    var seq = db.GuzergahSehirleri
                        .Where(gs => gs.GuzergahID == cid)
                        .OrderBy(gs => gs.SiraNo)
                        .Select(gs => gs.SehirID)
                        .ToList();
                    if (seq.Count == reversed.Count && SequenceEqual(seq, reversed))
                    {
                        reverse = db.Guzergah.Find(cid);
                        break;
                    }
                }
            }

            if (reverse == null)
            {
                reverse = new Guzergah
                {
                    GuzergahAdi = NormalizeGuzergahAdi(reverseName),
                    MesafeKm = mesafeKm,
                    SureSaat = sureSaat,
                    AktifMi = aktifMi
                };
                db.Guzergah.Add(reverse);
                db.SaveChanges();
            }
            else
            {
                // ters güzergahın temel alanları da eşit kalsın
                reverse.MesafeKm = mesafeKm;
                reverse.SureSaat = sureSaat;
                reverse.AktifMi = aktifMi;
            }

            // durakları reversed sıraya getir
            ReplaceGuzergahSehirleri(reverse.GuzergahID, reversed);
            db.SaveChanges();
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

        private void ReplaceGuzergahSehirleri(int guzergahId, List<int> sehirSirasi)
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
        }

        // =========================
        // GÜZERGAH ŞEHİR YÖNETİMİ (CRUD)
        // =========================

        // POST: Guzergah/SehirEkle
        // - Aynı şehir aynı güzergaha eklenemez
        // - SiraNo çakışırsa otomatik kaydırılır
        // - Sonunda SiraNo'lar 1..N olacak şekilde normalize edilir
        [HttpPost]
        public JsonResult SehirEkle(int guzergahId, int? sehirId, string sehirAdi, int? siraNo)
        {
            if (!IsAuthorizedAdminOrFirmaYetkili())
                return Json(new { success = false, message = "Bu işlem için giriş yapmalı ve yetkili olmalısınız." });

            try
            {
                var guzergah = db.Guzergah.Find(guzergahId);
                if (guzergah == null)
                    return Json(new { success = false, message = "Güzergah bulunamadı." });

                // Şehir ID'sini bul (ID verilmediyse isimden ara)
                int resolvedSehirId;
                if (sehirId.HasValue)
                {
                    resolvedSehirId = sehirId.Value;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(sehirAdi))
                        return Json(new { success = false, message = "Şehir seçilmedi." });

                    var sehir = db.Sehirler.FirstOrDefault(s => s.Sehir == sehirAdi);
                    if (sehir == null)
                        return Json(new { success = false, message = "Şehir bulunamadı: " + sehirAdi });
                    resolvedSehirId = sehir.SehirID;
                }

                // Duplicate kontrolü
                var zatenVar = db.GuzergahSehirleri.Any(gs => gs.GuzergahID == guzergahId && gs.SehirID == resolvedSehirId);
                if (zatenVar)
                    return Json(new { success = false, message = "Bu şehir zaten bu güzergaha ekli." });

                using (var tx = db.Database.BeginTransaction())
                {
                    // Mevcut durak sayısı
                    var mevcut = db.GuzergahSehirleri
                        .Where(gs => gs.GuzergahID == guzergahId)
                        .OrderBy(gs => gs.SiraNo)
                        .ToList();

                    int insertPos;
                    if (siraNo.HasValue)
                    {
                        insertPos = Math.Max(1, Math.Min(siraNo.Value, mevcut.Count + 1));
                    }
                    else
                    {
                        insertPos = (mevcut.Count == 0) ? 1 : (mevcut.Max(x => x.SiraNo) + 1);
                    }

                    // Kaydırma: insertPos ve sonrası +1
                    foreach (var item in mevcut.Where(x => x.SiraNo >= insertPos))
                        item.SiraNo += 1;

                    db.GuzergahSehirleri.Add(new GuzergahSehirleri
                    {
                        GuzergahID = guzergahId,
                        SehirID = resolvedSehirId,
                        SiraNo = insertPos
                    });

                    db.SaveChanges();

                    // Normalize (1..N) – veri tutarlılığı
                    NormalizeSiraNo(guzergahId);
                    db.SaveChanges();

                    tx.Commit();
                }

                return Json(new { success = true, message = "Şehir başarıyla eklendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // POST: Guzergah/SehirSil
        [HttpPost]
        public JsonResult SehirSil(int guzergahId, int sehirId)
        {
            if (!IsAuthorizedAdminOrFirmaYetkili())
                return Json(new { success = false, message = "Bu işlem için giriş yapmalı ve yetkili olmalısınız." });

            try
            {
                var kayit = db.GuzergahSehirleri.FirstOrDefault(gs => gs.GuzergahID == guzergahId && gs.SehirID == sehirId);
                if (kayit == null)
                    return Json(new { success = false, message = "Silinecek şehir kaydı bulunamadı." });

                using (var tx = db.Database.BeginTransaction())
                {
                    db.GuzergahSehirleri.Remove(kayit);
                    db.SaveChanges();

                    NormalizeSiraNo(guzergahId);
                    db.SaveChanges();

                    tx.Commit();
                }

                return Json(new { success = true, message = "Şehir başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // POST: Guzergah/SiraGuncelle
        // İstenen sıra listesi ile SiraNo'ları 1..N olacak şekilde günceller.
        [HttpPost]
        public JsonResult SiraGuncelle(int guzergahId, int[] sehirIdSirasi)
        {
            if (!IsAuthorizedAdminOrFirmaYetkili())
                return Json(new { success = false, message = "Bu işlem için giriş yapmalı ve yetkili olmalısınız." });

            try
            {
                if (sehirIdSirasi == null || sehirIdSirasi.Length == 0)
                    return Json(new { success = false, message = "Şehir sırası boş olamaz." });

                // Duplicate kontrolü
                if (sehirIdSirasi.Distinct().Count() != sehirIdSirasi.Length)
                    return Json(new { success = false, message = "Şehir sırası içinde tekrar eden değer var." });

                var mevcut = db.GuzergahSehirleri.Where(gs => gs.GuzergahID == guzergahId).ToList();
                if (mevcut.Count != sehirIdSirasi.Length)
                    return Json(new { success = false, message = "Sıra güncelleme için şehir listesi eksik veya fazla." });

                var mevcutSehirIds = new HashSet<int>(mevcut.Select(x => x.SehirID));
                if (!sehirIdSirasi.All(id => mevcutSehirIds.Contains(id)))
                    return Json(new { success = false, message = "Gönderilen şehir sırası bu güzergaha ait olmayan şehir içeriyor." });

                using (var tx = db.Database.BeginTransaction())
                {
                    for (int i = 0; i < sehirIdSirasi.Length; i++)
                    {
                        var sid = sehirIdSirasi[i];
                        var row = mevcut.First(x => x.SehirID == sid);
                        row.SiraNo = i + 1;
                    }

                    db.SaveChanges();
                    tx.Commit();
                }

                return Json(new { success = true, message = "Sıralama başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // POST: Guzergah/SehirGuncelle
        // - Mevcut şehir (sehirId) değiştirilebilir (composite key olduğu için delete+insert ile yapılır)
        // - SiraNo değiştirilebilir
        // - Duplicate şehir engellenir
        // - Sonuçta SiraNo'lar 1..N olacak şekilde normalize edilir
        [HttpPost]
        public JsonResult SehirGuncelle(int guzergahId, int sehirId, int? yeniSehirId, string yeniSehirAdi, int? yeniSiraNo)
        {
            if (!IsAuthorizedAdminOrFirmaYetkili())
                return Json(new { success = false, message = "Bu işlem için giriş yapmalı ve yetkili olmalısınız." });

            try
            {
                var mevcutRow = db.GuzergahSehirleri.FirstOrDefault(gs => gs.GuzergahID == guzergahId && gs.SehirID == sehirId);
                if (mevcutRow == null)
                    return Json(new { success = false, message = "Güncellenecek şehir kaydı bulunamadı." });

                // Hedef şehir ID'si
                int hedefSehirId = sehirId;
                if (yeniSehirId.HasValue)
                {
                    hedefSehirId = yeniSehirId.Value;
                }
                else if (!string.IsNullOrWhiteSpace(yeniSehirAdi))
                {
                    var sehir = db.Sehirler.FirstOrDefault(s => s.Sehir == yeniSehirAdi);
                    if (sehir == null)
                        return Json(new { success = false, message = "Şehir bulunamadı: " + yeniSehirAdi });
                    hedefSehirId = sehir.SehirID;
                }

                // Duplicate kontrolü (şehir değişiyorsa)
                if (hedefSehirId != sehirId)
                {
                    var dup = db.GuzergahSehirleri.Any(gs => gs.GuzergahID == guzergahId && gs.SehirID == hedefSehirId);
                    if (dup)
                        return Json(new { success = false, message = "Bu şehir zaten bu güzergaha ekli." });
                }

                using (var tx = db.Database.BeginTransaction())
                {
                    // Mevcut sırayı liste olarak al (SiraNo artan)
                    var orderedCityIds = db.GuzergahSehirleri
                        .Where(gs => gs.GuzergahID == guzergahId)
                        .OrderBy(gs => gs.SiraNo)
                        .ThenBy(gs => gs.SehirID)
                        .Select(gs => gs.SehirID)
                        .ToList();

                    // Güncellenecek elemanı listeden çıkar
                    orderedCityIds.Remove(sehirId);

                    // Yeni şehir id'si ile tekrar ekle (aynı veya farklı)
                    int finalCityId = hedefSehirId;

                    // Sıra: verilmediyse eski SiraNo'yu baz al
                    int targetPos;
                    if (yeniSiraNo.HasValue)
                        targetPos = Math.Max(1, Math.Min(yeniSiraNo.Value, orderedCityIds.Count + 1));
                    else
                        targetPos = Math.Max(1, Math.Min(mevcutRow.SiraNo, orderedCityIds.Count + 1));

                    orderedCityIds.Insert(targetPos - 1, finalCityId);

                    // Composite key değişimi gerekiyorsa delete+insert
                    if (finalCityId != sehirId)
                    {
                        db.GuzergahSehirleri.Remove(mevcutRow);
                        db.SaveChanges();

                        db.GuzergahSehirleri.Add(new GuzergahSehirleri
                        {
                            GuzergahID = guzergahId,
                            SehirID = finalCityId,
                            SiraNo = 1 // geçici, aşağıda set edilecek
                        });
                        db.SaveChanges();
                    }

                    // Yeni sıralamayı uygula (1..N)
                    var rows = db.GuzergahSehirleri.Where(gs => gs.GuzergahID == guzergahId).ToList();
                    for (int i = 0; i < orderedCityIds.Count; i++)
                    {
                        var sid = orderedCityIds[i];
                        var row = rows.First(x => x.SehirID == sid);
                        row.SiraNo = i + 1;
                    }

                    db.SaveChanges();
                    tx.Commit();
                }

                return Json(new { success = true, message = "Şehir bilgisi/sırası başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // SiraNo'ları 1..N olarak yeniden düzenler (benzersiz ve boşluksuz).
        private void NormalizeSiraNo(int guzergahId)
        {
            var rows = db.GuzergahSehirleri
                .Where(gs => gs.GuzergahID == guzergahId)
                .OrderBy(gs => gs.SiraNo)
                .ThenBy(gs => gs.SehirID)
                .ToList();

            for (int i = 0; i < rows.Count; i++)
                rows[i].SiraNo = i + 1;
        }
    }





}

