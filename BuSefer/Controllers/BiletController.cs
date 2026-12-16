using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BuSefer.Infrastructure;
using BuSefer;
using BuSefer.Models;
using System.Data.Entity;

namespace BuSefer.Controllers
{
    /*
     * BİLET CONTROLLER - Panel tarafı bilet işlemleri (Admin, firma yöneticisi, yazıhane)
     *
     * 1. LİSTE (Index): Seferler doluluk, gelir ve yolcu sayısıyla listelenir; firma kullanıcıları
     *    yalnızca kendi firmasının seferlerini görür.
     * 2. KOLTUK GÖRÜNÜMÜ (SeferKoltukGorunumu, KoltukDetay): Seçilen seferin koltuk planı ve
     *    dolu koltuğun hangi durak arasında kimde olduğu (_SeferKoltukGorunumu partial'ı).
     * 3. GİŞE SATIŞI (GiseSatisBilgi, GiseFiyat, GiseSatis): Yazıhane/yönetici boş koltuğa elden bilet
     *    keser. Fiyat sunucuda hesaplanır, "ücret tahsil edildi" onayı zorunludur, satış kanalı "Gişe" yazılır.
     * 4. DÜZENLEME / SİLME (BiletGuncelle, BiletDetay, BiletSil).
     * 5. FİYAT YARDIMCILARI (SeferGuzergahGetir, SehirFiyatiHesapla) ve Admin bakım işlemleri
     *    (BiletFiyatlariniGuncelle, BiletFiyatlariniSifirlaVeGuncelle).
     *
     * Tüm POST istekleri global CSRF filtresinden geçer (Infrastructure/Guvenlik.cs).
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
            if (rol != "Admin" && rol != "FirmaYetkili" && rol != "Yazihane")
            {
                // Diğer rolleri kendi panellerine yönlendir
                if (rol == "Kullanici")
                    return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            // Firma yetkili için: "Bilet tek başına listelenmez" -> Firma → Sefer → Otobüs → Koltuk
            if (rol == "FirmaYetkili" || rol == "Yazihane")
            {
                var firmaID = (int)Session["FirmaID"];

                // Firma'nın seferleri (yakın tarihliler öncelikli)
                var seferler = (from s in db.Sefer
                                join o in db.Otobus on s.OtobusID equals o.OtobusID
                                join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                                join om in db.OtobusModel on o.ModelID equals om.ModelID
                                where o.FirmaID == firmaID && s.Durum == 1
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
            var seferListesi = db.Sefer.Where(s => s.Durum == 1).ToList();
            
            // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının seferlerini göster
            if (rol == "FirmaYetkili" || rol == "Yazihane")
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
            if (rol != "Admin" && rol != "FirmaYetkili" && rol != "Yazihane")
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

            if (rol == "FirmaYetkili" || rol == "Yazihane")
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

        // ===================== GİŞE (YAZIHANE) SATIŞI =====================
        // Yazıhane / firma yöneticisi koltuk planından boş koltuğa tıklayıp yolcu bilgileriyle bilet keser.
        // Ücret sunucuda hesaplanır, ödeme "tahsil edildi" olarak Odeme tablosuna yazılır.

        private string GiseYetkiHatasi(Sefer sefer)
        {
            if (Session["KullaniciID"] == null) return "Oturum süresi dolmuş. Lütfen tekrar giriş yapın.";
            var rol = Session["Rol"] as string;
            if (rol != "Admin" && rol != "FirmaYetkili" && rol != "Yazihane") return "Bu işlem için yetkiniz bulunmamaktadır.";
            if (sefer == null) return "Sefer bulunamadı.";
            if (rol != "Admin")
            {
                var firmaId = Session["FirmaID"] as int?;
                if (!firmaId.HasValue || sefer.Otobus == null || sefer.Otobus.FirmaID != firmaId.Value) return "Sefer bulunamadı.";
            }
            return null;
        }

        private string GiseSatisKapaliMi(Sefer sefer)
        {
            if (sefer.Durum != SeferDurumlari.Aktif) return "Bu sefer aktif değil (iptal edilmiş veya tamamlanmış); bilet kesilemez.";
            if (SeferPlanlayici.KalkisZamani(sefer) <= DateTime.Now) return "Bu sefer kalkmış; bilet kesilemez.";
            return null;
        }

        // GİŞE: Satış penceresi açılırken seferin durak listesini döner (biniş/iniş seçimleri için).
        [HttpGet]
        public JsonResult GiseSatisBilgi(int seferID)
        {
            var sefer = db.Sefer.Find(seferID);
            var hata = GiseYetkiHatasi(sefer) ?? GiseSatisKapaliMi(sefer);
            if (hata != null) return Json(new { success = false, message = hata }, JsonRequestBehavior.AllowGet);

            var duraklar = FiyatServisi.Duraklar(db, sefer.GuzergahID);
            var adlar = db.Sehirler.Where(s => duraklar.Contains(s.SehirID)).ToDictionary(s => s.SehirID, s => s.Sehir);
            return Json(new
            {
                success = true,
                duraklar = duraklar.Select(id => new { id, ad = adlar.ContainsKey(id) ? adlar[id] : id.ToString() }).ToList()
            }, JsonRequestBehavior.AllowGet);
        }

        // GİŞE: Seçilen biniş-iniş durakları için bilet ücretini hesaplar (fiyat her zaman sunucuda hesaplanır).
        [HttpGet]
        public JsonResult GiseFiyat(int seferID, int bas, int son)
        {
            var sefer = db.Sefer.Find(seferID);
            var hata = GiseYetkiHatasi(sefer);
            if (hata != null) return Json(new { success = false, message = hata }, JsonRequestBehavior.AllowGet);
            decimal fiyat; string fHata;
            if (!FiyatServisi.YolculukFiyati(db, FiyatServisi.Duraklar(db, sefer.GuzergahID), bas, son, sefer.Otobus.FirmaID, DateTime.Now, out fiyat, out fHata))
                return Json(new { success = false, message = fHata }, JsonRequestBehavior.AllowGet);
            return Json(new { success = true, fiyat }, JsonRequestBehavior.AllowGet);
        }

        // GİŞE: Yazıhane/yönetici yolcuya elden bilet keser. Yolcu, bilet ve ödeme kaydı tek işlemde (transaction) oluşur;
        // "ücret tahsil edildi" onayı olmadan bilet kesilmez, koltuk çakışması KoltukServisi ile kontrol edilir.
        [HttpPost]
        public JsonResult GiseSatis(int SeferID, string KoltukNo, int BaslangicSehirID, int VarisSehirID,
                                    string Ad, string Soyad, string TCNo, string Telefon, string Cinsiyet,
                                    string OdemeTipi, bool Tahsil = false, string KuponKodu = null)
        {
            try
            {
                var sefer = db.Sefer.Find(SeferID);
                var hata = GiseYetkiHatasi(sefer) ?? GiseSatisKapaliMi(sefer);
                if (hata != null) return Json(new { success = false, message = hata });

                Ad = (Ad ?? "").Trim(); Soyad = (Soyad ?? "").Trim(); TCNo = (TCNo ?? "").Trim();
                if (!GirdiDogrulama.AdGecerli(Ad)) return Json(new { success = false, message = "Ad 2-50 karakter olmalı ve sadece harf içermelidir." });
                if (!GirdiDogrulama.AdGecerli(Soyad)) return Json(new { success = false, message = "Soyad 2-50 karakter olmalı ve sadece harf içermelidir." });
                if (!GirdiDogrulama.TcGecerli(TCNo)) return Json(new { success = false, message = "T.C. kimlik no 11 haneli rakam olmalı." });
                var tel = GirdiDogrulama.TelefonNormal(Telefon);
                if (!(tel.Length == 11 && tel.StartsWith("05"))) return Json(new { success = false, message = "Telefon numarası 05XX XXX XX XX biçiminde olmalıdır." });
                if (Cinsiyet != "0" && Cinsiyet != "1") return Json(new { success = false, message = "Yolcunun cinsiyetini seçin." });
                var odemeTipleri = new[] { "Nakit", "Kredi Kartı (POS)", "Havale/EFT" };
                if (!odemeTipleri.Contains(OdemeTipi)) return Json(new { success = false, message = "Ödeme şeklini seçin." });
                if (!Tahsil) return Json(new { success = false, message = "Ücretin tahsil edildiğini onaylayın." });

                List<int> koltuklar;
                var koltukHata = KoltukServisi.Dogrula(db, sefer, KoltukNo, BaslangicSehirID, VarisSehirID, null, out koltuklar);
                if (koltukHata != null) return Json(new { success = false, message = koltukHata });
                if (koltuklar.Count != 1) return Json(new { success = false, message = "Gişede her bilet tek koltuk için kesilir." });

                decimal fiyat; string fHata;
                if (!FiyatServisi.YolculukFiyati(db, FiyatServisi.Duraklar(db, sefer.GuzergahID), BaslangicSehirID, VarisSehirID,
                        sefer.Otobus.FirmaID, DateTime.Now, out fiyat, out fHata))
                    return Json(new { success = false, message = "Bilet fiyatı hesaplanamadı: " + fHata });

                var indirim = IndirimServisi.Uygula(db, sefer.Otobus.FirmaID, fiyat, KuponKodu, TCNo, null);
                if (!string.IsNullOrWhiteSpace(KuponKodu) && indirim.KuponHatasi != null)
                    return Json(new { success = false, message = indirim.KuponHatasi });

                using (var tx = db.Database.BeginTransaction())
                {
                    var yolcu = new Yolcu { Ad = Ad, Soyad = Soyad, TCNo = TCNo, Telefon = tel, Cinsiyet = Cinsiyet };
                    db.Yolcu.Add(yolcu);
                    db.SaveChanges();

                    var bilet = new Bilet
                    {
                        SeferID = SeferID,
                        YolcuID = yolcu.YolcuID,
                        KoltukNo = koltuklar[0].ToString(),
                        BiletFiyati = indirim.Odenecek,
                        BaslangicSehirID = BaslangicSehirID,
                        VarisSehirID = VarisSehirID,
                        BiletDurumu = true,
                        AlisTarihi = DateTime.Now,
                        PNR = PnrUretici.Uret(db)
                    };
                    db.Bilet.Add(bilet);
                    db.SaveChanges();
                    IndirimServisi.BileteIsle(db, bilet.BiletID, indirim);

                    db.Odeme.Add(new Odeme
                    {
                        BiletID = bilet.BiletID,
                        OdemeTipi = OdemeTipi,
                        OdemeTarihi = DateTime.Now,
                        OdemeTutari = indirim.Odenecek,
                        OdemeYapanID = (int)Session["KullaniciID"],
                        OdemeYapanTip = (Session["Rol"] as string) == "Yazihane" ? "Yazıhane" : "Yetkili"
                    });
                    db.SaveChanges();
                    db.Database.ExecuteSqlCommand("UPDATE dbo.Bilet SET SatisKanali = N'Gişe' WHERE BiletID = @p0", bilet.BiletID);
                    tx.Commit();

                    var ek = indirim.Indirim > 0 ? " (" + indirim.Aciklama + " uygulandı, -" + indirim.Indirim.ToString("N2") + " ₺)" : "";
                    return Json(new
                    {
                        success = true,
                        pnr = bilet.PNR,
                        message = "Bilet kesildi. PNR: " + bilet.PNR + " · Koltuk " + bilet.KoltukNo + " · " + indirim.Odenecek.ToString("N2") + " ₺ " + OdemeTipi.ToLower(new System.Globalization.CultureInfo("tr-TR")) + " olarak tahsil edildi" + ek + "."
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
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
                if (rol != "Admin" && rol != "FirmaYetkili" && rol != "Yazihane")
                    return Json(new { success = false, message = "Yetkisiz." }, JsonRequestBehavior.AllowGet);

                if (rol == "FirmaYetkili" || rol == "Yazihane")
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
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) }, JsonRequestBehavior.AllowGet);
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
                                   int BaslangicSehirID, int VarisSehirID, bool BiletDurumu, string KuponKodu = null)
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
                if (rol != "Admin" && rol != "FirmaYetkili" && rol != "Yazihane")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının seferlerine bilet ekleyebilir
                if (rol == "FirmaYetkili" || rol == "Yazihane")
                {
                    var kullaniciFirmaID = (int)Session["FirmaID"];
                    var sefer = db.Sefer.FirstOrDefault(s => s.SeferID == SeferID);
                    if (sefer != null && sefer.Otobus.FirmaID != kullaniciFirmaID)
                    {
                        return Json(new { success = false, message = "Sadece kendi firmanızın seferlerine bilet ekleyebilirsiniz." });
                    }
                }

                var hedefSefer = db.Sefer.Find(SeferID);
                if (hedefSefer == null || hedefSefer.Durum != 1)
                    return Json(new { success = false, message = "Bu sefer aktif değil (iptal edilmiş veya tamamlanmış); bilet kesilemez." });
                if (BuSefer.Infrastructure.SeferPlanlayici.KalkisZamani(hedefSefer) < DateTime.Now)
                    return Json(new { success = false, message = "Bu sefer kalkmış; bilet kesilemez." });
                if (db.Yolcu.Find(YolcuID) == null)
                    return Json(new { success = false, message = "Yolcu seçin." });
                if (BiletFiyati <= 0)
                    return Json(new { success = false, message = "Bilet fiyatı 0'dan büyük olmalı." });

                // Koltuk: otobüste var mı, bu yolculuk aralığında dolu mu
                List<int> koltuklar;
                var koltukHata = BuSefer.Infrastructure.KoltukServisi.Dogrula(db, hedefSefer, KoltukNo, BaslangicSehirID, VarisSehirID, null, out koltuklar);
                if (koltukHata != null)
                    return Json(new { success = false, message = koltukHata });
                KoltukNo = string.Join(",", koltuklar);

                // İndirim: sadık yolcu kuralı veya kupon (büyük olan); geçersiz kupon satışı durdurur
                var indirim = BuSefer.Infrastructure.IndirimServisi.Uygula(db, hedefSefer.Otobus.FirmaID, BiletFiyati, KuponKodu,
                    db.Yolcu.Find(YolcuID)?.TCNo, YolcuID);
                if (!string.IsNullOrWhiteSpace(KuponKodu) && indirim.KuponHatasi != null)
                    return Json(new { success = false, message = indirim.KuponHatasi + " Kuponu silip tekrar deneyin." });
                BiletFiyati = indirim.Odenecek;

                // PNR oluştur (AnasayfaController'daki aynı mantık)
                string pnr = BuSefer.Infrastructure.PnrUretici.Uret(db);
                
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
                BuSefer.Infrastructure.IndirimServisi.BileteIsle(db, yeniBilet.BiletID, indirim);
                
                // AJAX success response
                var ek = indirim.Indirim > 0 ? " İndirim: " + indirim.Aciklama + ", -" + indirim.Indirim.ToString("N2") + " ₺, ödenen " + BiletFiyati.ToString("N2") + " ₺." : "";
                return Json(new { success = true, message = "Bilet başarıyla eklendi. PNR: " + pnr + "." + ek });
            }
            catch (Exception ex)
            {
                // AJAX error response
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
        
        // Mevcut bir biletin koltuk/segment/fiyat bilgilerini günceller (Admin veya bilet firmasının yöneticisi).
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
                if (rol != "Admin" && rol != "FirmaYetkili" && rol != "Yazihane")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                var bilet = db.Bilet.Find(BiletID);
                if (bilet != null)
                {
                    // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının biletlerini düzenleyebilir
                    if (rol == "FirmaYetkili" || rol == "Yazihane")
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

                    // Koltuk kontrolü (bu biletin kendisi hariç); aktif olmayacaksa koltuk tutulmaz
                    if (BiletDurumu)
                    {
                        var hedef = db.Sefer.Find(SeferID);
                        if (hedef == null) return Json(new { success = false, message = "Sefer bulunamadı." });
                        if (hedef.Durum != 1 && (hedef.SeferID != bilet.SeferID || !bilet.BiletDurumu))
                            return Json(new { success = false, message = "Hedef sefer aktif değil." });
                        List<int> koltuklar;
                        var koltukHata = BuSefer.Infrastructure.KoltukServisi.Dogrula(db, hedef, KoltukNo, BaslangicSehirID, VarisSehirID, bilet.BiletID, out koltuklar);
                        if (koltukHata != null) return Json(new { success = false, message = koltukHata });
                        KoltukNo = string.Join(",", koltuklar);
                    }
                    if (BiletFiyati < 0) return Json(new { success = false, message = "Bilet fiyatı negatif olamaz." });
                    if (bilet.BiletDurumu && !BiletDurumu && bilet.IptalTarihi == null)
                    {
                        bilet.IptalTarihi = DateTime.Now;
                        if (string.IsNullOrEmpty(bilet.IptalNedeni)) bilet.IptalNedeni = "Bilet yönetiminden pasif yapıldı";
                    }
                    else if (BiletDurumu) { bilet.IptalTarihi = null; bilet.IptalNedeni = null; }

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
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
        
        // Bileti kalıcı olarak siler (yalnızca Admin / firma yöneticisi).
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

                    // Kayıt silinmez: iptal edilir, koltuk boşa çıkar, iptal geçmişi raporlarda kalır
                    if (!bilet.BiletDurumu)
                        return Json(new { success = false, message = "Bu bilet zaten iptal edilmiş." });
                    bilet.BiletDurumu = false;
                    bilet.IptalTarihi = DateTime.Now;
                    bilet.IptalNedeni = "Bilet yönetiminden iptal edildi (" + rol + ")";
                    db.SaveChanges();
                    return Json(new { success = true, message = "Bilet iptal edildi, koltuk boşa çıktı. PNR: " + bilet.PNR });
                }
                
                return Json(new { success = false, message = "Bilet bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
        
        // Tek bir biletin ayrıntılarını JSON olarak döner (düzenleme penceresini doldurmak için).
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
                if (rol != "Admin" && rol != "FirmaYetkili" && rol != "Yazihane")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." }, JsonRequestBehavior.AllowGet);
                }

                var biletDetay = db.BiletBilgileriDetayliListeleme2()
                    .FirstOrDefault(b => b.BiletID == BiletID);
                
                if (biletDetay != null)
                {
                    // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının biletlerini görebilir
                    if (rol == "FirmaYetkili" || rol == "Yazihane")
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
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) }, JsonRequestBehavior.AllowGet);
            }
        }
        
        // Seferin güzergahındaki şehirleri sırasıyla döner; kullanıcı yalnızca kendi firmasının seferini sorgulayabilir.
        [HttpGet]
        public JsonResult SeferGuzergahGetir(int SeferID)
        {
            // GÜVENLİK: Giriş + Admin veya firma Yöneticisi
            var rolKontrol = Session["Rol"] as string;
            if (Session["KullaniciID"] == null || (rolKontrol != "Admin" && rolKontrol != "FirmaYetkili" && rolKontrol != "Yazihane"))
                return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." }, JsonRequestBehavior.AllowGet);

            try
            {
                var sefer = db.Sefer.Find(SeferID);
                if (sefer != null)
                {
                    // Firma kullanıcıları yalnızca kendi firmalarının seferini sorgulayabilir
                    if (rolKontrol != "Admin")
                    {
                        var firmaId = Session["FirmaID"] as int?;
                        var otobus = db.Otobus.Find(sefer.OtobusID);
                        if (!firmaId.HasValue || otobus == null || otobus.FirmaID != firmaId.Value)
                            return Json(new { success = false, message = "Sefer bulunamadı." }, JsonRequestBehavior.AllowGet);
                    }
                    return Json(new { success = true, guzergahID = sefer.GuzergahID }, JsonRequestBehavior.AllowGet);
                }
                
                return Json(new { success = false, message = "Sefer bulunamadı." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) }, JsonRequestBehavior.AllowGet);
            }
        }
        
        // Güzergah üzerindeki iki şehir arası bilet fiyatını hesaplar.
        [HttpGet]
        public JsonResult SehirFiyatiHesapla(int BaslangicSehirID, int VarisSehirID, int GuzergahID)
        {
            // GÜVENLİK: Giriş + Admin veya firma Yöneticisi
            var rolKontrol = Session["Rol"] as string;
            if (Session["KullaniciID"] == null || (rolKontrol != "Admin" && rolKontrol != "FirmaYetkili" && rolKontrol != "Yazihane"))
                return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." }, JsonRequestBehavior.AllowGet);

            try
            {
                // Firma: güzergahın sahibi (firma güzergahı) ya da oturumdaki firma
                var guz = db.Guzergah.Find(GuzergahID);
                int? firmaId = guz != null && guz.FirmaID.HasValue ? guz.FirmaID : (Session["FirmaID"] as int?);
                decimal toplamFiyat;
                string hata;
                if (BuSefer.Infrastructure.FiyatServisi.YolculukFiyati(db, BuSefer.Infrastructure.FiyatServisi.Duraklar(db, GuzergahID),
                        BaslangicSehirID, VarisSehirID, firmaId, DateTime.Now, out toplamFiyat, out hata))
                    return Json(new { success = true, fiyat = toplamFiyat }, JsonRequestBehavior.AllowGet);
                return Json(new { success = false, message = hata ?? "Fiyat hesaplanamadı" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) }, JsonRequestBehavior.AllowGet);
            }
        }
        
        // ADMIN BAKIM: Tüm biletlerin fiyatını güncel fiyat tablosuna göre yeniden hesaplar.
        [HttpPost]
        public JsonResult BiletFiyatlariniGuncelle()
        {
            // GÜVENLİK: Sadece Admin
            if (Session["KullaniciID"] == null || (Session["Rol"] as string) != "Admin")
                return Json(new { success = false, message = "Bu işlem için Admin yetkisi gerekir." });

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
                            
                        }
                    }
                    catch (Exception innerEx)
                    {
                        // Her bilet için ayrı hata yakala
                    }
                }
                
                db.SaveChanges();
                
                return Json(new { success = true, message = $"{guncellenenSayisi} bilet fiyatı güncellendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
        
        // ADMIN BAKIM: Bilet fiyatlarını sıfırlayıp baştan hesaplar (bozuk fiyatları düzeltmek için).
        [HttpPost]
        public JsonResult BiletFiyatlariniSifirlaVeGuncelle()
        {
            // GÜVENLİK: Sadece Admin
            if (Session["KullaniciID"] == null || (Session["Rol"] as string) != "Admin")
                return Json(new { success = false, message = "Bu işlem için Admin yetkisi gerekir." });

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
                                
                                
                                if (fiyat > 0)
                                {
                                    toplamFiyat += fiyat;
                                }
                                mevcutSehirID = sonrakiSehir;
                            }
                            
                            // Fiyatı güncelle (0 olsa bile)
                            bilet.BiletFiyati = toplamFiyat;
                            guncellenenSayisi++;
                            
                        }
                    }
                    catch (Exception innerEx)
                    {
                    }
                }
                
                db.SaveChanges();
                
                return Json(new { success = true, message = $"{guncellenenSayisi} bilet fiyatı sıfırlandı ve yeniden hesaplandı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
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
