using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BuSefer;
using BuSefer.Models;
using System.Data.Entity;

namespace BuSefer.Controllers
{
    /*
     * ===========================================
     * BILET CONTROLLER - BİLET YÖNETİM SİSTEMİ
     * ===========================================
     * 
     * Bu controller admin/firma yetkilileri için bilet yönetimi sağlar:
     * 
     * 1. BİLET LİSTELEME:
     *    - Index(): Tüm biletleri detaylı listeleme
     *    - Stored Procedure kullanımı (BiletBilgileriDetayliListeleme2)
     *    - Dropdown listeler için veri hazırlama
     * 
     * 2. BİLET EKLEME:
     *    - BiletEkle(): Manuel bilet oluşturma
     *    - SelectListItem kullanımı (Yolcu, Sefer, Şehir dropdownları)
     *    - ViewBag ile dropdown verilerini view'a aktarma
     * 
     * 3. BİLET DÜZENLEME:
     *    - BiletDuzenle(): Mevcut bilet bilgilerini güncelleme
     *    - Bilet detaylarını getirme ve form doldurma
     * 
     * 4. BİLET SİLME:
     *    - BiletSil(): Bilet kaydını silme işlemi
     * 
     * 5. STORED PROCEDURE KULLANIMI:
     *    - BiletBilgileriDetayliListeleme2(): Karmaşık JOIN'li sorgu
     *    - Performans optimizasyonu için SP kullanımı
     * 
     * NOT: Bu controller normal kullanıcılar için değil, 
     *      admin paneli bilet yönetimi için tasarlanmış
     */
    public class BiletController : Controller
    {
        // Entity Framework veritabanı bağlantısı
        BuSeferEntities db = new BuSeferEntities();
        
        // GET: Bilet - Ana bilet yönetim sayfası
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

            // Firma yetkili için: "Bilet tek başına listelenmez" -> Firma → Sefer → Otobüs → Koltuk
            if (rol == "FirmaYetkili")
            {
                var firmaID = (int)Session["FirmaID"];

                // Firma'nın seferleri (yakın tarihliler öncelikli)
                var seferler = (from s in db.Sefer
                                join o in db.Otobus on s.OtobusID equals o.OtobusID
                                join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                                join om in db.OtobusModel on o.ModelID equals om.ModelID
                                where o.FirmaID == firmaID
                                select new
                                {
                                    s.SeferID,
                                    g.GuzergahAdi,
                                    o.Plaka,
                                    s.BaslangicTarihi,
                                    s.KalkisZamani,
                                    om.KoltukDuzeni,
                                    om.KoltukSayisi
                                }).ToList();

                var now = DateTime.Now;
                Func<dynamic, DateTime> kalkisDt = x => ((DateTime)x.BaslangicTarihi).Date.Add((TimeSpan)x.KalkisZamani);

                // Varsayılan: geçmişi gizle + en yakın 25
                var seferIdler = seferler
                    .Where(x => kalkisDt(x) >= now)
                    .OrderBy(x => kalkisDt(x))
                    .Take(25)
                    .Select(x => (int)x.SeferID)
                    .ToList();

                // Bu seferlere ait biletleri çek (koltuk doluluğu ve gelir için)
                var biletler = db.Bilet
                    .Where(b => seferIdler.Contains(b.SeferID) && b.BiletDurumu == true)
                    .Select(b => new { b.SeferID, b.KoltukNo, b.BiletFiyati })
                    .ToList();
                
                var seferOzet = new List<FirmaSeferBiletOzetViewModel>();
                foreach (var s in seferler.Where(x => seferIdler.Contains((int)x.SeferID)))
                {
                    var ilgiliBiletler = biletler.Where(b => b.SeferID == (int)s.SeferID).ToList();
                    var seatAssignments = new List<int>();
                    foreach (var b in ilgiliBiletler)
                        seatAssignments.AddRange(ParseSeatNumbers(b.KoltukNo));

                    var doluKoltukSayisi = seatAssignments.Distinct().Count();
                    var yolcuSayisi = seatAssignments.Count; // 1 bilet = 1 koltuk varsayımı; çoklu koltukta adet sayar
                    var toplamGelir = ilgiliBiletler.Sum(x => x.BiletFiyati);

                    seferOzet.Add(new FirmaSeferBiletOzetViewModel
                    {
                        SeferID = s.SeferID,
                        GuzergahAdi = s.GuzergahAdi,
                        Plaka = s.Plaka,
                        BaslangicTarihi = s.BaslangicTarihi,
                        KalkisZamani = s.KalkisZamani,
                        KoltukDuzeni = s.KoltukDuzeni,
                        KoltukSayisi = s.KoltukSayisi,
                        DoluKoltukSayisi = doluKoltukSayisi,
                        YolcuSayisi = yolcuSayisi,
                        ToplamGelir = toplamGelir
                    });
                }

                ViewBag.SeferOzetListesi = seferOzet
                    .OrderBy(x => x.KalkisDateTime)
                    .ToList();
            }
            else
            {
                // Admin için: mevcut bilet tablosu (SP ile)
                var biletListesi = db.BiletBilgileriDetayliListeleme2().ToList();
            ViewBag.BiletListesi = biletListesi;
            }
            
            // ADIM 2: DROPDOWN LİSTELERİ HAZIRLA (Modal formlar için)
            
            // 2A: Yolcu dropdown listesi (Bilet eklerken yolcu seçimi için)
            var yolcuListesi = db.Yolcu.ToList().Select(y => new SelectListItem
            {
                Value = y.YolcuID.ToString(),                    // Option value
                Text = y.Ad + " " + y.Soyad + " - " + y.TCNo    // Option text (Ad Soyad - TC formatında)
            }).ToList();
            ViewBag.YolcuListesi = yolcuListesi;
            
            // 2B: Sefer dropdown listesi (Bilet eklerken sefer seçimi için)
            var seferListesi = db.Sefer.ToList();
            
            // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının seferlerini göster
            if (rol == "FirmaYetkili")
            {
                var firmaID = (int)Session["FirmaID"];
                seferListesi = seferListesi.Where(s => s.Otobus.FirmaID == firmaID).ToList();
            }
            
            var seferDropdownListesi = seferListesi.Select(s => new SelectListItem
            {
                Value = s.SeferID.ToString(),                                                           // Option value
                Text = s.BaslangicTarihi.ToString("dd.MM.yyyy") + " - " + s.KalkisZamani.ToString(@"hh\:mm") // Option text (Tarih - Saat formatında)
            }).ToList();
            ViewBag.SeferListesi = seferDropdownListesi;
            
            // 2C: Şehir dropdown listesi (Başlangıç/Varış şehir seçimi için)
            var sehirListesi = db.Sehirler.ToList().Select(s => new SelectListItem
            {
                Value = s.SehirID.ToString(),    // Option value
                Text = s.Sehir                   // Option text (Şehir adı)
            }).ToList();
            ViewBag.SehirListesi = sehirListesi;

            // Bilet yönetim sayfasını tüm verilerle birlikte göster
            return View();
        }

        // ------------------------------------------------------------
        // FirmaYetkili: Sefer → Otobüs → Koltuk görünümü (partial)
        // ------------------------------------------------------------
        [HttpGet]
        public ActionResult SeferKoltukGorunumu(int seferID)
        {
            if (Session["KullaniciID"] == null)
                return new HttpStatusCodeResult(401);

            var rol = Session["Rol"] as string;
            if (rol != "Admin" && rol != "FirmaYetkili")
                return new HttpStatusCodeResult(403);

            var info = (from s in db.Sefer
                        join o in db.Otobus on s.OtobusID equals o.OtobusID
                        join f in db.Firma on o.FirmaID equals f.FirmaID
                        join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                        join om in db.OtobusModel on o.ModelID equals om.ModelID
                        where s.SeferID == seferID
                        select new
                        {
                            s.SeferID,
                            FirmaID = f.FirmaID,
                            FirmaAdi = f.FirmaAdi,
                            GuzergahAdi = g.GuzergahAdi,
                            s.BaslangicTarihi,
                            s.KalkisZamani,
                            o.Plaka,
                            OtobusModelAdi = om.ModelAdi,
                            om.KoltukDuzeni,
                            om.KoltukSayisi
                        }).FirstOrDefault();

            if (info == null)
                return HttpNotFound();

            if (rol == "FirmaYetkili")
            {
                var firmaID = (int)Session["FirmaID"];
                if (info.FirmaID != firmaID)
                    return new HttpStatusCodeResult(403);
            }

            var biletler = db.Bilet
                .Include(b => b.Yolcu)
                .Include(b => b.Sehirler)
                .Include(b => b.Sehirler1)
                .Where(b => b.SeferID == seferID && b.BiletDurumu == true)
                .ToList();

            var seatCounts = new Dictionary<int, int>();
            decimal toplamGelir = 0;
            foreach (var b in biletler)
            {
                toplamGelir += b.BiletFiyati;
                foreach (var seat in ParseSeatNumbers(b.KoltukNo))
                {
                    if (!seatCounts.ContainsKey(seat)) seatCounts[seat] = 0;
                    seatCounts[seat] += 1;
                }
            }

            var (sol, sag) = ParseKoltukDuzeni(info.KoltukDuzeni);

            var vm = new SeferKoltukGorunumuViewModel
            {
                SeferID = info.SeferID,
                FirmaAdi = info.FirmaAdi,
                GuzergahAdi = info.GuzergahAdi,
                BaslangicTarihi = info.BaslangicTarihi,
                KalkisZamani = info.KalkisZamani,
                Plaka = info.Plaka,
                OtobusModelAdi = info.OtobusModelAdi,
                KoltukDuzeni = info.KoltukDuzeni,
                KoltukSayisi = info.KoltukSayisi,
                ToplamGelir = toplamGelir,
                SolKoltuk = sol,
                SagKoltuk = sag
            };

            for (int i = 1; i <= Math.Max(0, vm.KoltukSayisi); i++)
            {
                vm.Seats.Add(new SeatCellViewModel
                {
                    SeatNo = i,
                    TicketCount = seatCounts.ContainsKey(i) ? seatCounts[i] : 0
                });
            }

            vm.DoluKoltukSayisi = vm.Seats.Count(x => x.IsOccupied);
            vm.DolulukYuzde = vm.KoltukSayisi > 0 ? Math.Round(vm.DoluKoltukSayisi * 100.0 / vm.KoltukSayisi, 2) : 0;

            return PartialView("_SeferKoltukGorunumu", vm);
        }

        // Dolu koltuk -> yolcu/segment/ücret (aynı koltukta birden çok segment bileti olabilir)
        [HttpGet]
        public JsonResult KoltukDetay(int seferID, int koltukNo)
        {
            try
            {
                if (Session["KullaniciID"] == null)
                    return Json(new { success = false, message = "Oturum süresi dolmuş." }, JsonRequestBehavior.AllowGet);

                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                    return Json(new { success = false, message = "Yetkisiz." }, JsonRequestBehavior.AllowGet);

                if (rol == "FirmaYetkili")
                {
                    var firmaID = (int)Session["FirmaID"];
                    var seferFirmaID = db.Sefer.Where(s => s.SeferID == seferID).Select(s => s.Otobus.FirmaID).FirstOrDefault();
                    if (seferFirmaID != firmaID)
                        return Json(new { success = false, message = "Bu sefer için yetkiniz yok." }, JsonRequestBehavior.AllowGet);
                }

                var biletler = db.Bilet
                    .Include(b => b.Yolcu)
                    .Include(b => b.Sehirler)
                    .Include(b => b.Sehirler1)
                    .Where(b => b.SeferID == seferID && b.BiletDurumu == true)
                    .ToList();

                // BİNDİĞİ/İNDİĞİ YER:
                // Navigation property bazı ortamlarda yanlış/eksik gelebiliyor (özellikle duplicate SehirID / eski veri).
                // Bu yüzden biletin kendi BaslangicSehirID/VarisSehirID alanlarından isimleri çözelim.
                var cityIds = biletler
                    .SelectMany(b => new[] { b.BaslangicSehirID, b.VarisSehirID })
                    .Distinct()
                    .ToList();
                var cityMap = db.Sehirler
                    .Where(s => cityIds.Contains(s.SehirID))
                    .Select(s => new { s.SehirID, s.Sehir })
                    .ToList()
                    .ToDictionary(x => x.SehirID, x => x.Sehir);

                // Email'i Yolcu tablosunda tutmuyoruz; eğer bilet alan kullanıcı sistem kullanıcısıysa
                // (telefon üzerinden) Kullanici tablosundan email yakalamaya çalış.
                var telefonlar = biletler
                    .Select(b => b.Yolcu != null ? (b.Yolcu.Telefon ?? "") : "")
                    .Where(t => !string.IsNullOrWhiteSpace(t))
                    .Distinct()
                    .ToList();

                var emailMap = db.Kullanici
                    .Where(k => telefonlar.Contains(k.Telefon))
                    .Select(k => new { k.Telefon, k.Email })
                    .ToList()
                    .GroupBy(x => x.Telefon)
                    .ToDictionary(g => g.Key, g => g.Select(x => x.Email).FirstOrDefault());

                var matches = new List<object>();
                foreach (var b in biletler)
                {
                    var seats = ParseSeatNumbers(b.KoltukNo);
                    if (!seats.Contains(koltukNo)) continue;

                    var tel = b.Yolcu?.Telefon ?? "";
                    string email = "";
                    if (!string.IsNullOrWhiteSpace(tel) && emailMap.TryGetValue(tel, out var found))
                        email = found ?? "";

                    string nereden = "";
                    if (!cityMap.TryGetValue(b.BaslangicSehirID, out nereden))
                        nereden = b.Sehirler?.Sehir ?? "";
                    string nereye = "";
                    if (!cityMap.TryGetValue(b.VarisSehirID, out nereye))
                        nereye = b.Sehirler1?.Sehir ?? "";

                    matches.Add(new
                    {
                        PNR = b.PNR,
                        YolcuAdSoyad = (b.Yolcu != null ? (b.Yolcu.Ad + " " + b.Yolcu.Soyad) : "Bilinmiyor"),
                        Telefon = tel,
                        Email = email,
                        Nereden = nereden,
                        Nereye = nereye,
                        Ucret = b.BiletFiyati,
                        AlisTarihi = b.AlisTarihi
                    });
                }

                // Sefer tarih+saat
                var sefer = db.Sefer.Where(s => s.SeferID == seferID).Select(s => new { s.BaslangicTarihi, s.KalkisZamani }).FirstOrDefault();

                return Json(new
                {
                    success = true,
                    seferID = seferID,
                    seferTarih = sefer != null ? sefer.BaslangicTarihi.ToString("dd.MM.yyyy") : "",
                    seferSaat = sefer != null ? sefer.KalkisZamani.ToString(@"hh\:mm") : "",
                    koltukNo = koltukNo,
                    count = matches.Count,
                    data = matches
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        private static List<int> ParseSeatNumbers(string koltukNo)
        {
            var result = new List<int>();
            if (string.IsNullOrWhiteSpace(koltukNo)) return result;

            // Kabul edilen formatlar:
            // - "5,6,7"
            // - "5;6;7"
            // - "5 6 7"
            // - "5-7" (range)
            var parts = koltukNo.Split(new[] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var raw in parts)
            {
                var p = raw.Trim();
                if (p.Length == 0) continue;

                // Range desteği: "5-7"
                if (p.Contains("-"))
                {
                    var rp = p.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
                    if (rp.Length == 2 && int.TryParse(rp[0].Trim(), out var a) && int.TryParse(rp[1].Trim(), out var b))
                    {
                        if (a > b) { var t = a; a = b; b = t; }
                        // güvenli limit
                        a = Math.Max(1, a);
                        b = Math.Min(200, b);
                        for (int i = a; i <= b; i++)
                            result.Add(i);
                        continue;
                    }
                }

                if (int.TryParse(p, out var n))
                    result.Add(n);
            }
            return result;
        }

        private static (int sol, int sag) ParseKoltukDuzeni(string koltukDuzeni)
        {
            // Beklenen örnekler: "2+1", "2+2"
            try
            {
                var s = (koltukDuzeni ?? "").Trim();
                if (string.IsNullOrWhiteSpace(s)) return (2, 2);

                var parts = s.Split('+');
                if (parts.Length == 2 && int.TryParse(parts[0].Trim(), out var left) && int.TryParse(parts[1].Trim(), out var right))
                {
                    left = Math.Max(1, Math.Min(3, left));
                    right = Math.Max(1, Math.Min(3, right));
                    return (left, right);
                }
            }
            catch { /* ignore */ }
            return (2, 2);
        }

        // POST: BiletEkle - AJAX ile yeni bilet ekleme (Admin/Modal işlemi)
        [HttpPost] // AJAX POST isteği
        public JsonResult BiletEkle(int YolcuID, int SeferID, string KoltukNo, decimal BiletFiyati, 
                                   int BaslangicSehirID, int VarisSehirID, bool BiletDurumu)
        {
            // Bu metod admin panelindeki modal formdan çağrılır
            // JsonResult döndürür (AJAX response)
            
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

                // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının seferlerine bilet ekleyebilir
                if (rol == "FirmaYetkili")
                {
                    var kullaniciFirmaID = (int)Session["FirmaID"];
                    var sefer = db.Sefer.FirstOrDefault(s => s.SeferID == SeferID);
                    if (sefer != null && sefer.Otobus.FirmaID != kullaniciFirmaID)
                    {
                        return Json(new { success = false, message = "Sadece kendi firmanızın seferlerine bilet ekleyebilirsiniz." });
                    }
                }

                // PNR oluştur (AnasayfaController'daki aynı mantık)
                string pnr = GeneratePNR();
                
                // Yeni bilet entity'si oluştur
                var yeniBilet = new Bilet
                {
                    SeferID = SeferID,                    // Dropdown'dan seçilen sefer
                    YolcuID = YolcuID,                    // Dropdown'dan seçilen yolcu
                    KoltukNo = KoltukNo,                  // Manuel girilen koltuk numarası
                    BiletFiyati = BiletFiyati,            // Manuel girilen fiyat
                    BaslangicSehirID = BaslangicSehirID,  // Dropdown'dan seçilen başlangıç şehri
                    VarisSehirID = VarisSehirID,          // Dropdown'dan seçilen varış şehri
                    BiletDurumu = BiletDurumu,            // Checkbox'tan gelen aktif/pasif durumu
                    AlisTarihi = DateTime.Now,            // Şu anki tarih
                    PNR = pnr                             // Oluşturulan PNR
                };
                
                // Veritabanına kaydet
                db.Bilet.Add(yeniBilet);
                db.SaveChanges();
                
                // AJAX success response
                return Json(new { success = true, message = "Bilet başarıyla eklendi. PNR: " + pnr });
            }
            catch (Exception ex)
            {
                // AJAX error response
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
        
        [HttpPost]
        public JsonResult BiletGuncelle(int BiletID, int YolcuID, int SeferID, string KoltukNo, 
                                       decimal BiletFiyati, int BaslangicSehirID, int VarisSehirID, bool BiletDurumu)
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

                var bilet = db.Bilet.Find(BiletID);
                if (bilet != null)
                {
                    // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının biletlerini düzenleyebilir
                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        var biletSeferi = db.Sefer.FirstOrDefault(s => s.SeferID == bilet.SeferID);
                        if (biletSeferi != null && biletSeferi.Otobus.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın biletlerini düzenleyebilirsiniz." });
                        }

                        // Yeni sefer de aynı firmada mı kontrol et
                        var yeniSefer = db.Sefer.FirstOrDefault(s => s.SeferID == SeferID);
                        if (yeniSefer != null && yeniSefer.Otobus.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Bileti başka firmaya transfer edemezsiniz." });
                        }
                    }

                    bilet.YolcuID = YolcuID;
                    bilet.SeferID = SeferID;
                    bilet.KoltukNo = KoltukNo;
                    bilet.BiletFiyati = BiletFiyati;
                    bilet.BaslangicSehirID = BaslangicSehirID;
                    bilet.VarisSehirID = VarisSehirID;
                    bilet.BiletDurumu = BiletDurumu;
                    
                    db.SaveChanges();
                    return Json(new { success = true, message = "Bilet başarıyla güncellendi." });
                }
                
                return Json(new { success = false, message = "Bilet bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
        
        [HttpPost]
        public JsonResult BiletSil(int BiletID)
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

                var bilet = db.Bilet.Find(BiletID);
                if (bilet != null)
                {
                    // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının biletlerini silebilir
                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        var biletSeferi = db.Sefer.FirstOrDefault(s => s.SeferID == bilet.SeferID);
                        if (biletSeferi != null && biletSeferi.Otobus.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın biletlerini silebilirsiniz." });
                        }
                    }

                    db.Bilet.Remove(bilet);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Bilet başarıyla silindi." });
                }
                
                return Json(new { success = false, message = "Bilet bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
        
        [HttpGet]
        public JsonResult BiletDetay(int BiletID)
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

                var biletDetay = db.BiletBilgileriDetayliListeleme2()
                    .FirstOrDefault(b => b.BiletID == BiletID);
                
                if (biletDetay != null)
                {
                    // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının biletlerini görebilir
                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        var biletSeferi = db.Sefer.FirstOrDefault(s => s.SeferID == biletDetay.SeferID);
                        if (biletSeferi != null && biletSeferi.Otobus.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Bu bilet bilgilerine erişim yetkiniz bulunmamaktadır." }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    return Json(new { success = true, data = biletDetay }, JsonRequestBehavior.AllowGet);
                }
                
                return Json(new { success = false, message = "Bilet bulunamadı." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        
        [HttpGet]
        public JsonResult SeferGuzergahGetir(int SeferID)
        {
            try
            {
                var sefer = db.Sefer.Find(SeferID);
                if (sefer != null)
                {
                    return Json(new { success = true, guzergahID = sefer.GuzergahID }, JsonRequestBehavior.AllowGet);
                }
                
                return Json(new { success = false, message = "Sefer bulunamadı." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        
        [HttpGet]
        public JsonResult SehirFiyatiHesapla(int BaslangicSehirID, int VarisSehirID, int GuzergahID)
        {
            try
            {
                // Debug bilgileri
                System.Diagnostics.Debug.WriteLine($"SehirFiyatiHesapla çağrıldı: Başlangıç={BaslangicSehirID}, Varış={VarisSehirID}, Güzergah={GuzergahID}");
                
                // Manuel fiyat hesaplama (TARİH KONTROLÜ OLMADAN)
                decimal toplamFiyat = 0;
                int mevcutSehirID = BaslangicSehirID;
                
                while (mevcutSehirID != VarisSehirID)
                {
                    // Sonraki şehri bul
                    var sonrakiSehir = (from gs1 in db.GuzergahSehirleri
                                       join gs2 in db.GuzergahSehirleri on gs1.GuzergahID equals gs2.GuzergahID
                                       where gs1.GuzergahID == GuzergahID 
                                       && gs1.SehirID == mevcutSehirID
                                       && gs2.SiraNo == gs1.SiraNo + 1
                                       select gs2.SehirID).FirstOrDefault();
                    
                    if (sonrakiSehir == 0 || sonrakiSehir > VarisSehirID)
                        break;
                    
                    // Bu iki şehir arasındaki fiyatı al (TARİH KONTROLÜ YOK)
                    var fiyat = (from sf in db.SehirFiyat
                                where sf.BaslangicSehirID == mevcutSehirID 
                                && sf.VarisSehirID == sonrakiSehir
                                select sf.Fiyat).FirstOrDefault();
                    
                    System.Diagnostics.Debug.WriteLine($"Şehir {mevcutSehirID} -> {sonrakiSehir}: Fiyat = {fiyat}");
                    
                    if (fiyat > 0)
                    {
                        toplamFiyat += fiyat;
                    }
                    mevcutSehirID = sonrakiSehir;
                }
                
                System.Diagnostics.Debug.WriteLine($"Manuel hesaplanan fiyat: {toplamFiyat}");
                
                if (toplamFiyat > 0)
                {
                    return Json(new { success = true, fiyat = toplamFiyat }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, message = "Fiyat hesaplanamadı" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SehirFiyatiHesapla hatası: {ex.Message}");
                return Json(new { success = false, message = "Hata: " + ex.Message + " | Inner: " + (ex.InnerException?.Message ?? "Yok") }, JsonRequestBehavior.AllowGet);
            }
        }
        
        [HttpPost]
        public JsonResult BiletFiyatlariniGuncelle()
        {
            try
            {
                var biletler = db.Bilet.ToList();
                int guncellenenSayisi = 0;
                
                foreach (var bilet in biletler)
                {
                    try
                    {
                        // Sefer bilgilerinden güzergah ID'sini al
                        var sefer = db.Sefer.Find(bilet.SeferID);
                        if (sefer != null)
                        {
                            // Debug bilgileri
                            var debugInfo = $"BiletID: {bilet.BiletID}, Başlangıç: {bilet.BaslangicSehirID}, Varış: {bilet.VarisSehirID}, Güzergah: {sefer.GuzergahID}";
                            
                            // Manuel fiyat hesaplama (TARİH KONTROLÜ OLMADAN)
                            decimal toplamFiyat = 0;
                            int mevcutSehirID = bilet.BaslangicSehirID;
                            
                            while (mevcutSehirID != bilet.VarisSehirID)
                            {
                                // Sonraki şehri bul
                                var sonrakiSehir = (from gs1 in db.GuzergahSehirleri
                                                   join gs2 in db.GuzergahSehirleri on gs1.GuzergahID equals gs2.GuzergahID
                                                   where gs1.GuzergahID == sefer.GuzergahID 
                                                   && gs1.SehirID == mevcutSehirID
                                                   && gs2.SiraNo == gs1.SiraNo + 1
                                                   select gs2.SehirID).FirstOrDefault();
                                
                                if (sonrakiSehir == 0 || sonrakiSehir > bilet.VarisSehirID)
                                    break;
                                
                                // Bu iki şehir arasındaki fiyatı al (TARİH KONTROLÜ YOK)
                                var fiyat = (from sf in db.SehirFiyat
                                            where sf.BaslangicSehirID == mevcutSehirID 
                                            && sf.VarisSehirID == sonrakiSehir
                                            select sf.Fiyat).FirstOrDefault();
                                
                                if (fiyat > 0)
                                {
                                    toplamFiyat += fiyat;
                                }
                                mevcutSehirID = sonrakiSehir;
                            }
                            
                            // Eski fiyatı sıfırla ve yeni fiyatı ata
                            bilet.BiletFiyati = toplamFiyat;
                            guncellenenSayisi++;
                            
                            System.Diagnostics.Debug.WriteLine($"Bilet {bilet.BiletID} fiyatı güncellendi: {toplamFiyat}");
                        }
                    }
                    catch (Exception innerEx)
                    {
                        // Her bilet için ayrı hata yakala
                        System.Diagnostics.Debug.WriteLine($"Bilet {bilet.BiletID} için hata: {innerEx.Message}");
                    }
                }
                
                db.SaveChanges();
                
                return Json(new { success = true, message = $"{guncellenenSayisi} bilet fiyatı güncellendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message + " | Inner: " + (ex.InnerException?.Message ?? "Yok") });
            }
        }
        
        [HttpPost]
        public JsonResult BiletFiyatlariniSifirlaVeGuncelle()
        {
            try
            {
                var biletler = db.Bilet.ToList();
                int guncellenenSayisi = 0;
                
                foreach (var bilet in biletler)
                {
                    try
                    {
                        // Sefer bilgilerinden güzergah ID'sini al
                        var sefer = db.Sefer.Find(bilet.SeferID);
                        if (sefer != null)
                        {
                            // Manuel fiyat hesaplama (TARİH KONTROLÜ OLMADAN)
                            decimal toplamFiyat = 0;
                            int mevcutSehirID = bilet.BaslangicSehirID;
                            
                            while (mevcutSehirID != bilet.VarisSehirID)
                            {
                                // Sonraki şehri bul
                                var sonrakiSehir = (from gs1 in db.GuzergahSehirleri
                                                   join gs2 in db.GuzergahSehirleri on gs1.GuzergahID equals gs2.GuzergahID
                                                   where gs1.GuzergahID == sefer.GuzergahID 
                                                   && gs1.SehirID == mevcutSehirID
                                                   && gs2.SiraNo == gs1.SiraNo + 1
                                                   select gs2.SehirID).FirstOrDefault();
                                
                                if (sonrakiSehir == 0 || sonrakiSehir > bilet.VarisSehirID)
                                    break;
                                
                                // Bu iki şehir arasındaki fiyatı al (TARİH KONTROLÜ YOK)
                                var fiyat = (from sf in db.SehirFiyat
                                            where sf.BaslangicSehirID == mevcutSehirID 
                                            && sf.VarisSehirID == sonrakiSehir
                                            select sf.Fiyat).FirstOrDefault();
                                
                                System.Diagnostics.Debug.WriteLine($"Bilet {bilet.BiletID}: Şehir {mevcutSehirID} -> {sonrakiSehir}: Fiyat = {fiyat}");
                                
                                if (fiyat > 0)
                                {
                                    toplamFiyat += fiyat;
                                }
                                mevcutSehirID = sonrakiSehir;
                            }
                            
                            // Fiyatı güncelle (0 olsa bile)
                            bilet.BiletFiyati = toplamFiyat;
                            guncellenenSayisi++;
                            
                            System.Diagnostics.Debug.WriteLine($"Bilet {bilet.BiletID}: Eski={bilet.BiletFiyati}, Yeni={toplamFiyat}");
                        }
                    }
                    catch (Exception innerEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Bilet {bilet.BiletID} için hata: {innerEx.Message}");
                    }
                }
                
                db.SaveChanges();
                
                return Json(new { success = true, message = $"{guncellenenSayisi} bilet fiyatı sıfırlandı ve yeniden hesaplandı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message + " | Inner: " + (ex.InnerException?.Message ?? "Yok") });
            }
        }
        
        // PRIVATE: GeneratePNR - PNR oluşturma (AnasayfaController ile aynı mantık)
        private string GeneratePNR()
        {
            // 9 haneli rastgele PNR oluştur (Admin paneli bilet ekleme için)
            // AnasayfaController'daki GeneratePNR ile aynı algoritmayı kullanır
            Random random = new Random();
            string pnr = "";
            for (int i = 0; i < 9; i++)
            {
                pnr += random.Next(0, 10).ToString();  // 0-9 arası rastgele sayı
            }
            return pnr; // Örnek: "847392615"
        }
        
        /*
         * DİĞER METODLAR (Detaylı açıklama eklenmedi - CRUD işlemleri):
         * 
         * - BiletGuncelle(BiletID, ...): Mevcut bilet bilgilerini günceller (AJAX)
         * - BiletSil(BiletID): Bilet kaydını siler (AJAX)
         * - BiletDetaylariniGetir(BiletID): Bilet detaylarını modal için getirir (AJAX)
         * 
         * Tüm bu metodlar JsonResult döndürür ve admin panelindeki AJAX çağrıları içindir.
         * Normal kullanıcı bilet işlemleri AnasayfaController'da yapılır.
         */
    }
}
