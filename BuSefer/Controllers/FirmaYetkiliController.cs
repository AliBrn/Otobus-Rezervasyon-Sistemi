using BuSefer.Models;
using BuSefer.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BuSefer.Controllers
{
    /*
     * ===========================================
     * FIRMA YETKİLİ CONTROLLER - FİRMA YÖNETİM PANELİ
     * ===========================================
     * 
     * Bu controller firma yetkililerinin kendi firmalarını yönetmesi için kullanılır:
     * 
     * 1. FİRMA DASHBOARD:
     *    - Index(): Firma özel istatistikleri
     *    - Sadece kendi firmasına ait veriler (Session["FirmaID"] ile filtreleme)
     *    - Personel, otobüs, sefer istatistikleri
     * 
     * 2. PERSONEL YÖNETİMİ:
     *    - PersonelIndex(): Firma personel listesi
     *    - PersonelEkle(): Yeni personel ekleme (AJAX)
     *    - PersonelGuncelle(): Personel bilgileri güncelleme
     * 
     * 3. HARCAMA TAKİBİ:
     *    - PersonelHarcamaIndex(): Personel harcama listesi
     *    - Gelir/gider takibi ve raporlama
     * 
     * 4. YETKİ SINIRLAMALARI:
     *    - Sadece FirmaYetkili rolü erişebilir
     *    - Sadece kendi firmasının verilerini görebilir/düzenleyebilir
     *    - Session["FirmaID"] ile veri filtreleme
     * 
     * FARK: AdminController tüm firmaları görür, bu controller sadece kendi firmasını
     */
    public class FirmaYetkiliController : Controller
    {
        // Entity Framework veritabanı bağlantısı
        BuSeferEntities db = new BuSeferEntities();
        
        // GET: FirmaYetkili - Firma dashboard sayfası
        public ActionResult Index()
        {
            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: FirmaYetkili rolü var mı?
            var rol = Session["Rol"] as string;
            if (rol != "FirmaYetkili")
            {
                // Diğer rolleri kendi panellerine yönlendir
                if (rol == "Admin")
                    return RedirectToAction("Index", "Admin");
                if (rol == "Kullanici")
                    return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            // FIRMA ÖZEL VERİLERİ - Sadece kendi firmasının verileri
            // Session["FirmaID"] LoginController'da FirmaPersonel tablosundan set edilir
            var firmaID = (int)Session["FirmaID"];
            
            var model = new FirmaYetkiliDashboardViewModel
            {
                FirmaAdi = db.Firma.FirstOrDefault(f => f.FirmaID == firmaID)?.FirmaAdi,
                ToplamPersonel = db.FirmaPersonel.Count(p => p.FirmaID == firmaID && p.AktifMi),
                ToplamOtobus = db.Otobus.Count(o => o.FirmaID == firmaID),
                ToplamSefer = db.Sefer.Count(s => s.Otobus.FirmaID == firmaID),
                ToplamBilet = db.Bilet.Count(b => b.Sefer.Otobus.FirmaID == firmaID),
                ToplamHarcama = db.PersonelHarcama.Count(ph => ph.FirmaPersonel.FirmaID == firmaID)
            };

            // Zengin panel verileri
            var simdi = DateTime.Now;
            var ayBasi = new DateTime(simdi.Year, simdi.Month, 1);
            SeferPlanlayici.TamamlananlariKapat(db, firmaID);
            OtobusStatusService.RefreshUpcomingStatuses(db, firmaID);
            var filo = FiloServisi.Hesapla(db, firmaID, simdi);
            ViewBag.Filo = filo;

            var personel = db.FirmaPersonel.Where(p => p.FirmaID == firmaID && p.AktifMi).Select(p => p.YetkiTipi).ToList();
            ViewBag.YoneticiSayisi = personel.Count(t => t == YetkiTipleri.Yonetici);
            ViewBag.CalisanSayisi = personel.Count(t => t == YetkiTipleri.Calisan);
            ViewBag.SurucuSayisi = personel.Count(t => t == YetkiTipleri.Surucu);
            ViewBag.YazihaneSayisi = personel.Count(t => t == YetkiTipleri.Yazihane);

            var aktifSeferler = filo.Seferler.Where(s => s.Durum == SeferDurumlari.Aktif).ToList();
            ViewBag.Yolda = aktifSeferler.Count(s => s.Kalkis <= simdi && simdi < s.Varis);
            ViewBag.BugunKalkan = aktifSeferler.Count(s => s.Kalkis.Date == simdi.Date);
            ViewBag.YarinKalkan = aktifSeferler.Count(s => s.Kalkis.Date == simdi.Date.AddDays(1));
            ViewBag.Gelecek7Gun = aktifSeferler.Count(s => s.Kalkis > simdi && s.Kalkis <= simdi.AddDays(7));
            ViewBag.YaklasanSeferler = aktifSeferler.Where(s => s.Varis > simdi).OrderBy(s => s.Kalkis).Take(8).ToList();
            ViewBag.SoforsuzSefer = aktifSeferler.Count(s => s.Kalkis > simdi && !s.SurucuID.HasValue);
            ViewBag.Gecikmeli = aktifSeferler.Count(s => s.GecikmeDakika > 0 && s.Varis > simdi);

            var aylikBilet = db.Bilet.Where(b => b.Sefer.Otobus.FirmaID == firmaID && b.BiletDurumu && b.AlisTarihi >= ayBasi);
            ViewBag.AyBiletSayisi = aylikBilet.Count();
            ViewBag.AyGelir = aylikBilet.Select(b => (decimal?)b.BiletFiyati).Sum() ?? 0m;
            ViewBag.BekleyenAktarim = db.Bilet.Count(b => b.Sefer.Otobus.FirmaID == firmaID && b.BiletDurumu && b.Sefer.Durum == SeferDurumlari.Iptal);

            var harcamalar = db.PersonelHarcama.Where(h => h.FirmaPersonel.FirmaID == firmaID);
            ViewBag.AyHarcama = harcamalar.Where(h => h.Tarih >= ayBasi).Select(h => (decimal?)h.Tutar).Sum() ?? 0m;
            ViewBag.SonHarcamalar = (from h in harcamalar
                                     join k in db.Kullanici on h.FirmaPersonel.KullaniciID equals k.KullaniciID
                                     orderby h.Tarih descending, h.HarcamaID descending
                                     select new { h.Tarih, h.HarcamaTuru, h.Tutar, AdSoyad = k.Ad + " " + k.Soyad }).Take(5).ToList()
                                     .Select(x => new Tuple<DateTime, string, decimal, string>(x.Tarih, x.HarcamaTuru, x.Tutar, x.AdSoyad)).ToList();

            return View(model);
        }
        
        // Personel listesi: firma yöneticisi kendi personelini, Admin seçili firmanın personelini görür.
        public ActionResult PersonelIndex()
        {
            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: FirmaYetkili veya Admin rolü var mı?
            var rol = Session["Rol"] as string;
            if (rol != "FirmaYetkili" && rol != "Admin")
            {
                // Diğer rolleri kendi panellerine yönlendir
                if (rol == "Kullanici")
                    return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }
            int? firmaID = null;
            if (rol == "FirmaYetkili")
                firmaID = (int)Session["FirmaID"];
            
            // Personel listesi: SADECE aktif firmanın personeli (EF/LINQ ile güvenli filtre)
            var deger = db.FirmaPersonel
                .Where(fp => !firmaID.HasValue || fp.FirmaID == firmaID.Value)
                .Select(fp => new FirmaPersonelListItemViewModel
                {
                    PersonelID = fp.PersonelID,
                    FirmaID = fp.FirmaID,
                    FirmaAdi = fp.Firma.FirmaAdi,
                    KullaniciID = fp.KullaniciID,
                    AdSoyad = fp.Kullanici.Ad + " " + fp.Kullanici.Soyad,
                    Telefon = fp.Kullanici.Telefon,
                    YetkiTipi = fp.YetkiTipi,
                    YetkiTipiAciklama = fp.YetkiTipi == 1 ? "Yönetici" : (fp.YetkiTipi == 2 ? "Çalışan" : (fp.YetkiTipi == 3 ? "Sürücü" : (fp.YetkiTipi == 4 ? "Yazıhane" : "Bilinmiyor"))),
                    Maas = fp.Maas,
                    AktifMi = fp.AktifMi
                })
                .OrderByDescending(x => x.AktifMi)
                .ThenBy(x => x.AdSoyad)
                .ToList();

            // Aktif otobüsler (personel düzenlemede şoförün otobüsünü seçmek için)
            var otobusler = db.Otobus
                .Where(o => (o.Sil == true || o.Sil == null) && (!firmaID.HasValue || o.FirmaID == firmaID.Value))
                .Select(o => new { o.OtobusID, o.Plaka, o.FirmaID, o.SurucuID, FirmaAdi = o.Firma.FirmaAdi })
                .OrderBy(o => o.Plaka)
                .ToList();
            var adlar = deger.ToDictionary(x => x.PersonelID, x => x.AdSoyad);
            foreach (var p in deger)
            {
                var o = otobusler.FirstOrDefault(x => x.SurucuID == p.PersonelID);
                if (o != null) { p.OtobusID = o.OtobusID; p.OtobusPlaka = o.Plaka; }
            }
            ViewBag.OtobusSecenekleri = otobusler.Select(o => new
            {
                o.OtobusID,
                o.FirmaID,
                Metin = o.Plaka + (firmaID.HasValue ? "" : " (" + o.FirmaAdi + ")")
                        + (o.SurucuID.HasValue && adlar.ContainsKey(o.SurucuID.Value) ? " - şoför: " + adlar[o.SurucuID.Value] : " - şoförsüz")
            }).ToList()
              .Select(x => new SelectListItem { Value = x.OtobusID + "|" + x.FirmaID, Text = x.Metin })
              .ToList();

            if (rol == "FirmaYetkili")
            {
                var kendiFirmasi = db.Firma.FirstOrDefault(f => f.FirmaID == firmaID.Value);
                ViewBag.FirmaListesi = new List<SelectListItem>
                {
                    new SelectListItem
                    {
                        Value = kendiFirmasi.FirmaID.ToString(),
                        Text = kendiFirmasi.FirmaAdi
                    }
                };
            }
            else
            {
                // Admin tüm firmaları görebilir
                ViewBag.FirmaListesi = FirmaSecenekleri.Liste(db)
                    .Select(f => new SelectListItem { Value = f.FirmaID.ToString(), Text = f.Etiket })
                    .ToList();
            }
            
            // Kullanıcı listesi için dropdown
            // KURAL: 1 kullanıcı sadece 1 firmaya bağlı personel olabilir.
            // Bu yüzden personel kaydı olan kullanıcılar dropdown'da görünmesin.
            var personeliOlanKullaniciIdler = db.FirmaPersonel.Select(fp => fp.KullaniciID).Distinct().ToList();
            var adminKullaniciIdler = db.Admin.Select(a => a.KullaniciID).Distinct().ToList();
            ViewBag.KullaniciListesi = db.Kullanici
                .Where(k => k.Sil != false && !personeliOlanKullaniciIdler.Contains(k.KullaniciID) && !adminKullaniciIdler.Contains(k.KullaniciID))
                .Select(k => new SelectListItem
            {
                Value = k.KullaniciID.ToString(),
                    Text = k.Ad + " " + k.Soyad
            }).ToList();
            
            return View(deger);
        }
        
        
        
        // Firmaya personel ekler (Çalışan, Sürücü, Yazıhane...). Sürücü ise seçilen otobüse atanır.
        [HttpPost]
        public JsonResult PersonelEkle(int FirmaID, int KullaniciID, byte YetkiTipi, decimal Maas, bool AktifMi, int? OtobusID = null)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: FirmaYetkili veya Admin rolü var mı?
                var rol = Session["Rol"] as string;
                if (rol != "FirmaYetkili" && rol != "Admin")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                if (rol == "FirmaYetkili")
                {
                    // FIRMA YETKİLİSİ: Sadece kendi firmasına personel ekleyebilir
                    var kullaniciFirmaID = (int)Session["FirmaID"];
                    if (FirmaID != kullaniciFirmaID)
                    {
                        return Json(new { success = false, message = "Sadece kendi firmanıza personel ekleyebilirsiniz." });
                    }
                }

                if (!YetkiTipleri.Gecerli(YetkiTipi))
                    return Json(new { success = false, message = "Geçersiz yetki tipi." });
                if (Maas < 0)
                    return Json(new { success = false, message = "Maaş negatif olamaz." });

                // Aynı kullanıcı aynı firmaya birden fazla kez eklenmesin
                // KURAL: 1 kullanıcı sadece 1 firmaya bağlı personel olabilir (firma fark etmeksizin)
                var zatenVar = db.FirmaPersonel.Any(fp => fp.KullaniciID == KullaniciID);
                if (zatenVar)
                {
                    return Json(new { success = false, message = "Bu kullanıcı zaten bir firmaya personel olarak kayıtlı." });
                }

                // Admin olarak personel eklerken: admin kullanıcıyı personel yapma
                var isAdminUser = db.Admin.Any(a => a.KullaniciID == KullaniciID);
                if (isAdminUser)
                    return Json(new { success = false, message = "Admin kullanıcı personel/firma yetkili olarak atanamaz." });

                var yeniPersonel = new FirmaPersonel
                {
                    FirmaID = FirmaID,
                    KullaniciID = KullaniciID,
                    YetkiTipi = YetkiTipi,
                    Maas = Maas,
                    AktifMi = AktifMi
                };
                
                using (var tx = db.Database.BeginTransaction())
                {
                    db.FirmaPersonel.Add(yeniPersonel);
                    db.SaveChanges();

                    string hata;
                    var notlar = OtobusAtamasiniUygula(yeniPersonel, OtobusID, out hata);
                    if (hata != null)
                        return Json(new { success = false, message = hata }); // tx commit edilmez, kayıt geri alınır

                    db.SaveChanges();
                    tx.Commit();

                    var mesaj = "Personel başarıyla eklendi.";
                    if (notlar.Any()) mesaj += " " + string.Join(" ", notlar);
                    return Json(new { success = true, message = mesaj });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
        
        // Personelin yetki tipi, maaş, aktiflik ve otobüs atamasını günceller.
        [HttpPost]
        public JsonResult PersonelGuncelle(int PersonelID, int FirmaID, int KullaniciID, byte YetkiTipi, decimal Maas, bool AktifMi, int? OtobusID = null)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: FirmaYetkili veya Admin rolü var mı?
                var rol = Session["Rol"] as string;
                if (rol != "FirmaYetkili" && rol != "Admin")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                // PersonelID doğru gelmeli; eski UI'lar yanlışlıkla KullaniciID göndermiş olabilir.
                var personel = db.FirmaPersonel.Find(PersonelID);
                if (personel == null)
                {
                    if (rol == "FirmaYetkili")
                    {
                        // Fallback: PersonelID olarak gelen değer aslında KullaniciID ise, aktif firmada ara
                        var kullaniciFirmaID2 = (int)Session["FirmaID"];
                        personel = db.FirmaPersonel.FirstOrDefault(fp => fp.FirmaID == kullaniciFirmaID2 && fp.KullaniciID == PersonelID);
                    }
                }
                if (personel != null)
                {
                    if (rol == "FirmaYetkili")
                    {
                        // FIRMA YETKİLİSİ: Sadece kendi firmasının personelini düzenleyebilir
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        if (personel.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın personelini düzenleyebilirsiniz." });
                        }
                        // Firma değişikliği yapılmaya çalışılıyorsa engelle
                        if (FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Personeli başka firmaya transfer edemezsiniz." });
                        }
                    }

                    if (!YetkiTipleri.Gecerli(YetkiTipi))
                        return Json(new { success = false, message = "Geçersiz yetki tipi." });
                    if (Maas < 0)
                        return Json(new { success = false, message = "Maaş negatif olamaz." });

                    // Personel kaydının bağlı olduğu kullanıcı değiştirilemez (başka birinin hesabına geçirilmesin)
                    if (KullaniciID != personel.KullaniciID)
                        return Json(new { success = false, message = "Personelin bağlı olduğu kullanıcı değiştirilemez. Gerekirse yeni personel kaydı ekleyin." });

                    var hata = YoneticiKuraliKontrol(personel, YetkiTipi, AktifMi, rol);
                    if (hata != null)
                        return Json(new { success = false, message = hata });

                    using (var tx = db.Database.BeginTransaction())
                    {
                        personel.FirmaID = FirmaID;
                        personel.YetkiTipi = YetkiTipi;
                        personel.Maas = Maas;
                        personel.AktifMi = AktifMi;

                        // Otobüs ataması: aktif Sürücü ise seçilen otobüse atanır;
                        // değilse (veya otobüs seçilmediyse) kayıtlı olduğu otobüsten çıkarılır.
                        string atamaHata;
                        var notlar = OtobusAtamasiniUygula(personel, OtobusID, out atamaHata);
                        if (atamaHata != null)
                            return Json(new { success = false, message = atamaHata });

                        db.SaveChanges();
                        tx.Commit();

                        var mesaj = "Personel başarıyla güncellendi.";
                        if (notlar.Any()) mesaj += " " + string.Join(" ", notlar);
                        return Json(new { success = true, message = mesaj });
                    }
                }
                return Json(new { success = false, message = "Personel bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
        
        // Personeli pasife alır; sürücüyse otobüslerinden de çıkarılır.
        [HttpPost]
        public JsonResult PersonelSil(int PersonelID)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: FirmaYetkili veya Admin rolü var mı?
                var rol = Session["Rol"] as string;
                if (rol != "FirmaYetkili" && rol != "Admin")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                // PersonelID doğru gelmeli; eski UI'lar yanlışlıkla KullaniciID göndermiş olabilir.
                var personel = db.FirmaPersonel.Find(PersonelID);
                if (personel == null)
                {
                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID2 = (int)Session["FirmaID"];
                        personel = db.FirmaPersonel.FirstOrDefault(fp => fp.FirmaID == kullaniciFirmaID2 && fp.KullaniciID == PersonelID);
                    }
                }
                if (personel != null)
                {
                    if (rol == "FirmaYetkili")
                    {
                        // FIRMA YETKİLİSİ: Sadece kendi firmasının personelini silebilir
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        if (personel.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın personelini silebilirsiniz." });
                        }
                    }

                    var hata = YoneticiKuraliKontrol(personel, personel.YetkiTipi, false, rol);
                    if (hata != null)
                        return Json(new { success = false, message = hata });

                    personel.AktifMi = false; // Aktif değil yap
                    var alinan = SurucuAtamaServisi.OtobuslerdenCikar(db, personel.PersonelID);
                    db.SaveChanges();

                    var mesaj = "Personel pasif hale getirildi.";
                    if (alinan.Any())
                        mesaj += " Şu otobüsler şoförsüz kaldı: " + string.Join(", ", alinan) + ".";
                    return Json(new { success = true, message = mesaj });
                }
                return Json(new { success = false, message = "Personel bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }


       
        // Personelin otobüs atamasını uygular. Hata varsa "hata" doldurulur.
        // - Aktif Sürücü + otobüs seçildi: o otobüse atanır (önceki şoförü ve kendi eski otobüsü boşa çıkar)
        // - Aksi halde: kayıtlı olduğu otobüslerden çıkarılır
        // Çağıran transaction içinde olmalı (şoför-otobüs tekil indeksi için ara kayıt yapılabilir).
        private List<string> OtobusAtamasiniUygula(FirmaPersonel personel, int? otobusId, out string hata)
        {
            hata = null;
            var notlar = new List<string>();
            bool aktifSurucu = personel.AktifMi && personel.YetkiTipi == YetkiTipleri.Surucu;

            if (aktifSurucu && otobusId.HasValue && otobusId.Value > 0)
            {
                var otobus = db.Otobus.FirstOrDefault(o => o.OtobusID == otobusId.Value && (o.Sil == true || o.Sil == null));
                if (otobus == null)
                {
                    hata = "Seçilen otobüs bulunamadı veya silinmiş.";
                    return notlar;
                }
                if (otobus.FirmaID != personel.FirmaID)
                {
                    hata = "Seçilen otobüs personelin firmasına ait değil.";
                    return notlar;
                }
                if (otobus.SurucuID == personel.PersonelID)
                    return notlar; // zaten bu otobüste

                notlar.AddRange(SurucuAtamaServisi.Ata(db, otobus, personel.PersonelID));
                notlar.Add("Şoför " + otobus.Plaka + " otobüsüne atandı.");
                return notlar;
            }

            var alinan = SurucuAtamaServisi.OtobuslerdenCikar(db, personel.PersonelID);
            if (alinan.Any())
            {
                notlar.Add(aktifSurucu
                    ? "Şoför şu otobüsten çıkarıldı: " + string.Join(", ", alinan) + "."
                    : "Kişi artık aktif sürücü olmadığı için şu otobüslerden çıkarıldı: " + string.Join(", ", alinan) + ".");
            }
            return notlar;
        }

        // Yönetici kuralları:
        // - Firma Yöneticisi kendi kaydını pasif yapamaz veya kendi yetkisini düşüremez
        // - Firmada en az bir aktif Yönetici kalmalıdır
        private string YoneticiKuraliKontrol(FirmaPersonel personel, byte yeniYetkiTipi, bool yeniAktifMi, string rol)
        {
            bool yoneticiKalir = yeniAktifMi && yeniYetkiTipi == YetkiTipleri.Yonetici;

            if (rol == "FirmaYetkili" && Session["PersonelID"] != null
                && Convert.ToInt32(Session["PersonelID"]) == personel.PersonelID && !yoneticiKalir)
            {
                return "Kendi hesabınızı pasif yapamaz veya kendi yetkinizi düşüremezsiniz. Bunu başka bir Yönetici yapabilir.";
            }

            bool suAnYonetici = personel.AktifMi && personel.YetkiTipi == YetkiTipleri.Yonetici;
            if (suAnYonetici && !yoneticiKalir)
            {
                bool baskaYoneticiVar = db.FirmaPersonel.Any(fp =>
                    fp.FirmaID == personel.FirmaID &&
                    fp.PersonelID != personel.PersonelID &&
                    fp.AktifMi && fp.YetkiTipi == YetkiTipleri.Yonetici);
                if (!baskaYoneticiVar)
                    return "Firmada en az bir aktif Yönetici kalmalıdır. Önce başka bir personeli Yönetici yapın.";
            }

            return null;
        }

        // PERSONEL HARCAMA YÖNETİMİ
        

       
     
     
        public ActionResult PersonelHarcamaIndex()
        {
            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: FirmaYetkili veya Admin rolü var mı?
            var rol = Session["Rol"] as string;
            if (rol != "FirmaYetkili" && rol != "Admin")
            {
                // Diğer rolleri kendi panellerine yönlendir
                if (rol == "Kullanici")
                    return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }
            int? firmaID = null;
            if (rol == "FirmaYetkili")
                firmaID = (int)Session["FirmaID"];

            // NOT: PersonelHarcamalariListele() SP'si bazı ortamlarda PersonelID kolonunu yanlış ID (örn. KullaniciID)
            // olarak döndürebiliyor. Bu nedenle listeyi SP yerine EF/LINQ join ile üretmek daha güvenli.
            // Listeleme: SADECE aktif firmanın personeline bağlı harcamalar.
            // EF LINQ sorgusunda EDMX complex type (PersonelHarcamalariListele_Result) new'lenemez.
            // Önce anonim tipe çek, sonra memory'de map'le.
            var raw = (from ph in db.PersonelHarcama
                       join fp in db.FirmaPersonel on ph.FirmaPersonelID equals fp.PersonelID
                       join f in db.Firma on fp.FirmaID equals f.FirmaID
                       join k in db.Kullanici on fp.KullaniciID equals k.KullaniciID
                       join o2 in db.Otobus on ph.OtobusID equals o2.OtobusID into otobusJoin
                       from o in otobusJoin.DefaultIfEmpty()
                       where !firmaID.HasValue || fp.FirmaID == firmaID.Value
                       orderby ph.HarcamaID descending
                       select new
                       {
                           ph.HarcamaID,
                           FirmaAdi = f.FirmaAdi,
                           PersonelID = fp.PersonelID,
                           PersonelAdi = k.Ad + " " + k.Soyad,
                           ph.HarcamaTuru,
                           ph.Tutar,
                           ph.Aciklama,
                           ph.HarcamaTipi,
                           ph.OtobusID,
                           ph.Tarih,
                           OtobusPlaka = o.Plaka
                       }).ToList();

            var deger = raw.Select(x => new PersonelHarcamalariListele_Result
            {
                HarcamaID = x.HarcamaID,
                FirmaAdi = x.FirmaAdi,
                PersonelID = x.PersonelID,
                PersonelAdi = x.PersonelAdi,
                HarcamaTuru = x.HarcamaTuru,
                Tutar = x.Tutar,
                Aciklama = x.Aciklama,
                // true=Kişisel, false=Otobüs (view tarafındaki dropdown ile uyumlu)
                HarcamaTipiText = x.HarcamaTipi ? "Kişisel" : "Otobüs",
                OtobusID = x.OtobusID,
                Tarih = x.Tarih,
                OtobusPlaka = string.IsNullOrEmpty(x.OtobusPlaka) ? "Otobüs yok/atanmadı" : x.OtobusPlaka
            }).ToList();

            // Opsiyonel rapor: personeli olmayan (orphan) harcamalar
            ViewBag.OrphanHarcamaSayisi = db.PersonelHarcama.Count(ph => !db.FirmaPersonel.Any(fp => fp.PersonelID == ph.FirmaPersonelID));
            
            // 2. DROPDOWN İÇİN VERİ HAZIRLAMA (ViewBag)
            // Modal'da personel seçimi için dropdown listesi oluşturulur
            // Sadece kendi firmasının aktif personelleri gösterilir (AktifMi = true)
            ViewBag.PersonelListesi = db.FirmaPersonel
                .Where(fp => fp.AktifMi && (!firmaID.HasValue || fp.FirmaID == firmaID.Value))
                .Select(fp => new SelectListItem
                {
                    Value = fp.PersonelID.ToString(), // Dropdown'da seçilen değer
                    Text = fp.Kullanici.Ad + " " + fp.Kullanici.Soyad + " - " + fp.Firma.FirmaAdi // Görünen metin
                }).ToList();

            // Otobüs dropdown: firma yetkili kendi firması; admin tüm firmalar
            ViewBag.OtobusListesi = db.Otobus
                .Where(o => (o.Sil == true || o.Sil == null) && (!firmaID.HasValue || o.FirmaID == firmaID.Value))
                .OrderBy(o => o.Plaka)
                .Select(o => new SelectListItem
                {
                    Value = o.OtobusID.ToString(),
                    Text = (firmaID.HasValue ? (o.Plaka + " - " + o.OtobusModel.ModelAdi) : (o.Plaka + " - " + o.Firma.FirmaAdi + " - " + o.OtobusModel.ModelAdi))
                }).ToList();

            // Giriş yapan personelin ID'si (varsayılan seçim için)
            int? currentPersonelId = Session["PersonelID"] as int?;
            if (!currentPersonelId.HasValue && Session["KullaniciID"] != null)
            {
                int kid = Convert.ToInt32(Session["KullaniciID"]);
                currentPersonelId = db.FirmaPersonel
                    .Where(fp => fp.KullaniciID == kid && fp.AktifMi)
                    .Select(fp => (int?)fp.PersonelID)
                    .FirstOrDefault();
            }
            ViewBag.CurrentPersonelID = currentPersonelId;

            // Sürücü -> Varsayılan Otobüs eşleşmesi
            var surucuOtobusMap = db.Otobus
                .Where(o => o.SurucuID.HasValue && (o.Sil == true || o.Sil == null) && (!firmaID.HasValue || o.FirmaID == firmaID.Value))
                .Select(o => new { SurucuID = o.SurucuID.Value, o.OtobusID })
                .ToList()
                .GroupBy(x => x.SurucuID)
                .ToDictionary(g => g.Key.ToString(), g => g.First().OtobusID); // JavaScriptSerializer sadece string anahtar kabul eder
            ViewBag.SurucuOtobusMapJson = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(surucuOtobusMap);
           
            return View(deger);
        }

        // Opsiyonel: Bozuk verileri raporla/temizle (SADECE Admin)
        [HttpPost]
        public JsonResult VeriTutarlilikRaporuVeTemizle(bool temizleOrphanHarcamalar = false)
        {
            try
            {
                if (Session["KullaniciID"] == null)
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });

                var rol = Session["Rol"] as string;
                if (rol != "Admin")
                    return Json(new { success = false, message = "Bu işlem için Admin yetkisi gerekir." });

                // 1) Personeli olmayan harcamalar (orphan)
                var orphanHarcamalar = db.PersonelHarcama
                    .Where(ph => !db.FirmaPersonel.Any(fp => fp.PersonelID == ph.FirmaPersonelID))
                    .Select(ph => ph.HarcamaID)
                    .ToList();

                int silinen = 0;
                if (temizleOrphanHarcamalar && orphanHarcamalar.Any())
                {
                    var silinecek = db.PersonelHarcama.Where(ph => orphanHarcamalar.Contains(ph.HarcamaID)).ToList();
                    db.PersonelHarcama.RemoveRange(silinecek);
                    silinen = silinecek.Count;
                    db.SaveChanges();
                }

                // 2) Firması olmayan personeller (FK yoksa olabilir)
                var orphanPersonel = db.FirmaPersonel
                    .Where(fp => !db.Firma.Any(f => f.FirmaID == fp.FirmaID))
                    .Select(fp => fp.PersonelID)
                    .ToList();

                // 3) Kullanıcısı olmayan personeller (FK yoksa olabilir)
                var orphanKullanici = db.FirmaPersonel
                    .Where(fp => !db.Kullanici.Any(k => k.KullaniciID == fp.KullaniciID))
                    .Select(fp => fp.PersonelID)
                    .ToList();

                return Json(new
                {
                    success = true,
                    orphanHarcamalar = orphanHarcamalar.Count,
                    silinenOrphanHarcamalar = silinen,
                    orphanPersonel = orphanPersonel.Count,
                    orphanKullanici = orphanKullanici.Count
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
        
        
        
       
        // Personele gider/harcama kaydı ekler (yakıt, yemek, avans vb.).
        [HttpPost]
        public JsonResult HarcamaEkle(int PersonelID, string HarcamaTuru, decimal Tutar, string Aciklama, bool HarcamaTipi, DateTime Tarih, int? OtobusID)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: FirmaYetkili veya Admin rolü var mı?
                var rol = Session["Rol"] as string;
                if (rol != "FirmaYetkili" && rol != "Admin")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                // 1. PERSONEL KONTROLÜ
                // Modal'da seçilen PersonelID'yi kullanarak FirmaPersonel tablosundan kaydı bul
                // Bu işlem gerekli çünkü PersonelHarcama tablosu FirmaPersonelID bekliyor
                var firmaPersonel = db.FirmaPersonel.FirstOrDefault(fp => fp.PersonelID == PersonelID);
                if (firmaPersonel == null)
                {
                    return Json(new { success = false, message = "Personel bulunamadı." });
                }

                if (rol == "FirmaYetkili")
                {
                    // FirmaYetkili: sadece kendi firmasının personeline harcama ekleyebilir
                    var kullaniciFirmaID = (int)Session["FirmaID"];
                    if (firmaPersonel.FirmaID != kullaniciFirmaID)
                    {
                        return Json(new { success = false, message = "Sadece kendi firmanızın personeline harcama ekleyebilirsiniz." });
                    }
                }

                // Kural: Kişisel harcamada (HarcamaTipi == true) OtobusID daima null;
                // Otobüs harcamasında (HarcamaTipi == false) OtobusID yoksa personelin varsayılan otobüsünü al, yine yoksa hata dön.
                if (HarcamaTipi)
                {
                    OtobusID = null;
                }
                else
                {
                    if (!OtobusID.HasValue || OtobusID.Value <= 0)
                    {
                        var defaultBusId = db.Otobus
                            .Where(o => o.SurucuID == firmaPersonel.PersonelID && (o.Sil == true || o.Sil == null))
                            .Select(o => (int?)o.OtobusID)
                            .FirstOrDefault();
                        if (defaultBusId.HasValue)
                            OtobusID = defaultBusId.Value;
                        else
                            return Json(new { success = false, message = "Otobüs harcaması için lütfen bir otobüs seçin." });
                    }

                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        var otobusOk = db.Otobus.Any(o => o.OtobusID == OtobusID.Value && o.FirmaID == kullaniciFirmaID && (o.Sil == true || o.Sil == null));
                        if (!otobusOk)
                        {
                            return Json(new { success = false, message = "Seçilen otobüs firmanıza ait değil veya aktif değil." });
                        }
                    }
                    else
                    {
                        var otobusOk = db.Otobus.Any(o => o.OtobusID == OtobusID.Value && (o.Sil == true || o.Sil == null));
                        if (!otobusOk)
                            return Json(new { success = false, message = "Seçilen otobüs aktif değil veya bulunamadı." });
                    }
                }

                // Tarih boş/invalid gelirse bugünü kullan
                var tarihValue = Tarih;
                if (tarihValue == default(DateTime))
                    tarihValue = DateTime.Now;
                
                
             
                var yeniHarcama = new PersonelHarcama
                {
                    FirmaPersonelID = firmaPersonel.PersonelID, // PersonelHarcama tablosundaki foreign key
                    HarcamaTuru = HarcamaTuru, 
                    Tutar = Tutar, 
                    Aciklama = Aciklama, 
                    HarcamaTipi = HarcamaTipi, // true=Kişisel, false=Otobüs (bool)
                    Tarih = tarihValue,
                    OtobusID = OtobusID
                };
                
                db.PersonelHarcama.Add(yeniHarcama);
                db.SaveChanges();
                
                
                
                return Json(new { success = true, message = "Harcama başarıyla eklendi." });
            }
            catch (Exception ex)
            {
                
                
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
        
        
        // Harcama kaydını günceller.
        [HttpPost]
        public JsonResult HarcamaGuncelle(int HarcamaID, int PersonelID, string HarcamaTuru, decimal Tutar, string Aciklama, bool HarcamaTipi, DateTime Tarih, int? OtobusID)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: FirmaYetkili veya Admin rolü var mı?
                var rol = Session["Rol"] as string;
                if (rol != "FirmaYetkili" && rol != "Admin")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                var harcama = db.PersonelHarcama.Find(HarcamaID);
                if (harcama != null)
                {
                    if (rol == "FirmaYetkili")
                    {
                        // FirmaYetkili: sadece kendi firmasının harcamalarını düzenleyebilir
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        var harcamaPersonel = db.FirmaPersonel.FirstOrDefault(fp => fp.PersonelID == harcama.FirmaPersonelID);
                        if (harcamaPersonel != null && harcamaPersonel.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın harcamalarını düzenleyebilirsiniz." });
                        }
                    }
                
                  
                    var firmaPersonel = db.FirmaPersonel.FirstOrDefault(fp => fp.PersonelID == PersonelID);
                    if (firmaPersonel == null)
                    {
                        return Json(new { success = false, message = "Personel bulunamadı." });
                    }

                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        // Yeni personel de aynı firmada mı kontrol et
                        if (firmaPersonel.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın personeline harcama atayabilirsiniz." });
                        }
                    }

                    // Otobüs seçimi opsiyonel; seçildiyse firmaya ait mi kontrol et
                    if (OtobusID.HasValue && OtobusID.Value > 0)
                    {
                        if (rol == "FirmaYetkili")
                        {
                            var kullaniciFirmaID = (int)Session["FirmaID"];
                            var otobusOk = db.Otobus.Any(o => o.OtobusID == OtobusID.Value && o.FirmaID == kullaniciFirmaID && (o.Sil == true || o.Sil == null));
                            if (!otobusOk)
                            {
                                return Json(new { success = false, message = "Seçilen otobüs firmanıza ait değil veya aktif değil." });
                            }
                        }
                        else
                        {
                            var otobusOk = db.Otobus.Any(o => o.OtobusID == OtobusID.Value && (o.Sil == true || o.Sil == null));
                            if (!otobusOk)
                                return Json(new { success = false, message = "Seçilen otobüs aktif değil veya bulunamadı." });
                        }
                    }
                    else
                    {
                        OtobusID = null;
                    }
                    
                    // Tarih boş/invalid gelirse mevcut değeri koru; o da yoksa bugünü kullan
                    var tarihValue = Tarih;
                    if (tarihValue == default(DateTime))
                        tarihValue = harcama.Tarih == default(DateTime) ? DateTime.Now : harcama.Tarih;
                    
                 
                    
                    harcama.FirmaPersonelID = firmaPersonel.PersonelID; 
                    harcama.HarcamaTuru = HarcamaTuru; 
                    harcama.Tutar = Tutar; 
                    harcama.Aciklama = Aciklama; 
                    harcama.HarcamaTipi = HarcamaTipi; 
                    harcama.Tarih = tarihValue;
                    harcama.OtobusID = OtobusID;
                    
                    
                    db.SaveChanges();
                    return Json(new { success = true, message = "Harcama başarıyla güncellendi." });
                }
               
                return Json(new { success = false, message = "Harcama bulunamadı." });
            }
            catch (Exception ex)
            {
                
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
        
      
       
       
        
        // Harcama kaydını siler.
        [HttpPost]
        public JsonResult HarcamaSil(int HarcamaID)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: FirmaYetkili veya Admin rolü var mı?
                var rol = Session["Rol"] as string;
                if (rol != "FirmaYetkili" && rol != "Admin")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                var harcama = db.PersonelHarcama.Find(HarcamaID);
                if (harcama != null)
                {
                    if (rol == "FirmaYetkili")
                    {
                        // FirmaYetkili: sadece kendi firmasının harcamalarını silebilir
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        var harcamaPersonel = db.FirmaPersonel.FirstOrDefault(fp => fp.PersonelID == harcama.FirmaPersonelID);
                        if (harcamaPersonel != null && harcamaPersonel.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın harcamalarını silebilirsiniz." });
                        }
                    }
                    
                    db.PersonelHarcama.Remove(harcama);
                    
                    db.SaveChanges();
                    return Json(new { success = true, message = "Harcama başarıyla silindi." });
                }
                // 4. HARCAMA BULUNAMADI
                return Json(new { success = false, message = "Harcama bulunamadı." });
            }
            catch (Exception ex)
            {
                // 5. HATA YÖNETİMİ
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }

    }
}