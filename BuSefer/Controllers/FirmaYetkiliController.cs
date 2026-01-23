using BuSefer.Models;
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

            return View(model);
        }
        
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
                    YetkiTipiAciklama = fp.YetkiTipi == 1 ? "Yönetici" : (fp.YetkiTipi == 2 ? "Çalışan" : (fp.YetkiTipi == 3 ? "Sürücü" : "Bilinmiyor")),
                    Maas = fp.Maas,
                    AktifMi = fp.AktifMi
                })
                .OrderByDescending(x => x.AktifMi)
                .ThenBy(x => x.AdSoyad)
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
                ViewBag.FirmaListesi = db.Firma
                    .Where(f => f.Sil != false)
                    .OrderBy(f => f.FirmaAdi)
                    .Select(f => new SelectListItem
                    {
                        Value = f.FirmaID.ToString(),
                        Text = f.FirmaAdi
                    })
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
        
        
        
        [HttpPost]
        public JsonResult PersonelEkle(int FirmaID, int KullaniciID, byte YetkiTipi, decimal Maas, bool AktifMi)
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
                
                db.FirmaPersonel.Add(yeniPersonel);
                db.SaveChanges();
                
                return Json(new { success = true, message = "Personel başarıyla eklendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
        
        [HttpPost]
        public JsonResult PersonelGuncelle(int PersonelID, int FirmaID, int KullaniciID, byte YetkiTipi, decimal Maas, bool AktifMi)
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

                    // Aynı kullanıcı aynı firmada duplicate olmasın (kendisi hariç)
                    // KURAL: 1 kullanıcı sadece 1 firmaya bağlı personel olabilir (kendisi hariç)
                    var duplicate = db.FirmaPersonel.Any(fp =>
                        fp.KullaniciID == KullaniciID &&
                        fp.PersonelID != personel.PersonelID);
                    if (duplicate)
                    {
                        return Json(new { success = false, message = "Bu kullanıcı zaten bir firmaya personel olarak kayıtlı." });
                    }

                    // Admin kullanıcı personel olamaz
                    var isAdminUser = db.Admin.Any(a => a.KullaniciID == KullaniciID);
                    if (isAdminUser)
                        return Json(new { success = false, message = "Admin kullanıcı personel/firma yetkili olarak atanamaz." });

                    personel.FirmaID = FirmaID;
                    personel.KullaniciID = KullaniciID;
                    personel.YetkiTipi = YetkiTipi;
                    personel.Maas = Maas;
                    personel.AktifMi = AktifMi;
                    
                    db.SaveChanges();
                    return Json(new { success = true, message = "Personel başarıyla güncellendi." });
                }
                return Json(new { success = false, message = "Personel bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
        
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

                    personel.AktifMi = false; // Aktif değil yap
                    db.SaveChanges();
                    return Json(new { success = true, message = "Personel pasif hale getirildi." });
                }
                return Json(new { success = false, message = "Personel bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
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
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
        
        
        
       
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
                
                
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
        
        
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
                
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
        
      
       
       
        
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
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

    }
}