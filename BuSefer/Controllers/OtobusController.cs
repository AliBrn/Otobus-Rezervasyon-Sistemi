using BuSefer.Models;
using BuSefer.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BuSefer.Controllers
{
    /*
     * ===========================================
     * OTOBÜS CONTROLLER - OTOBÜS YÖNETİM SİSTEMİ
     * ===========================================
     * 
     * Bu controller otobüs yönetimi için kullanılır:
     * 
     * 1. OTOBÜS LİSTELEME:
     *    - Index(): Otobüs listesi (rol bazlı filtreleme)
     *    - Admin: Tüm otobüsleri görür
     *    - FirmaYetkili: Sadece kendi firmasının otobüslerini görür
     * 
     * 2. OTOBÜS EKLEME:
     *    - OtobusEkle(): Yeni otobüs ekleme (AJAX)
     *    - OtobusModel ViewModel kullanımı
     *    - Firma dropdown hazırlama
     * 
     * 3. OTOBÜS GÜNCELLEME:
     *    - OtobusGuncelle(): Otobüs bilgileri değiştirme (AJAX)
     * 
     * 4. OTOBÜS SİLME:
     *    - OtobusSil(): Otobüs kaydını silme (AJAX)
     * 
     * 5. ROL BAZLI ERİŞİM:
     *    - Admin: Tüm firmalar için işlem yapabilir
     *    - FirmaYetkili: Sadece kendi firması için işlem yapabilir
     */
    public class OtobusController : Controller
    {
        // Entity Framework veritabanı bağlantısı
        BuSeferEntities db = new BuSeferEntities();
        
        // Plakayı tek biçime getirir: baştaki/sondaki boşluklar silinir, büyük harf, tek boşluk
        private static string PlakaDuzenle(string plaka)
        {
            if (string.IsNullOrWhiteSpace(plaka)) return null;
            var parcalar = plaka.Trim().ToUpper(new System.Globalization.CultureInfo("tr-TR"))
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", parcalar);
        }

        // Koltuk sayısı ve düzeni: düzen 1+1 / 2+1 / 2+2, sayı 10-80
        private static string KoltukHatasi(OtobusViewModel m)
        {
            var duzen = (m.KoltukDuzeni ?? "").Replace(" ", "");
            if (duzen != "1+1" && duzen != "2+1" && duzen != "2+2")
                return "Koltuk düzeni 2+1, 2+2 ya da 1+1 olmalı.";
            if (m.KoltukSayisi < 10 || m.KoltukSayisi > 80)
                return "Koltuk sayısı 10 ile 80 arasında olmalı.";
            m.KoltukDuzeni = duzen;
            return null;
        }

        // Aynı plaka (boşluklar yok sayılarak) silinmemiş başka bir otobüste var mı?
        private bool PlakaKullaniliyor(string plaka, int? haricOtobusId)
        {
            var bosluksuz = plaka.Replace(" ", "");
            return db.Otobus
                .Where(o => (o.Sil == true || o.Sil == null) && (!haricOtobusId.HasValue || o.OtobusID != haricOtobusId.Value))
                .Select(o => o.Plaka)
                .ToList()
                .Any(p => (p ?? "").Replace(" ", "").ToUpper(new System.Globalization.CultureInfo("tr-TR")) == bosluksuz);
        }

        // GET: Otobus - Otobüs yönetim sayfası
        public ActionResult Index()
        {
            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: Yetkili mi? (Admin veya FirmaYetkili)
            var rol = Session["Rol"] as string;
            if (rol != "Admin" && rol != "FirmaYetkili")
            {
                // Normal kullanıcı otobüs yönetimi yapamaz
                if (rol == "Kullanici")
                    return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            // OTOBÜS LİSTESİ HAZIRLA (Rol bazlı filtreleme) + sadece aktif kayıtlar
            IQueryable<Otobus> otobusQuery = db.Otobus.Where(o => o.Sil == true);

            // ROL BAZLI FİLTRELEME: FirmaYetkili sadece kendi firmasının otobüslerini görsün
            if (rol == "FirmaYetkili")
            {
                var firmaID = (int)Session["FirmaID"];
                otobusQuery = otobusQuery.Where(o => o.FirmaID == firmaID);
            }

            // Otobüs durumlarını 5 gün kuralına göre güncelle (Bakımda olanlar değişmez)
            if (rol == "FirmaYetkili")
                OtobusStatusService.RefreshUpcomingStatuses(db, (int)Session["FirmaID"]);
            else
                OtobusStatusService.RefreshUpcomingStatuses(db);

            var liste = (from o in otobusQuery
                         join f in db.Firma on o.FirmaID equals f.FirmaID
                         join m in db.OtobusModel on o.ModelID equals m.ModelID
                         join fp in db.FirmaPersonel on o.SurucuID equals fp.PersonelID into fpJoin
                         from surucu in fpJoin.DefaultIfEmpty()
                         join sk in db.Kullanici on surucu.KullaniciID equals sk.KullaniciID into skJoin
                         from surucuUser in skJoin.DefaultIfEmpty()
                         select new OtobusViewModel
                         {
                             OtobusID = o.OtobusID,
                             Plaka = o.Plaka,
                             OtobusDurumu = o.OtobusDurumu,
                             FirmaID = o.FirmaID,
                             FirmaAdi = f.FirmaAdi,
                             ModelID = o.ModelID,
                             KoltukDuzeni = m.KoltukDuzeni,
                             KoltukSayisi = m.KoltukSayisi,
                             Marka = m.Marka,
                             Tv = m.Tv,
                             Klima = m.Klima,
                             Internet = m.Internet,
                             SarjTipi = m.SarjTipi,
                             ModelAdi = m.ModelAdi,
                             SurucuID = o.SurucuID,
                             SurucuAdi = surucuUser != null ? (surucuUser.Ad + " " + surucuUser.Soyad) : "Atanmamış"
                         }).ToList();

            // Aktif sürücü listesi (YetkiTipi == 3)
            var surucuQuery = db.FirmaPersonel.Where(fp => fp.YetkiTipi == 3 && fp.AktifMi);
            if (rol == "FirmaYetkili")
            {
                var firmaID = (int)Session["FirmaID"];
                surucuQuery = surucuQuery.Where(fp => fp.FirmaID == firmaID);
            }
            // Sürücünün şu an kayıtlı olduğu otobüs de gösterilir (bir şoför = bir otobüs)
            ViewBag.SurucuListesi = (from fp in surucuQuery
                                     join k in db.Kullanici on fp.KullaniciID equals k.KullaniciID
                                     let mevcutPlaka = db.Otobus.Where(o => o.SurucuID == fp.PersonelID && o.Sil == true).Select(o => o.Plaka).FirstOrDefault()
                                     orderby k.Ad, k.Soyad
                                     select new SelectListItem
                                     {
                                         Value = fp.PersonelID.ToString(),
                                         Text = k.Ad + " " + k.Soyad + " (" + fp.Firma.FirmaAdi + ")"
                                                + (mevcutPlaka != null ? " - şu an " + mevcutPlaka : " - otobüssüz")
                                     }).ToList();

            // Firma Dropdown listelemek (rol bazlı filtreleme)
            if (rol == "Admin")
            {
                // Admin tüm firmaları görebilir
                ViewBag.FirmaListesi = FirmaSecenekleri.Liste(db)
                    .Select(f => new SelectListItem { Value = f.FirmaID.ToString(), Text = f.Etiket })
                    .ToList();
            }
            else if (rol == "FirmaYetkili")
            {
                // FirmaYetkili sadece kendi firmasını görebilir
                var firmaID = (int)Session["FirmaID"];
                var kendiFirmasi = db.Firma.FirstOrDefault(f => f.FirmaID == firmaID);
                ViewBag.FirmaListesi = new List<SelectListItem>
                {
                    new SelectListItem
                    {
                        Value = kendiFirmasi.FirmaID.ToString(),
                        Text = kendiFirmasi.FirmaAdi
                    }
                };
            }

            // İstatistikleri hesapla (SADE 3 durum) - rol filtreli, güncel veri
            ViewBag.ToplamArac = otobusQuery.Count();
            // Anlık durum ayrıntısı: dinlenmede = sefer arası mola (planlı sonraki seferi var), boşta = park halinde
            foreach (var fid in liste.Select(x => x.FirmaID).Distinct().ToList())
            {
                var filo = FiloServisi.Hesapla(db, fid);
                foreach (var d in filo.Otobusler)
                {
                    var vm = liste.FirstOrDefault(x => x.OtobusID == d.OtobusID);
                    if (vm == null) continue;
                    vm.DurumRenk = d.DurumRenk;
                    vm.Renk = d.Renk;
                    vm.Konum = d.Konum;
                    vm.DurumMetin = d.Durum == "Dinlenmede" ? "Sefer arası dinlenme" : d.Durum == "Boşta" ? "Boşta (park halinde)" : d.Durum;
                    vm.DurumAlt = d.Detay;
                }
            }
            ViewBag.BostaArac = liste.Count(x => x.DurumMetin != null && x.DurumMetin.StartsWith("Boşta"));
            ViewBag.MolaArac = liste.Count(x => x.DurumMetin == "Sefer arası dinlenme");

            ViewBag.SeferdeArac = otobusQuery.Count(o => o.OtobusDurumu == OtobusStatusService.Seferde);
            ViewBag.BakimdaArac = otobusQuery.Count(o => o.OtobusDurumu == OtobusStatusService.Bakimda);
            ViewBag.DinlenmedeArac = otobusQuery.Count(o => o.OtobusDurumu == OtobusStatusService.Dinlenmede);

            // Geriye dönük: eski ViewBag isimleri (view başka yerde kullanıyorsa kırılmasın)
            ViewBag.AktifArac = ViewBag.SeferdeArac;
            ViewBag.ArizaliArac = ViewBag.BakimdaArac;

            return View(liste);



        }

        // Güncelleme listedeki pencereden yapılır; adres doğrudan açılırsa listeye döner.
        public ActionResult Guncelle()
        {
            // Güncelleme Otobüs listesindeki pencereden yapılır; doğrudan açılırsa listeye dön
            return RedirectToAction("Index");
        }

        // Otobüs bilgilerini (plaka, koltuk düzeni, durum, şoför) günceller. Şoför başka otobüsteyse oradan alınır.
        [HttpPost]
        public ActionResult Guncelle(OtobusViewModel model)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: Yetkili mi?
                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                var guncellenecekOtobus = db.Otobus.Find(model.OtobusID);
                if (guncellenecekOtobus != null)
                {
                    // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının otobüsünü düzenleyebilir
                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        if (guncellenecekOtobus.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın otobüslerini düzenleyebilirsiniz." });
                        }
                        
                        // Firma değişikliği yapılmaya çalışılıyorsa engelle
                        if (model.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Otobüsü başka firmaya transfer edemezsiniz." });
                        }
                    }

                    // Plaka kontrolü (boş olamaz, başka aktif otobüste olamaz)
                    var plaka = PlakaDuzenle(model.Plaka);
                    if (string.IsNullOrEmpty(plaka))
                        return Json(new { success = false, message = "Plaka boş olamaz." });
                    if (PlakaKullaniliyor(plaka, guncellenecekOtobus.OtobusID))
                        return Json(new { success = false, message = "Bu plaka başka bir otobüste kayıtlı: " + plaka });
                    var koltukHata = KoltukHatasi(model);
                    if (koltukHata != null)
                        return Json(new { success = false, message = koltukHata });

                    // Koltuk sayısı düşürülüyorsa: gelecek seferlerde satılmış en büyük koltuk numarasının altına inemez
                    var simdi = DateTime.Now;
                    var oid = guncellenecekOtobus.OtobusID;
                    var satilan = db.Bilet.Where(b => b.BiletDurumu && b.Sefer.OtobusID == oid && b.Sefer.Durum == 1 && b.Sefer.BaslangicTarihi >= System.Data.Entity.DbFunctions.AddDays(simdi, -2))
                        .Select(b => b.KoltukNo).ToList()
                        .SelectMany(k => KoltukServisi.Ayristir(k)).DefaultIfEmpty(0).Max();
                    if (model.KoltukSayisi < satilan)
                        return Json(new { success = false, message = "Gelecek seferlerde " + satilan + " numaralı koltuğa bilet satılmış; koltuk sayısı " + satilan + "'ten az olamaz." });

                    if (model.OtobusDurumu < OtobusStatusService.Seferde || model.OtobusDurumu > OtobusStatusService.Dinlenmede)
                        return Json(new { success = false, message = "Geçersiz otobüs durumu." });

                    if (rol == "Admin" && !db.Firma.Any(f => f.FirmaID == model.FirmaID))
                        return Json(new { success = false, message = "Seçilen firma bulunamadı." });

                    // Şoför kontrolü: aynı firmada, aktif ve Sürücü olmalı
                    int? surucuId = (model.SurucuID.HasValue && model.SurucuID.Value > 0) ? model.SurucuID : null;
                    if (surucuId.HasValue)
                    {
                        var surucuHata = SurucuAtamaServisi.SurucuDogrula(db, surucuId.Value, model.FirmaID);
                        if (surucuHata != null)
                            return Json(new { success = false, message = surucuHata });
                    }

                    using (var tx = db.Database.BeginTransaction())
                    {
                    // Otobüs bilgilerini güncelle
                    guncellenecekOtobus.Plaka = plaka;
                    guncellenecekOtobus.OtobusDurumu = (byte)model.OtobusDurumu;
                    guncellenecekOtobus.FirmaID = model.FirmaID;
                    var notlar = SurucuAtamaServisi.Ata(db, guncellenecekOtobus, surucuId);

                    // Model bilgilerini güncelle.
                    // ModelID formdan alınmaz (başka otobüsün modeli düzenlenmesin).
                    // Model başka otobüslerle ortaksa bu otobüse ayrı bir kopya açılır; diğer otobüsler etkilenmez.
                    var guncellenecekModel = db.OtobusModel.Find(guncellenecekOtobus.ModelID);
                    if (guncellenecekModel != null && db.Otobus.Any(o => o.ModelID == guncellenecekModel.ModelID && o.OtobusID != guncellenecekOtobus.OtobusID))
                    {
                        guncellenecekModel = new OtobusModel();
                        db.OtobusModel.Add(guncellenecekModel);
                        guncellenecekOtobus.OtobusModel = guncellenecekModel;
                    }
                    if (guncellenecekModel != null)
                    {
                        guncellenecekModel.ModelAdi = model.ModelAdi;
                        guncellenecekModel.KoltukSayisi = model.KoltukSayisi;
                        guncellenecekModel.KoltukDuzeni = model.KoltukDuzeni;
                        guncellenecekModel.Marka = model.Marka;
                        guncellenecekModel.SarjTipi = model.SarjTipi;
                        guncellenecekModel.Tv = model.Tv;
                        guncellenecekModel.Klima = model.Klima;
                        guncellenecekModel.Internet = model.Internet;
                    }

                    db.SaveChanges();
                    tx.Commit();
                    var mesaj = "Güncelleme başarılı.";
                    if (notlar.Any()) mesaj += " " + string.Join(" ", notlar);
                    return Json(new { success = true, message = mesaj });
                    }
                }
                return Json(new { success = false, message = "Otobüs bulunamadı" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }

        // Ekleme listedeki pencereden yapılır; adres doğrudan açılırsa listeye döner.
        public ActionResult Ekle()
        {
            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: Yetkili mi? (Admin veya FirmaYetkili)
            var rol = Session["Rol"] as string;
            if (rol != "Admin" && rol != "FirmaYetkili")
            {
                return RedirectToAction("Index", "Login");
            }

            // Ekleme Otobüs listesindeki pencereden yapılır
            return RedirectToAction("Index");
        }

        // Yeni otobüs ekler; plaka tekil olmalı, şoför seçildiyse atanır.
        [HttpPost]
        public ActionResult Ekle(OtobusViewModel model)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: Yetkili mi?
                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasına araç ekleyebilir
                if (rol == "FirmaYetkili")
                {
                    var kullaniciFirmaID = (int)Session["FirmaID"];
                    if (model.FirmaID != kullaniciFirmaID)
                    {
                        return Json(new { success = false, message = "Sadece kendi firmanıza araç ekleyebilirsiniz." });
                    }
                }

                // Firma, plaka ve şoför kontrolleri model oluşturulmadan önce yapılır (yarım kayıt kalmasın)
                var firma = db.Firma.Find(model.FirmaID);
                if (firma == null)
                {
                    return Json(new { success = false, message = "Seçilen firma bulunamadı." });
                }

                var plaka = PlakaDuzenle(model.Plaka);
                if (string.IsNullOrEmpty(plaka))
                    return Json(new { success = false, message = "Plaka boş olamaz." });
                var koltukHata = KoltukHatasi(model);
                if (koltukHata != null)
                    return Json(new { success = false, message = koltukHata });
                if (PlakaKullaniliyor(plaka, null))
                    return Json(new { success = false, message = "Bu plaka başka bir otobüste kayıtlı: " + plaka });

                int? surucuId = (model.SurucuID.HasValue && model.SurucuID.Value > 0) ? model.SurucuID : null;
                if (surucuId.HasValue)
                {
                    var surucuHata = SurucuAtamaServisi.SurucuDogrula(db, surucuId.Value, firma.FirmaID);
                    if (surucuHata != null)
                        return Json(new { success = false, message = surucuHata });
                }

                using (var tx = db.Database.BeginTransaction())
                {
                // Yeni model oluştur
                var yeniModel = new OtobusModel
                {
                    ModelAdi = model.ModelAdi,
                    KoltukSayisi = model.KoltukSayisi,
                    KoltukDuzeni = model.KoltukDuzeni,
                    Marka = model.Marka,
                    SarjTipi = model.SarjTipi,
                    Tv = model.Tv,
                    Klima = model.Klima,
                    Internet = model.Internet
                };

                db.OtobusModel.Add(yeniModel);

                // Yeni otobüs oluştur (model ile birlikte tek SaveChanges)
                var yeniOtobus = new Otobus
                {
                    Plaka = plaka,
                    // Yeni eklenen her otobüs varsayılan Dinlenmede (3)
                    OtobusDurumu = OtobusStatusService.Dinlenmede,
                    FirmaID = firma.FirmaID, // Bulunan firmanın ID'sini kullan
                    OtobusModel = yeniModel,
                    Sil = true
                };

                db.Otobus.Add(yeniOtobus);
                var notlar = SurucuAtamaServisi.Ata(db, yeniOtobus, surucuId);
                db.SaveChanges();
                tx.Commit();

                var mesaj = "Otobüs başarıyla eklendi.";
                if (notlar.Any()) mesaj += " " + string.Join(" ", notlar);
                return Json(new { success = true, message = mesaj });
                }
            }
            catch (DbEntityValidationException ex)
            {
                var mesajlar = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage)
                    .ToList();

                string detayliMesaj = string.Join(" | ", mesajlar);

                return Json(new { success = false, message = "Doğrulama hatası: " + detayliMesaj });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }

        // Otobüsü pasife alır; ileri tarihli aktif seferi varsa izin vermez.
        [HttpPost]
        public ActionResult Sil(int OtobusID)
        {
            try
            {
                // GÜVENLİK KONTROLÜ: Giriş yapmış mı?
                if (Session["KullaniciID"] == null)
                {
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });
                }

                // GÜVENLİK KONTROLÜ: Yetkili mi?
                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili")
                {
                    return Json(new { success = false, message = "Bu işlem için yetkiniz bulunmamaktadır." });
                }

                var silinecekOtobus = db.Otobus.Find(OtobusID);
                if (silinecekOtobus != null)
                {
                    // FIRMA YETKİLİSİ İÇİN GÜVENLİK KONTROLÜ: Sadece kendi firmasının otobüsünü silebilir
                    if (rol == "FirmaYetkili")
                    {
                        var kullaniciFirmaID = (int)Session["FirmaID"];
                        if (silinecekOtobus.FirmaID != kullaniciFirmaID)
                        {
                            return Json(new { success = false, message = "Sadece kendi firmanızın otobüslerini silebilirsiniz." });
                        }
                    }

                    // Aktif (bitmemiş) seferi olan otobüs silinemez: önce seferleri başka otobüse verin veya iptal edin
                    var simdi = DateTime.Now;
                    var acikSeferler = db.Sefer.Where(s => s.OtobusID == OtobusID && s.Durum == 1).ToList()
                        .Where(s => SeferPlanlayici.VarisZamani(s, s.Guzergah != null ? s.Guzergah.SureSaat : 0m) >= simdi)
                        .OrderBy(s => s.BaslangicTarihi).ToList();
                    if (acikSeferler.Any())
                    {
                        var ilk = acikSeferler.First();
                        return Json(new { success = false, message = "Bu otobüsün " + acikSeferler.Count + " aktif seferi var (ilki " +
                            SeferPlanlayici.KalkisZamani(ilk).ToString("dd.MM.yyyy HH:mm") + "). Önce Sefer Yönetimi'nden seferleri başka otobüse verin ya da iptal edin." });
                    }

                    // Otobüsü sil (soft delete - Sil=false). Durum kodlarını 3'e sabit tutuyoruz.
                    silinecekOtobus.Sil = false;
                    // Silinen otobüsün şoförü boşa çıkar; başka otobüse atanabilir
                    silinecekOtobus.SurucuID = null;
                    db.SaveChanges();

                    return Json(new { success = true, message = "Otobüs başarıyla silindi." });
                }
                return Json(new { success = false, message = "Otobüs bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }
    }
}    