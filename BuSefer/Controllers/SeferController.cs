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

        // ==========================================================
        // YETKİ YARDIMCILARI
        // Yönetici (FirmaYetkili) ve Admin: her şey
        // Yazıhane: sefer listesi, otobüs/şoför değişimi, bilet aktarma, koltuk değişimi
        // ==========================================================
        private string Rol { get { return Session["Rol"] as string; } }
        private bool GirisVar { get { return Session["KullaniciID"] != null; } }
        private bool YoneticiMi { get { return GirisVar && (Rol == "Admin" || Rol == "FirmaYetkili"); } }
        private bool OperasyonMu { get { return YoneticiMi || (GirisVar && Rol == "Yazihane"); } }
        private int? KapsamFirmaId { get { return Rol == "Admin" ? null : (Session["FirmaID"] as int?); } }

        private JsonResult Sonuc(bool basarili, string mesaj, object ek = null)
        {
            return Json(new { success = basarili, message = mesaj, data = ek }, JsonRequestBehavior.AllowGet);
        }

        // Sefer + otobüsü getirir, firma kapsamını kontrol eder
        private bool SeferErisimi(int seferId, out Sefer sefer, out Otobus otobus, out string hata)
        {
            hata = null;
            otobus = null;
            sefer = db.Sefer.Find(seferId);
            if (sefer == null) { hata = "Sefer bulunamadı."; return false; }
            var oid = sefer.OtobusID;
            otobus = db.Otobus.Find(oid);
            var kapsam = KapsamFirmaId;
            if (otobus == null || (kapsam.HasValue && otobus.FirmaID != kapsam.Value))
            {
                hata = "Sefer bulunamadı.";
                return false;
            }
            return true;
        }

        private static List<int> KoltukNumaralari(string koltukNo)
        {
            var liste = new List<int>();
            foreach (var p in (koltukNo ?? "").Split(new[] { ',', ';', '-', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int n;
                if (int.TryParse(p.Trim(), out n)) liste.Add(n);
            }
            return liste;
        }

        private int KoltukSayisi(int otobusId)
        {
            return (from o in db.Otobus
                    join m in db.OtobusModel on o.ModelID equals m.ModelID
                    where o.OtobusID == otobusId
                    select m.KoltukSayisi).FirstOrDefault();
        }

        // "kalan" kapsamı: aynı plandaki bu ve sonraki aktif seferler
        private List<Sefer> KapsamSeferleri(Sefer sefer, string kapsam)
        {
            if (kapsam == "kalan" && sefer.SeferPlanID.HasValue)
            {
                var planId = sefer.SeferPlanID.Value;
                var kalkis = SeferPlanlayici.KalkisZamani(sefer);
                return db.Sefer
                    .Where(s => s.SeferPlanID == planId && s.Durum == SeferDurumlari.Aktif)
                    .ToList()
                    .Where(s => SeferPlanlayici.KalkisZamani(s) >= kalkis)
                    .OrderBy(s => SeferPlanlayici.KalkisZamani(s))
                    .ToList();
            }
            return new List<Sefer> { sefer };
        }

        private List<Tuple<DateTime, DateTime>> Araliklar(IEnumerable<Sefer> seferler)
        {
            var sonuc = new List<Tuple<DateTime, DateTime>>();
            foreach (var s in seferler)
            {
                var gid = s.GuzergahID;
                var sure = db.Guzergah.Where(g => g.GuzergahID == gid).Select(g => g.SureSaat).FirstOrDefault();
                sonuc.Add(Tuple.Create(SeferPlanlayici.KalkisZamani(s), SeferPlanlayici.VarisZamani(s, sure)));
            }
            return sonuc;
        }

        // ==========================================================
        // SEFER LİSTESİ
        // ==========================================================
        public ActionResult Index(string preset, DateTime? from, DateTime? to, bool showPast = false, string durum = "aktif",
            int? otobusId = null, int? surucuId = null, int? kalkisSehirId = null, int? firmaId = null)
        {
            if (!GirisVar)
                return RedirectToAction("Index", "Login");
            if (!OperasyonMu)
                return RedirectToAction("Index", Rol == "Kullanici" ? "Anasayfa" : "Login");

            var firmaKapsam = KapsamFirmaId;
            // Admin firmaya göre süzebilir (firma kullanıcısı zaten kendi firmasıyla sınırlı)
            ViewBag.FirmaSecenek = firmaKapsam.HasValue ? null
                : FirmaSecenekleri.Liste(db).Select(f => new SelectListItem { Value = f.FirmaID.ToString(), Text = f.Etiket, Selected = f.FirmaID == firmaId }).ToList();
            ViewBag.FirmaFiltre = firmaKapsam.HasValue ? null : firmaId;
            if (!firmaKapsam.HasValue && firmaId.HasValue) firmaKapsam = firmaId;
            SeferPlanlayici.TamamlananlariKapat(db, firmaKapsam);
            OtobusStatusService.RefreshUpcomingStatuses(db, firmaKapsam);

            var seferQuery = from s in db.Sefer
                             join o in db.Otobus on s.OtobusID equals o.OtobusID
                             join f in db.Firma on o.FirmaID equals f.FirmaID
                             join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                             join kalkis in db.Sehirler on s.KalkisYeriID equals kalkis.SehirID
                             join varis in db.Sehirler on s.VarisYeriID equals varis.SehirID
                             join om in db.OtobusModel on o.ModelID equals om.ModelID
                             join fp in db.FirmaPersonel on (s.SurucuID ?? o.SurucuID) equals fp.PersonelID into fpJoin
                             from surucu in fpJoin.DefaultIfEmpty()
                             join sk in db.Kullanici on surucu.KullaniciID equals sk.KullaniciID into skJoin
                             from surucuUser in skJoin.DefaultIfEmpty()
                             select new { s, o, f, g, kalkis, varis, om, surucuUser };

            if (firmaKapsam.HasValue)
                seferQuery = seferQuery.Where(x => x.f.FirmaID == firmaKapsam.Value);

            var durumKey = (durum ?? "aktif").ToLowerInvariant();
            if (durumKey == "aktif") seferQuery = seferQuery.Where(x => x.s.Durum == SeferDurumlari.Aktif);
            else if (durumKey == "iptal") seferQuery = seferQuery.Where(x => x.s.Durum == SeferDurumlari.Iptal);
            else if (durumKey == "tamamlandi") seferQuery = seferQuery.Where(x => x.s.Durum == SeferDurumlari.Tamamlandi);

            var ham = seferQuery.ToList();
            var seferIds = ham.Select(x => x.s.SeferID).ToList();
            var biletSayilari = db.Bilet
                .Where(b => seferIds.Contains(b.SeferID) && b.BiletDurumu)
                .GroupBy(b => b.SeferID)
                .Select(g => new { g.Key, Sayi = g.Count() })
                .ToList()
                .ToDictionary(x => x.Key, x => x.Sayi);

            var guzNolari = GuzergahNumara.Numaralar(db, ham.Select(x => x.s.GuzergahID));
            var seferListesi = ham.Select(item =>
            {
                var kalkisZ = SeferPlanlayici.KalkisZamani(item.s);
                int biletSayi;
                biletSayilari.TryGetValue(item.s.SeferID, out biletSayi);
                return new SeferListeViewModel
                {
                    SeferID = item.s.SeferID,
                    FirmaAdi = item.f.FirmaAdi,
                    GuzergahAdi = item.g.GuzergahAdi,
                    GuzergahID = item.s.GuzergahID,
                    OtobusID = item.s.OtobusID,
                    Plaka = item.o.Plaka,
                    KalkisSehri = item.kalkis.Sehir,
                    VarisSehri = item.varis.Sehir,
                    KalkisYeriID = item.s.KalkisYeriID,
                    VarisYeriID = item.s.VarisYeriID,
                    BaslangicTarihi = item.s.BaslangicTarihi,
                    KalkisZamani = item.s.KalkisZamani,
                    KalkisTarihSaat = kalkisZ,
                    VarisTarihSaat = SeferPlanlayici.VarisZamani(item.s, item.g.SureSaat),
                    KoltukSayisi = item.om.KoltukSayisi,
                    OtobusDurumu = item.o.OtobusDurumu,
                    OtobusDurumuMetin = GetOtobusDurumuText(item.o.OtobusDurumu),
                    SurucuID = item.s.SurucuID ?? item.o.SurucuID,
                    SurucuAdi = item.surucuUser != null ? (item.surucuUser.Ad + " " + item.surucuUser.Soyad) : null,
                    Durum = item.s.Durum,
                    GecikmeDakika = item.s.GecikmeDakika,
                    IptalNedeni = item.s.IptalNedeni,
                    SeferPlanID = item.s.SeferPlanID,
                    GuzergahNo = guzNolari.ContainsKey(item.s.GuzergahID) ? (int?)guzNolari[item.s.GuzergahID] : null,
                    BiletSayisi = biletSayi
                };
            }).ToList();

            // Uyarılar (aktif seferler için)
            foreach (var x in seferListesi)
            {
                var uyarilar = new List<string>();
                if (x.Durum == SeferDurumlari.Aktif)
                {
                    if (x.OtobusDurumu == OtobusStatusService.Bakimda)
                        uyarilar.Add("Otobüs bakımda: otobüsü değiştirin.");
                    if (!x.SurucuID.HasValue)
                        uyarilar.Add("Şoför atanmamış.");
                    if (x.GecikmeDakika > 0)
                    {
                        uyarilar.Add("Şoför " + x.GecikmeDakika + " dk gecikme bildirdi.");
                        var sonraki = seferListesi
                            .Where(y => y.Durum == SeferDurumlari.Aktif && y.SeferID != x.SeferID
                                        && (y.OtobusID == x.OtobusID || (x.SurucuID.HasValue && y.SurucuID == x.SurucuID))
                                        && y.KalkisTarihSaat >= x.KalkisTarihSaat)
                            .OrderBy(y => y.KalkisTarihSaat)
                            .FirstOrDefault();
                        if (sonraki != null)
                        {
                            var dinlenme = sonraki.KalkisTarihSaat - x.VarisTarihSaat;
                            if (dinlenme.TotalHours < SeferPlanlayici.UyariDinlenmeSaat)
                                uyarilar.Add(string.Format("Sonraki sefere (#{0}) dinlenme {1:0.#} saate düştü.", sonraki.SeferID, Math.Max(0, dinlenme.TotalHours)));
                        }
                    }
                }
                else if (x.Durum == SeferDurumlari.Iptal && x.BiletSayisi > 0)
                {
                    uyarilar.Add(x.BiletSayisi + " bilet başka sefere aktarılmayı bekliyor.");
                }
                x.Uyari = uyarilar.Any() ? string.Join(" ", uyarilar) : null;
            }

            // Filtreler
            var now = DateTime.Now;
            DateTime? rangeStart = from?.Date;
            DateTime? rangeEndExclusive = to?.Date.AddDays(1);
            if (!string.IsNullOrWhiteSpace(preset))
            {
                var key = preset.Trim().ToLowerInvariant();
                var today = DateTime.Today;
                if (key == "today" || key == "bugun") { rangeStart = today; rangeEndExclusive = today.AddDays(1); }
                else if (key == "tomorrow" || key == "yarin") { rangeStart = today.AddDays(1); rangeEndExclusive = today.AddDays(2); }
                else if (key == "week" || key == "buhafta")
                {
                    var daysUntilSunday = ((int)DayOfWeek.Sunday - (int)today.DayOfWeek + 7) % 7;
                    rangeStart = today;
                    rangeEndExclusive = today.AddDays(daysUntilSunday).AddDays(1);
                }
            }

            // Otobüs / şoför / kalkış şehri seçenekleri (filtrelemeden önceki listeden)
            ViewBag.OtobusSecenek = seferListesi.GroupBy(x => x.OtobusID).Select(g => new SelectListItem { Value = g.Key.ToString(), Text = g.First().Plaka, Selected = g.Key == otobusId }).OrderBy(x => x.Text).ToList();
            ViewBag.SurucuSecenek = seferListesi.Where(x => x.SurucuID.HasValue).GroupBy(x => x.SurucuID.Value).Select(g => new SelectListItem { Value = g.Key.ToString(), Text = g.First().SurucuAdi ?? "?", Selected = g.Key == surucuId }).OrderBy(x => x.Text).ToList();
            ViewBag.SehirSecenek = seferListesi.GroupBy(x => x.KalkisYeriID).Select(g => new SelectListItem { Value = g.Key.ToString(), Text = g.First().KalkisSehri, Selected = g.Key == kalkisSehirId }).OrderBy(x => x.Text).ToList();
            ViewBag.Renkler = FiloServisi.Renkler(db, firmaKapsam);
            ViewBag.OtobusFiltre = otobusId; ViewBag.SurucuFiltre = surucuId; ViewBag.SehirFiltre = kalkisSehirId;

            IEnumerable<SeferListeViewModel> filtered = seferListesi;
            if (otobusId.HasValue) filtered = filtered.Where(x => x.OtobusID == otobusId.Value);
            if (surucuId.HasValue) filtered = filtered.Where(x => x.SurucuID == surucuId.Value);
            if (kalkisSehirId.HasValue) filtered = filtered.Where(x => x.KalkisYeriID == kalkisSehirId.Value);
            if (rangeStart.HasValue) filtered = filtered.Where(x => x.KalkisTarihSaat >= rangeStart.Value);
            if (rangeEndExclusive.HasValue) filtered = filtered.Where(x => x.KalkisTarihSaat < rangeEndExclusive.Value);
            // Geçmiş: varışı geçmiş olanlar gizli (yoldaki sefer görünür). İptal edilip bileti bekleyenler her zaman görünür.
            if (!showPast) filtered = filtered.Where(x => x.VarisTarihSaat >= now || (x.Durum == SeferDurumlari.Iptal && x.BiletSayisi > 0));
            filtered = filtered.OrderBy(x => x.KalkisTarihSaat);

            var liste = filtered.ToList();
            ViewBag.ToplamKayit = liste.Count;
            ViewBag.SeferListesi = liste.Take(100).ToList();
            ViewBag.UyariSayisi = liste.Count(x => x.Uyari != null);

            ViewBag.FilterPreset = preset;
            ViewBag.FilterFrom = rangeStart?.ToString("yyyy-MM-dd");
            ViewBag.FilterTo = (rangeEndExclusive.HasValue ? rangeEndExclusive.Value.AddDays(-1) : (DateTime?)null)?.ToString("yyyy-MM-dd");
            ViewBag.ShowPast = showPast;
            ViewBag.Durum = durumKey;
            ViewBag.YoneticiMi = YoneticiMi;

            var firmaListesi = FirmaSecenekleri.Liste(db);
            if (firmaKapsam.HasValue) firmaListesi = firmaListesi.Where(f => f.FirmaID == firmaKapsam.Value).ToList();
            ViewBag.FirmaListesi = firmaListesi.Select(f => new SelectListItem { Value = f.FirmaID.ToString(), Text = f.Etiket }).ToList();

            return View();
        }

        // ==========================================================
        // PLAN FORMU VERİSİ: firmanın otobüsleri, şoförleri, güzergahları
        // ==========================================================
        [HttpGet]
        public JsonResult PlanFormVerisi(int FirmaID)
        {
            if (!OperasyonMu) return Sonuc(false, "Bu işlem için yetkiniz bulunmamaktadır.");
            var kapsam = KapsamFirmaId;
            if (kapsam.HasValue && kapsam.Value != FirmaID) return Sonuc(false, "Sadece kendi firmanızın verilerini görebilirsiniz.");

            var filo = FiloServisi.Hesapla(db, FirmaID);
            var otobusler = filo.Otobusler.Select(o => new
            {
                o.OtobusID, o.Plaka, o.KoltukSayisi, o.SurucuID, o.SurucuAdi, o.Bakimda, o.Durum, o.DurumRenk,
                o.Konum, o.Detay, o.Renk, o.RenkAcik
            }).ToList();
            var suruculer = filo.Suruculer.Select(d => new { d.PersonelID, d.AdSoyad, d.Plaka, d.OtobusID, d.Durum, d.DurumRenk, d.Detay }).ToList();

            return Sonuc(true, null, new { otobusler, suruculer, guzergahlar = FirmaGuzergahlari(FirmaID) });
        }

        // Plan formundan: şoförü olmayan otobüse kalıcı şoför ata (Yönetici)
        [HttpPost]
        public JsonResult OtobusaSurucuAta(int OtobusID, int SurucuID)
        {
            if (!YoneticiMi) return Sonuc(false, "Otobüse şoför atamayı sadece firma yöneticisi yapabilir.");
            var otobus = db.Otobus.Find(OtobusID);
            if (otobus == null || otobus.Sil != true) return Sonuc(false, "Otobüs bulunamadı.");
            var kapsam = KapsamFirmaId;
            if (kapsam.HasValue && otobus.FirmaID != kapsam.Value) return Sonuc(false, "Otobüs bulunamadı.");
            var hata = SurucuAtamaServisi.SurucuDogrula(db, SurucuID, otobus.FirmaID);
            if (hata != null) return Sonuc(false, hata);
            List<string> notlar;
            using (var tx = db.Database.BeginTransaction())
            {
                notlar = SurucuAtamaServisi.Ata(db, otobus, SurucuID);
                db.SaveChanges();
                tx.Commit();
            }
            var mesaj = otobus.Plaka + " otobüsüne şoför atandı.";
            if (notlar != null && notlar.Any()) mesaj += " " + string.Join(" ", notlar);
            return Sonuc(true, mesaj);
        }

        // Filo durumu sayfası: her otobüs renkli kartta, şoförü, konumu ve sıradaki seferleri
        public ActionResult Filo(int? FirmaID)
        {
            if (!GirisVar) return RedirectToAction("Index", "Login");
            if (!OperasyonMu) return RedirectToAction("Index", Rol == "Kullanici" ? "Anasayfa" : "Login");
            var kapsam = KapsamFirmaId;
            var firmalar = FirmaSecenekleri.Liste(db);
            var firmaId = kapsam ?? FirmaID ?? firmalar.Select(f => (int?)f.FirmaID).FirstOrDefault();
            if (!firmaId.HasValue) return RedirectToAction("Index");
            SeferPlanlayici.TamamlananlariKapat(db, firmaId);
            OtobusStatusService.RefreshUpcomingStatuses(db, firmaId);
            ViewBag.Filo = FiloServisi.Hesapla(db, firmaId.Value);
            ViewBag.FirmaID = firmaId.Value;
            ViewBag.FirmaListesi = kapsam.HasValue ? null : firmalar.Select(f => new SelectListItem { Value = f.FirmaID.ToString(), Text = f.Etiket, Selected = f.FirmaID == firmaId }).ToList();
            return View();
        }

        // Türkiye haritasında seferler: güzergah çizgileri (otobüs rengiyle), yoldaki otobüsün tahmini konumu
        public ActionResult Harita(int? FirmaID, int gun = 7)
        {
            if (!GirisVar) return RedirectToAction("Index", "Login");
            if (!OperasyonMu) return RedirectToAction("Index", Rol == "Kullanici" ? "Anasayfa" : "Login");
            var kapsam = KapsamFirmaId;
            var firmalar = FirmaSecenekleri.Liste(db);
            var firmaId = kapsam ?? FirmaID ?? firmalar.Select(f => (int?)f.FirmaID).FirstOrDefault();
            if (!firmaId.HasValue) return RedirectToAction("Index");
            if (gun < 1) gun = 1; if (gun > 30) gun = 30;

            var simdi = DateTime.Now;
            var bas = simdi.Date.AddDays(-2);
            var bit = simdi.Date.AddDays(gun + 1);
            var renkler = FiloServisi.Renkler(db, firmaId);
            var surucuAdlari = (from fp in db.FirmaPersonel
                                join k in db.Kullanici on fp.KullaniciID equals k.KullaniciID
                                where fp.FirmaID == firmaId.Value
                                select new { fp.PersonelID, AdSoyad = k.Ad + " " + k.Soyad }).ToList()
                               .GroupBy(x => x.PersonelID).ToDictionary(x => x.Key, x => x.First().AdSoyad);
            var sehirAdlari = db.Sehirler.ToList().ToDictionary(s => s.SehirID, s => s.Sehir);

            var ham = (from s in db.Sefer
                       join o in db.Otobus on s.OtobusID equals o.OtobusID
                       join m in db.OtobusModel on o.ModelID equals m.ModelID
                       join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                       where o.FirmaID == firmaId.Value && s.Durum == SeferDurumlari.Aktif && s.BaslangicTarihi >= bas && s.BaslangicTarihi < bit
                       select new { s, o.OtobusID, o.Plaka, OtobusSurucu = o.SurucuID, m.KoltukSayisi, g.GuzergahAdi, g.SureSaat }).ToList();
            var seferIdleri = ham.Select(x => x.s.SeferID).ToList();
            var doluluk = db.Bilet.Where(b => seferIdleri.Contains(b.SeferID) && b.BiletDurumu)
                .GroupBy(b => b.SeferID).Select(x => new { x.Key, Sayi = x.Count() }).ToList().ToDictionary(x => x.Key, x => x.Sayi);
            var durakCache = new Dictionary<int, List<int>>();

            var liste = new List<object>();
            foreach (var x in ham.OrderBy(x => SeferPlanlayici.KalkisZamani(x.s)))
            {
                var kalkis = SeferPlanlayici.KalkisZamani(x.s);
                var varis = SeferPlanlayici.VarisZamani(x.s, x.SureSaat);
                if (varis < simdi.AddHours(-12)) continue; // çoktan bitmiş
                List<int> d;
                if (!durakCache.TryGetValue(x.s.GuzergahID, out d)) { d = FiyatServisi.Duraklar(db, x.s.GuzergahID); durakCache[x.s.GuzergahID] = d; }
                var noktalar = d.Where(id => SehirKonum.Konum.ContainsKey(id))
                    .Select(id => new { lat = SehirKonum.Konum[id][0], lng = SehirKonum.Konum[id][1], ad = sehirAdlari.ContainsKey(id) ? sehirAdlari[id] : id.ToString() }).ToList();
                if (noktalar.Count < 2) continue;
                string[] renk;
                if (!renkler.TryGetValue(x.OtobusID, out renk)) renk = new[] { "#2563eb", "#dbeafe" };
                var surucuId = x.s.SurucuID ?? x.OtobusSurucu;
                var durum = simdi < kalkis ? "Bekliyor" : (simdi < varis ? "Yolda" : "Vardı");
                double ilerleme = durum == "Yolda" ? (simdi - kalkis).TotalMinutes / Math.Max(1, (varis - kalkis).TotalMinutes) : (durum == "Vardı" ? 1 : 0);
                liste.Add(new
                {
                    x.s.SeferID, x.Plaka, Renk = renk[0], RenkAcik = renk[1],
                    Guzergah = string.Join(" → ", noktalar.Select(n => n.ad)),
                    Kalkis = kalkis.ToString("dd.MM ddd HH:mm", new System.Globalization.CultureInfo("tr-TR")),
                    Varis = varis.ToString("dd.MM HH:mm"),
                    KalkisIso = kalkis.ToString("yyyy-MM-ddTHH:mm"),
                    VarisIso = varis.ToString("yyyy-MM-ddTHH:mm"),
                    Surucu = surucuId.HasValue && surucuAdlari.ContainsKey(surucuId.Value) ? surucuAdlari[surucuId.Value] : "Şoför yok",
                    Dolu = doluluk.ContainsKey(x.s.SeferID) ? doluluk[x.s.SeferID] : 0, Kapasite = x.KoltukSayisi,
                    Gecikme = x.s.GecikmeDakika,
                    Durum = durum, Ilerleme = Math.Round(ilerleme, 4),
                    Noktalar = noktalar
                });
            }

            ViewBag.SeferJson = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(liste);
            ViewBag.SimdiIso = simdi.ToString("yyyy-MM-ddTHH:mm:ss");
            ViewBag.SeferSayisi = liste.Count;
            ViewBag.Gun = gun;
            ViewBag.FirmaID = firmaId.Value;
            ViewBag.FirmaListesi = kapsam.HasValue ? null : firmalar.Select(f => new SelectListItem { Value = f.FirmaID.ToString(), Text = f.Etiket, Selected = f.FirmaID == firmaId }).ToList();
            return View();
        }

        // Firmanın sefer için kullanılabilir güzergahları + önerilen dönüş güzergahı
        private class GuzergahSecenek
        {
            public int GuzergahID { get; set; }
            public int? GuzergahNo { get; set; }
            public string GuzergahAdi { get; set; }
            public decimal SureSaat { get; set; }
            public int IlkSehirID { get; set; }
            public int SonSehirID { get; set; }
            public string IlkSehir { get; set; }
            public string SonSehir { get; set; }
            public string Duraklar { get; set; }
            public int? OnerilenDonusID { get; set; }
        }

        private List<GuzergahSecenek> FirmaGuzergahlari(int firmaId)
        {
            var guzler = db.Guzergah.Where(g => g.FirmaID == firmaId && g.AktifMi).ToList();
            var ids = guzler.Select(g => g.GuzergahID).ToList();
            var duraklar = db.GuzergahSehirleri.Where(gs => ids.Contains(gs.GuzergahID))
                .OrderBy(gs => gs.SiraNo)
                .Select(gs => new { gs.GuzergahID, gs.SehirID, gs.Sehirler.Sehir })
                .ToList()
                .GroupBy(x => x.GuzergahID)
                .ToDictionary(g => g.Key, g => g.ToList());

            GuzergahNumara.Tamamla(db, firmaId);
            var numaralar = GuzergahNumara.Numaralar(db, ids);
            var sonuc = new List<GuzergahSecenek>();
            foreach (var g in guzler.OrderBy(x => numaralar.ContainsKey(x.GuzergahID) ? numaralar[x.GuzergahID] : int.MaxValue).ThenBy(x => x.GuzergahAdi))
            {
                if (!duraklar.ContainsKey(g.GuzergahID) || duraklar[g.GuzergahID].Count < 2 || g.SureSaat <= 0) continue;
                var d = duraklar[g.GuzergahID];
                var ters = d.Select(x => x.SehirID).Reverse().ToList();
                int? no = numaralar.ContainsKey(g.GuzergahID) ? (int?)numaralar[g.GuzergahID] : null;
                // önce eş numaralı (1↔2, 3↔4) dönüş, sonra tam ters sıralı güzergah, yoksa aynı uçları ters olan ilk güzergah
                var esNo = no.HasValue ? (no.Value % 2 == 1 ? no.Value + 1 : no.Value - 1) : -1;
                var donus = guzler.FirstOrDefault(x => x.GuzergahID != g.GuzergahID && numaralar.ContainsKey(x.GuzergahID) && numaralar[x.GuzergahID] == esNo
                                    && duraklar.ContainsKey(x.GuzergahID) && duraklar[x.GuzergahID].Select(y => y.SehirID).SequenceEqual(ters))
                            ?? guzler.FirstOrDefault(x => x.GuzergahID != g.GuzergahID && duraklar.ContainsKey(x.GuzergahID)
                                    && duraklar[x.GuzergahID].Select(y => y.SehirID).SequenceEqual(ters))
                            ?? guzler.FirstOrDefault(x => x.GuzergahID != g.GuzergahID && duraklar.ContainsKey(x.GuzergahID)
                                    && duraklar[x.GuzergahID].Count >= 2
                                    && duraklar[x.GuzergahID].First().SehirID == d.Last().SehirID
                                    && duraklar[x.GuzergahID].Last().SehirID == d.First().SehirID);
                sonuc.Add(new GuzergahSecenek
                {
                    GuzergahID = g.GuzergahID,
                    GuzergahNo = no,
                    GuzergahAdi = g.GuzergahAdi,
                    SureSaat = g.SureSaat,
                    IlkSehirID = d.First().SehirID,
                    SonSehirID = d.Last().SehirID,
                    IlkSehir = d.First().Sehir,
                    SonSehir = d.Last().Sehir,
                    Duraklar = string.Join(" → ", d.Select(x => x.Sehir)),
                    OnerilenDonusID = donus != null ? (int?)donus.GuzergahID : null
                });
            }
            return sonuc;
        }

        // ==========================================================
        // PERİYODİK SEFER PLANI (önizleme + oluşturma)
        // ==========================================================
        private class PlanSonucu
        {
            public string Hata;
            public RotaBilgi Gidis;
            public RotaBilgi Donus;
            public Otobus Otobus;
            public int? SurucuID;
            public List<SeferAyagi> Ayaklar = new List<SeferAyagi>();
            public List<string> Cakismalar = new List<string>();
            public List<string> Uyarilar = new List<string>();
        }

        private PlanSonucu PlanHazirla(int FirmaID, int OtobusID, int? SurucuID, int GuzergahID, int DonusGuzergahID,
                                       DateTime IlkKalkisTarihi, TimeSpan KalkisSaati, TimeSpan? DonusSaati,
                                       int DinlenmeGun, DateTime BitisTarihi)
        {
            var p = new PlanSonucu();
            var kapsam = KapsamFirmaId;
            if (kapsam.HasValue && kapsam.Value != FirmaID) { p.Hata = "Sadece kendi firmanıza sefer planlayabilirsiniz."; return p; }

            p.Otobus = db.Otobus.FirstOrDefault(o => o.OtobusID == OtobusID && o.Sil == true);
            if (p.Otobus == null || p.Otobus.FirmaID != FirmaID) { p.Hata = "Otobüs bulunamadı."; return p; }
            if (p.Otobus.OtobusDurumu == OtobusStatusService.Bakimda) { p.Hata = "Otobüs bakımda olduğu için sefer planlanamaz."; return p; }

            p.SurucuID = (SurucuID.HasValue && SurucuID.Value > 0) ? SurucuID : p.Otobus.SurucuID;
            if (p.SurucuID.HasValue)
            {
                var sHata = SurucuAtamaServisi.SurucuDogrula(db, p.SurucuID.Value, FirmaID);
                if (sHata != null) { p.Hata = sHata; return p; }
            }
            else p.Uyarilar.Add("Otobüsün varsayılan şoförü yok ve şoför seçilmedi; seferler şoförsüz oluşturulacak.");

            var adminMi = Rol == "Admin";
            p.Gidis = SeferPlanlayici.RotaGetir(db, GuzergahID);
            p.Donus = SeferPlanlayici.RotaGetir(db, DonusGuzergahID);
            p.Hata = SeferPlanlayici.RotaUygunMu(p.Gidis, FirmaID, adminMi) ?? SeferPlanlayici.RotaUygunMu(p.Donus, FirmaID, adminMi);
            if (p.Hata != null) return p;
            if (p.Gidis.GuzergahID == p.Donus.GuzergahID) { p.Hata = "Gidiş ve dönüş güzergahı aynı olamaz."; return p; }
            if (p.Donus.IlkSehirID != p.Gidis.SonSehirID || p.Donus.SonSehirID != p.Gidis.IlkSehirID)
            {
                p.Hata = "Dönüş güzergahı, gidişin varış şehrinden kalkıp gidişin kalkış şehrine dönmeli.";
                return p;
            }

            if (DinlenmeGun < 0 || DinlenmeGun > 30) { p.Hata = "Dinlenme günü 0 ile 30 arasında olmalı."; return p; }
            var ilkKalkis = IlkKalkisTarihi.Date.Add(KalkisSaati);
            if (ilkKalkis < DateTime.Now) { p.Hata = "İlk kalkış geçmiş bir zaman olamaz."; return p; }
            if (BitisTarihi.Date < ilkKalkis.Date) { p.Hata = "Bitiş tarihi ilk kalkıştan önce olamaz."; return p; }
            if ((BitisTarihi.Date - ilkKalkis.Date).TotalDays > SeferPlanlayici.MaxPlanGun)
            {
                p.Hata = "Bir plan en fazla " + SeferPlanlayici.MaxPlanGun + " gün olabilir.";
                return p;
            }

            p.Ayaklar = SeferPlanlayici.Planla(p.Gidis, p.Donus, ilkKalkis, DonusSaati, DinlenmeGun, BitisTarihi);
            if (!p.Ayaklar.Any()) { p.Hata = "Bu tarihlerle hiç sefer oluşmuyor."; return p; }

            var araliklar = p.Ayaklar.Select(a => Tuple.Create(a.Kalkis, a.Varis)).ToList();
            p.Cakismalar = SeferPlanlayici.CakismalariBul(db, p.Otobus.OtobusID, null, araliklar);
            if (p.SurucuID.HasValue)
                p.Cakismalar.AddRange(SeferPlanlayici.CakismalariBul(db, null, p.SurucuID, araliklar).Where(x => !p.Cakismalar.Contains(x)));

            // Otobüs nerede? Önceki son seferi başka şehirde bitiyorsa uyar
            var oncekiler = db.Sefer
                .Where(s => s.OtobusID == p.Otobus.OtobusID && s.Durum != SeferDurumlari.Iptal && s.BaslangicTarihi <= ilkKalkis)
                .OrderByDescending(s => s.BaslangicTarihi).ThenByDescending(s => s.KalkisZamani)
                .Take(5).ToList();
            var onceki = oncekiler.FirstOrDefault(s => SeferPlanlayici.KalkisZamani(s) < ilkKalkis);
            if (onceki != null && onceki.VarisYeriID != p.Gidis.IlkSehirID)
            {
                var yer = db.Sehirler.Find(onceki.VarisYeriID);
                var ilk = db.Sehirler.Find(p.Gidis.IlkSehirID);
                p.Uyarilar.Add(string.Format("Otobüsün önceki seferi {0} şehrinde bitiyor, bu plan {1} şehrinden başlıyor; otobüsün kalkış şehrine ulaştığından emin olun.",
                    yer != null ? yer.Sehir : "?", ilk != null ? ilk.Sehir : "?"));
            }
            if (p.Ayaklar.Count >= SeferPlanlayici.MaxAyak)
                p.Uyarilar.Add("Plan en fazla " + SeferPlanlayici.MaxAyak + " sefer içerebilir; bitiş tarihini kısaltın.");
            return p;
        }

        private object AyakJson(SeferAyagi a)
        {
            return new
            {
                a.Sira,
                Yon = a.Gidis ? "Gidiş" : "Dönüş",
                a.GuzergahAdi,
                Kalkis = a.Kalkis.ToString("dd.MM.yyyy ddd HH:mm", new System.Globalization.CultureInfo("tr-TR")),
                Varis = a.Varis.ToString("dd.MM.yyyy ddd HH:mm", new System.Globalization.CultureInfo("tr-TR"))
            };
        }

        // Sefer planı önizleme: gidiş-dönüş seferlerini oluşturmadan önce listeler ve çakışmaları uyarır.
        [HttpPost]
        public JsonResult PlanOnizle(int FirmaID, int OtobusID, int? SurucuID, int GuzergahID, int DonusGuzergahID,
                                     DateTime IlkKalkisTarihi, TimeSpan KalkisSaati, TimeSpan? DonusSaati,
                                     int DinlenmeGun, DateTime BitisTarihi)
        {
            if (!YoneticiMi) return Sonuc(false, "Sefer planını sadece firma yöneticisi oluşturabilir.");
            try
            {
                var p = PlanHazirla(FirmaID, OtobusID, SurucuID, GuzergahID, DonusGuzergahID, IlkKalkisTarihi, KalkisSaati, DonusSaati, DinlenmeGun, BitisTarihi);
                if (p.Hata != null) return Sonuc(false, p.Hata);
                return Sonuc(true, null, new { ayaklar = p.Ayaklar.Select(AyakJson), cakismalar = p.Cakismalar, uyarilar = p.Uyarilar });
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // Önizlenen sefer planını veritabanına yazar (yalnızca firma yöneticisi).
        [HttpPost]
        public JsonResult PlanOlustur(int FirmaID, int OtobusID, int? SurucuID, int GuzergahID, int DonusGuzergahID,
                                      DateTime IlkKalkisTarihi, TimeSpan KalkisSaati, TimeSpan? DonusSaati,
                                      int DinlenmeGun, DateTime BitisTarihi)
        {
            if (!YoneticiMi) return Sonuc(false, "Sefer planını sadece firma yöneticisi oluşturabilir.");
            try
            {
                var p = PlanHazirla(FirmaID, OtobusID, SurucuID, GuzergahID, DonusGuzergahID, IlkKalkisTarihi, KalkisSaati, DonusSaati, DinlenmeGun, BitisTarihi);
                if (p.Hata != null) return Sonuc(false, p.Hata);
                if (p.Cakismalar.Any())
                    return Sonuc(false, "Çakışan seferler var, plan oluşturulmadı: " + string.Join(" ", p.Cakismalar.Take(3)));

                using (var tx = db.Database.BeginTransaction())
                {
                    var plan = new SeferPlan
                    {
                        FirmaID = FirmaID,
                        OtobusID = OtobusID,
                        SurucuID = p.SurucuID,
                        GuzergahID = p.Gidis.GuzergahID,
                        DonusGuzergahID = p.Donus.GuzergahID,
                        IlkKalkis = p.Ayaklar.First().Kalkis,
                        DinlenmeGun = DinlenmeGun,
                        BitisTarihi = BitisTarihi.Date,
                        Durum = 1,
                        OlusturmaTarihi = DateTime.Now
                    };
                    db.SeferPlan.Add(plan);
                    db.SaveChanges();

                    var toplamGun = (int)Math.Ceiling((BitisTarihi.Date - plan.IlkKalkis.Date).TotalDays + 1);
                    foreach (var a in p.Ayaklar)
                    {
                        db.Sefer.Add(new Sefer
                        {
                            OtobusID = OtobusID,
                            GuzergahID = a.GuzergahID,
                            KalkisYeriID = a.KalkisYeriID,
                            VarisYeriID = a.VarisYeriID,
                            BaslangicTarihi = a.Kalkis.Date,
                            KalkisZamani = a.Kalkis.TimeOfDay,
                            VarisZamani = a.Varis,
                            PeriyotGun = (byte)Math.Min(255, DinlenmeGun),
                            PeriyotSuresi = toplamGun,
                            SeferOlusturulduMu = true,
                            SurucuID = p.SurucuID,
                            Durum = SeferDurumlari.Aktif,
                            GecikmeDakika = 0,
                            SeferPlanID = plan.SeferPlanID
                        });
                    }
                    db.SaveChanges();
                    tx.Commit();
                }

                OtobusStatusService.RefreshUpcomingStatuses(db, FirmaID);
                var msj = p.Ayaklar.Count + " sefer oluşturuldu (" + p.Ayaklar.Count(a => a.Gidis) + " gidiş, " + p.Ayaklar.Count(a => !a.Gidis) + " dönüş).";
                if (p.Uyarilar.Any()) msj += " Not: " + string.Join(" ", p.Uyarilar);
                return Sonuc(true, msj);
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // ==========================================================
        // SEFER DETAYI (biletler dahil)
        // ==========================================================
        [HttpGet]
        public JsonResult SeferDetay(int SeferID)
        {
            if (!OperasyonMu) return Sonuc(false, "Bu işlem için yetkiniz bulunmamaktadır.");
            try
            {
                Sefer sefer; Otobus otobus; string hata;
                if (!SeferErisimi(SeferID, out sefer, out otobus, out hata)) return Sonuc(false, hata);

                var guz = db.Guzergah.Find(sefer.GuzergahID);
                var duraklar = db.GuzergahSehirleri.Where(gs => gs.GuzergahID == sefer.GuzergahID)
                    .OrderBy(gs => gs.SiraNo).Select(gs => gs.Sehirler.Sehir).ToList();
                var surucuId = sefer.SurucuID ?? otobus.SurucuID;
                var surucuAdi = surucuId.HasValue
                    ? (from fp in db.FirmaPersonel join k in db.Kullanici on fp.KullaniciID equals k.KullaniciID
                       where fp.PersonelID == surucuId.Value select k.Ad + " " + k.Soyad).FirstOrDefault()
                    : null;

                var biletler = (from b in db.Bilet
                                join y in db.Yolcu on b.YolcuID equals y.YolcuID into yj
                                from y in yj.DefaultIfEmpty()
                                join bs in db.Sehirler on b.BaslangicSehirID equals bs.SehirID
                                join vs in db.Sehirler on b.VarisSehirID equals vs.SehirID
                                where b.SeferID == SeferID && b.BiletDurumu
                                orderby b.KoltukNo
                                select new
                                {
                                    b.BiletID,
                                    b.PNR,
                                    b.KoltukNo,
                                    b.BiletFiyati,
                                    Yolcu = y != null ? (y.Ad + " " + y.Soyad) : "",
                                    Nereden = bs.Sehir,
                                    Nereye = vs.Sehir
                                }).ToList();

                var kalkis = SeferPlanlayici.KalkisZamani(sefer);
                var varis = SeferPlanlayici.VarisZamani(sefer, guz != null ? guz.SureSaat : 0);
                var veri = new
                {
                    sefer.SeferID,
                    sefer.GuzergahID,
                    sefer.OtobusID,
                    SurucuID = surucuId,
                    SurucuAdi = surucuAdi ?? "Atanmamış",
                    FirmaID = otobus.FirmaID,
                    FirmaAdi = otobus.Firma != null ? otobus.Firma.FirmaAdi : "",
                    GuzergahAdi = guz != null ? guz.GuzergahAdi : "",
                    Duraklar = string.Join(" → ", duraklar),
                    sefer.KalkisYeriID,
                    sefer.VarisYeriID,
                    Plaka = otobus.Plaka,
                    KoltukSayisi = KoltukSayisi(otobus.OtobusID),
                    OtobusDurumuMetin = GetOtobusDurumuText(otobus.OtobusDurumu),
                    Kalkis = kalkis.ToString("dd.MM.yyyy HH:mm"),
                    Varis = varis.ToString("dd.MM.yyyy HH:mm"),
                    BaslangicTarihi = sefer.BaslangicTarihi.ToString("dd.MM.yyyy"),
                    KalkisZamani = sefer.KalkisZamani.ToString(@"hh\:mm"),
                    sefer.Durum,
                    DurumMetin = SeferDurumlari.Aciklama(sefer.Durum),
                    sefer.GecikmeDakika,
                    sefer.IptalNedeni,
                    sefer.SeferPlanID,
                    Biletler = biletler
                };
                return Sonuc(true, null, veri);
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // ==========================================================
        // SEFER İPTALİ (firma bileti iptal etmez; biletler başka sefere aktarılır)
        // ==========================================================
        [HttpPost]
        public JsonResult SeferIptal(int SeferID, string Neden, string Kapsam = "bu")
        {
            if (!YoneticiMi) return Sonuc(false, "Seferi sadece firma yöneticisi iptal edebilir.");
            try
            {
                Sefer sefer; Otobus otobus; string hata;
                if (!SeferErisimi(SeferID, out sefer, out otobus, out hata)) return Sonuc(false, hata);
                if (sefer.Durum != SeferDurumlari.Aktif) return Sonuc(false, "Sadece aktif seferler iptal edilebilir.");
                Neden = (Neden ?? "").Trim();
                if (Neden.Length < 3) return Sonuc(false, "İptal nedenini yazın (ör. otobüs arızası).");
                if (Neden.Length > 250) Neden = Neden.Substring(0, 250);

                var seferler = KapsamSeferleri(sefer, Kapsam);
                foreach (var s in seferler)
                {
                    s.Durum = SeferDurumlari.Iptal;
                    s.IptalNedeni = Neden;
                }
                db.SaveChanges();
                OtobusStatusService.RefreshUpcomingStatuses(db, otobus.FirmaID);

                var ids = seferler.Select(s => s.SeferID).ToList();
                var biletli = db.Bilet.Count(b => ids.Contains(b.SeferID) && b.BiletDurumu);
                var msj = seferler.Count + " sefer iptal edildi.";
                if (biletli > 0) msj += " " + biletli + " aktif bilet var: listeden 'Biletleri aktar' ile başka sefere taşıyın. Biletler iptal edilmedi.";
                return Sonuc(true, msj, new { biletSayisi = biletli });
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // ==========================================================
        // BİLET AKTARMA
        // ==========================================================
        [HttpGet]
        public JsonResult AktarimHedefleri(int SeferID)
        {
            if (!OperasyonMu) return Sonuc(false, "Bu işlem için yetkiniz bulunmamaktadır.");
            try
            {
                Sefer sefer; Otobus otobus; string hata;
                if (!SeferErisimi(SeferID, out sefer, out otobus, out hata)) return Sonuc(false, hata);

                var kaynakKalkis = SeferPlanlayici.KalkisZamani(sefer);
                var bas = DateTime.Today.AddDays(-1);
                var son = (kaynakKalkis > DateTime.Now ? kaynakKalkis : DateTime.Now).Date.AddDays(7);
                var firmaId = otobus.FirmaID;

                var adaylar = (from s in db.Sefer
                               join o in db.Otobus on s.OtobusID equals o.OtobusID
                               join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                               where o.FirmaID == firmaId && s.SeferID != SeferID && s.Durum == SeferDurumlari.Aktif
                                     && s.BaslangicTarihi >= bas && s.BaslangicTarihi <= son
                               select new { s, o.Plaka, o.OtobusID, g.GuzergahAdi }).ToList();

                var sonuc = new List<object>();
                foreach (var a in adaylar.OrderBy(x => SeferPlanlayici.KalkisZamani(x.s)))
                {
                    var kalkis = SeferPlanlayici.KalkisZamani(a.s);
                    // Geçmiş seferlere ve asıl seferden 1 günden fazla önce kalkanlara aktarılmaz
                    if (kalkis < DateTime.Now || kalkis < kaynakKalkis.AddDays(-1)) continue;
                    var d = FiyatServisi.Duraklar(db, a.s.GuzergahID);
                    var i = d.IndexOf(sefer.KalkisYeriID);
                    var j = d.IndexOf(sefer.VarisYeriID);
                    if (i == -1 || j == -1 || i >= j) continue;
                    var dolu = db.Bilet.Where(b => b.SeferID == a.s.SeferID && b.BiletDurumu).Select(b => b.KoltukNo).ToList()
                        .SelectMany(KoltukNumaralari).Count();
                    var kapasite = KoltukSayisi(a.OtobusID);
                    sonuc.Add(new
                    {
                        a.s.SeferID,
                        Metin = string.Format("#{0} {1} - {2:dd.MM.yyyy HH:mm} - {3} (boş {4}/{5})",
                            a.s.SeferID, a.GuzergahAdi, kalkis, a.Plaka, Math.Max(0, kapasite - dolu), kapasite)
                    });
                }
                return Sonuc(true, null, sonuc);
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // İptal/arıza durumunda bir seferin biletlerini başka sefere taşır (koltuk çakışması kontrol edilir).
        [HttpPost]
        public JsonResult BiletleriAktar(int KaynakSeferID, int HedefSeferID)
        {
            if (!OperasyonMu) return Sonuc(false, "Bu işlem için yetkiniz bulunmamaktadır.");
            try
            {
                Sefer kaynak, hedef; Otobus ko, ho; string hata;
                if (!SeferErisimi(KaynakSeferID, out kaynak, out ko, out hata)) return Sonuc(false, hata);
                if (!SeferErisimi(HedefSeferID, out hedef, out ho, out hata)) return Sonuc(false, "Hedef " + hata.ToLower());
                if (ko.FirmaID != ho.FirmaID) return Sonuc(false, "Biletler sadece aynı firmanın seferine aktarılabilir.");
                if (hedef.Durum != SeferDurumlari.Aktif) return Sonuc(false, "Hedef sefer aktif değil.");
                if (SeferPlanlayici.KalkisZamani(hedef) < DateTime.Now) return Sonuc(false, "Hedef seferin kalkış zamanı geçmiş.");

                var duraklar = FiyatServisi.Duraklar(db, hedef.GuzergahID);
                var kapasite = KoltukSayisi(ho.OtobusID);
                var dolu = new HashSet<int>(db.Bilet.Where(b => b.SeferID == HedefSeferID && b.BiletDurumu)
                    .Select(b => b.KoltukNo).ToList().SelectMany(KoltukNumaralari));

                var biletler = db.Bilet.Where(b => b.SeferID == KaynakSeferID && b.BiletDurumu).ToList();
                if (!biletler.Any()) return Sonuc(false, "Bu seferde aktarılacak aktif bilet yok.");

                var notlar = new List<string>();
                var tasinan = 0;
                foreach (var b in biletler.OrderBy(x => x.AlisTarihi))
                {
                    var i = duraklar.IndexOf(b.BaslangicSehirID);
                    var j = duraklar.IndexOf(b.VarisSehirID);
                    if (i == -1 || j == -1 || i >= j)
                    {
                        notlar.Add("PNR " + b.PNR + ": yolcunun şehirleri hedef güzergahta yok, aktarılmadı.");
                        continue;
                    }
                    var koltuklar = KoltukNumaralari(b.KoltukNo);
                    if (!koltuklar.Any()) koltuklar.Add(0);
                    var yeni = new List<int>();
                    foreach (var k in koltuklar)
                    {
                        if (k >= 1 && k <= kapasite && !dolu.Contains(k) && !yeni.Contains(k)) { yeni.Add(k); continue; }
                        var bos = Enumerable.Range(1, Math.Max(0, kapasite)).FirstOrDefault(n => !dolu.Contains(n) && !yeni.Contains(n));
                        if (bos == 0) { yeni = null; break; }
                        yeni.Add(bos);
                    }
                    if (yeni == null)
                    {
                        notlar.Add("PNR " + b.PNR + ": hedef otobüste yeterli boş koltuk yok, aktarılmadı.");
                        continue;
                    }
                    var yeniMetin = string.Join(",", yeni);
                    if (yeniMetin != string.Join(",", koltuklar))
                        notlar.Add("PNR " + b.PNR + ": koltuk " + b.KoltukNo + " → " + yeniMetin);
                    foreach (var k in yeni) dolu.Add(k);
                    b.KoltukNo = yeniMetin;
                    b.SeferID = HedefSeferID;
                    tasinan++;
                }
                db.SaveChanges();

                var msj = tasinan + " bilet #" + HedefSeferID + " numaralı sefere aktarıldı.";
                return Sonuc(tasinan > 0, tasinan > 0 ? msj : "Hiçbir bilet aktarılamadı.", new { notlar });
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // ==========================================================
        // OTOBÜS / ŞOFÖR / GÜZERGAH DEĞİŞİMİ
        // ==========================================================
        [HttpPost]
        public JsonResult OtobusDegistir(int SeferID, int OtobusID, string Kapsam = "bu")
        {
            if (!OperasyonMu) return Sonuc(false, "Bu işlem için yetkiniz bulunmamaktadır.");
            try
            {
                Sefer sefer; Otobus eski; string hata;
                if (!SeferErisimi(SeferID, out sefer, out eski, out hata)) return Sonuc(false, hata);
                if (sefer.Durum != SeferDurumlari.Aktif) return Sonuc(false, "Sadece aktif seferin otobüsü değiştirilebilir.");
                if (OtobusID == sefer.OtobusID) return Sonuc(false, "Sefer zaten bu otobüste.");

                var yeni = db.Otobus.FirstOrDefault(o => o.OtobusID == OtobusID && o.Sil == true);
                if (yeni == null || yeni.FirmaID != eski.FirmaID) return Sonuc(false, "Otobüs bulunamadı.");
                if (yeni.OtobusDurumu == OtobusStatusService.Bakimda) return Sonuc(false, "Seçilen otobüs bakımda.");

                var seferler = KapsamSeferleri(sefer, Kapsam);
                var ids = seferler.Select(s => s.SeferID).ToList();
                var cakisma = SeferPlanlayici.CakismalariBul(db, yeni.OtobusID, null, Araliklar(seferler), ids);
                if (cakisma.Any()) return Sonuc(false, "Seçilen otobüs bu saatlerde dolu: " + string.Join(" ", cakisma.Take(3)));

                var kapasite = KoltukSayisi(yeni.OtobusID);
                var notlar = new List<string>();
                foreach (var s in seferler)
                {
                    // Şoför değişmesin: sefere özel şoför yoksa eski otobüsün şoförü sabitlenir
                    if (!s.SurucuID.HasValue) s.SurucuID = eski.SurucuID;
                    s.OtobusID = yeni.OtobusID;
                    var sid = s.SeferID;
                    foreach (var b in db.Bilet.Where(x => x.SeferID == sid && x.BiletDurumu).ToList())
                        if (KoltukNumaralari(b.KoltukNo).Any(k => k > kapasite))
                            notlar.Add("Sefer #" + sid + " PNR " + b.PNR + ": koltuk " + b.KoltukNo + " yeni otobüste yok (" + kapasite + " koltuk), koltuğu değiştirin.");
                }
                db.SaveChanges();
                OtobusStatusService.RefreshUpcomingStatuses(db, eski.FirmaID);

                var msj = seferler.Count + " seferin otobüsü " + eski.Plaka + " → " + yeni.Plaka + " olarak değişti.";
                return Sonuc(true, msj, new { notlar });
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // Seferin şoförünü değiştirir; Kapsam="bu" sadece bu sefer, diğer değerler sonraki seferleri de kapsar.
        [HttpPost]
        public JsonResult SurucuDegistir(int SeferID, int SurucuID, string Kapsam = "bu")
        {
            if (!OperasyonMu) return Sonuc(false, "Bu işlem için yetkiniz bulunmamaktadır.");
            try
            {
                Sefer sefer; Otobus otobus; string hata;
                if (!SeferErisimi(SeferID, out sefer, out otobus, out hata)) return Sonuc(false, hata);
                if (sefer.Durum != SeferDurumlari.Aktif) return Sonuc(false, "Sadece aktif seferin şoförü değiştirilebilir.");

                var sHata = SurucuAtamaServisi.SurucuDogrula(db, SurucuID, otobus.FirmaID);
                if (sHata != null) return Sonuc(false, sHata);

                var seferler = KapsamSeferleri(sefer, Kapsam);
                var ids = seferler.Select(s => s.SeferID).ToList();
                var cakisma = SeferPlanlayici.CakismalariBul(db, null, SurucuID, Araliklar(seferler), ids);
                if (cakisma.Any()) return Sonuc(false, "Şoför bu saatlerde başka seferde: " + string.Join(" ", cakisma.Take(3)));

                foreach (var s in seferler) s.SurucuID = SurucuID;
                db.SaveChanges();
                return Sonuc(true, seferler.Count + " seferin şoförü değiştirildi.");
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // Seferin güzergahı yerine kullanılabilecek aynı başlangıç-bitişli güzergahları listeler.
        [HttpGet]
        public JsonResult AlternatifGuzergahlar(int SeferID)
        {
            if (!YoneticiMi) return Sonuc(false, "Bu işlem için yetkiniz bulunmamaktadır.");
            Sefer sefer; Otobus otobus; string hata;
            if (!SeferErisimi(SeferID, out sefer, out otobus, out hata)) return Sonuc(false, hata);
            var firmaId = otobus.FirmaID;
            var liste = FirmaGuzergahlari(firmaId)
                .Where(x => x.IlkSehirID == sefer.KalkisYeriID && x.SonSehirID == sefer.VarisYeriID && x.GuzergahID != sefer.GuzergahID)
                .Select(x => new { x.GuzergahID, Metin = x.GuzergahAdi + " (" + x.Duraklar + ")" })
                .ToList();
            return Sonuc(true, null, liste);
        }

        // Seferin güzergahını değiştirir; satılmış biletlerin durakları yeni güzergahta yoksa izin vermez.
        [HttpPost]
        public JsonResult GuzergahDegistir(int SeferID, int GuzergahID)
        {
            if (!YoneticiMi) return Sonuc(false, "Güzergahı sadece firma yöneticisi değiştirebilir.");
            try
            {
                Sefer sefer; Otobus otobus; string hata;
                if (!SeferErisimi(SeferID, out sefer, out otobus, out hata)) return Sonuc(false, hata);
                if (sefer.Durum != SeferDurumlari.Aktif) return Sonuc(false, "Sadece aktif seferin güzergahı değiştirilebilir.");

                var rota = SeferPlanlayici.RotaGetir(db, GuzergahID);
                var rHata = SeferPlanlayici.RotaUygunMu(rota, otobus.FirmaID, Rol == "Admin");
                if (rHata != null) return Sonuc(false, rHata);
                if (rota.IlkSehirID != sefer.KalkisYeriID || rota.SonSehirID != sefer.VarisYeriID)
                    return Sonuc(false, "Yeni güzergah aynı şehirden kalkıp aynı şehre varmalı.");

                var yeniVaris = SeferPlanlayici.KalkisZamani(sefer).AddMinutes((double)(rota.SureSaat * 60m) + sefer.GecikmeDakika);
                var cakisma = SeferPlanlayici.CakismalariBul(db, sefer.OtobusID, sefer.SurucuID ?? otobus.SurucuID,
                    new[] { Tuple.Create(SeferPlanlayici.KalkisZamani(sefer), yeniVaris) }, new[] { sefer.SeferID });

                var notlar = new List<string>();
                foreach (var b in db.Bilet.Where(x => x.SeferID == SeferID && x.BiletDurumu).ToList())
                {
                    var i = rota.Sehirler.IndexOf(b.BaslangicSehirID);
                    var j = rota.Sehirler.IndexOf(b.VarisSehirID);
                    if (i == -1 || j == -1 || i >= j)
                        notlar.Add("PNR " + b.PNR + ": yolcunun bindiği/indiği şehir yeni güzergahta yok, bileti başka sefere aktarın.");
                }

                sefer.GuzergahID = GuzergahID;
                sefer.VarisZamani = yeniVaris;
                db.SaveChanges();
                notlar.AddRange(cakisma.Select(c => "Uyarı: yeni varış saatiyle çakışma: " + c));
                return Sonuc(true, "Güzergah değiştirildi: " + rota.Ad + ". Yeni varış: " + yeniVaris.ToString("dd.MM.yyyy HH:mm"), new { notlar });
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // ==========================================================
        // KOLTUK DEĞİŞİMİ (manuel)
        // ==========================================================
        [HttpPost]
        public JsonResult KoltukDegistir(int BiletID, string KoltukNo)
        {
            if (!OperasyonMu) return Sonuc(false, "Bu işlem için yetkiniz bulunmamaktadır.");
            try
            {
                var bilet = db.Bilet.Find(BiletID);
                if (bilet == null || !bilet.BiletDurumu) return Sonuc(false, "Aktif bilet bulunamadı.");
                Sefer sefer; Otobus otobus; string hata;
                if (!SeferErisimi(bilet.SeferID, out sefer, out otobus, out hata)) return Sonuc(false, "Bilet bulunamadı.");

                var yeni = KoltukNumaralari(KoltukNo);
                var eskiSayi = Math.Max(1, KoltukNumaralari(bilet.KoltukNo).Count);
                if (yeni.Count != eskiSayi) return Sonuc(false, "Bu bilet " + eskiSayi + " koltuk içeriyor; aynı sayıda koltuk girin.");
                var kapasite = KoltukSayisi(otobus.OtobusID);
                if (yeni.Any(k => k < 1 || k > kapasite)) return Sonuc(false, "Koltuk 1 ile " + kapasite + " arasında olmalı.");

                var dolu = new HashSet<int>(db.Bilet.Where(b => b.SeferID == bilet.SeferID && b.BiletDurumu && b.BiletID != BiletID)
                    .Select(b => b.KoltukNo).ToList().SelectMany(KoltukNumaralari));
                var cakisan = yeni.Where(dolu.Contains).ToList();
                if (cakisan.Any()) return Sonuc(false, "Koltuk dolu: " + string.Join(",", cakisan));

                var eski = bilet.KoltukNo;
                bilet.KoltukNo = string.Join(",", yeni);
                db.SaveChanges();
                return Sonuc(true, "PNR " + bilet.PNR + ": koltuk " + eski + " → " + bilet.KoltukNo);
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // ==========================================================
        // SİLME: sadece bileti olmayan sefer silinir; biletli sefer iptal edilir
        // ==========================================================
        [HttpPost]
        public JsonResult SeferSil(int SeferID)
        {
            if (!YoneticiMi) return Sonuc(false, "Seferi sadece firma yöneticisi silebilir.");
            try
            {
                Sefer sefer; Otobus otobus; string hata;
                if (!SeferErisimi(SeferID, out sefer, out otobus, out hata)) return Sonuc(false, hata);
                if (db.Bilet.Any(b => b.SeferID == SeferID))
                    return Sonuc(false, "Bu sefere bilet kesilmiş, silinemez. Seferi iptal edip biletleri başka sefere aktarın.");
                db.Sefer.Remove(sefer);
                db.SaveChanges();
                OtobusStatusService.RefreshUpcomingStatuses(db, otobus.FirmaID);
                return Sonuc(true, "Sefer silindi.");
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // Otobüsün bakım/arıza durumunu ve etkilenen seferleri döner.
        [HttpGet]
        public JsonResult OtobusDurumuKontrol(int OtobusID)
        {
            if (!OperasyonMu) return Sonuc(false, "Bu işlem için yetkiniz bulunmamaktadır.");
            var otobus = db.Otobus.Find(OtobusID);
            var kapsam = KapsamFirmaId;
            if (otobus == null || (kapsam.HasValue && otobus.FirmaID != kapsam.Value))
                return Sonuc(false, "Otobüs bulunamadı.");
            return Json(new { success = true, durum = otobus.OtobusDurumu, durumText = GetOtobusDurumuText(otobus.OtobusDurumu) }, JsonRequestBehavior.AllowGet);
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

        

        // Sefer  Arama - GÜZERGAH SİSTEMİ İLE GÜNCELLENDİ
        private const int AramaGunSayisi = 7;

        // MÜŞTERİ: Nereden-nereye-tarih ile sefer arama; seçilen günden itibaren 7 günün seferleri listelenir.
        [HttpGet]
        public ActionResult Arama(string Nereden, string Nereye, DateTime Tarih)
        {
            // Debug log
            Nereden = (Nereden ?? string.Empty).Trim();
            Nereye = (Nereye ?? string.Empty).Trim();

            // Arama sırasında otobüs durumlarını güncel tut (Bakımda olan seferler listelenmesin)
            OtobusStatusService.RefreshUpcomingStatuses(db);
            
            // Aranan gün ve sonraki günler listelenir (aranan gün en üstte)
            var aramaBas = Tarih.Date;
            var aramaSon = aramaBas.AddDays(AramaGunSayisi);

            var kalkisIds = GetCityIdsByName(Nereden);
            var varisIds = GetCityIdsByName(Nereye);


            if (!kalkisIds.Any() || !varisIds.Any())
            {
                TempData["Mesaj"] = "Şehir bulunamadı.";
                return RedirectToAction("Index", "Anasayfa");
            }

            // Debug log

            // GÜZERGAH SİSTEMİ İLE SEFER ARAMA
            
            // 1. Önce direkt sefer araması (mevcut sistem)
            var direktSeferler = db.Sefer
                .Include("Otobus")
                .Where(s =>
                    kalkisIds.Contains(s.KalkisYeriID) &&
                    varisIds.Contains(s.VarisYeriID) &&
                    s.BaslangicTarihi >= aramaBas && s.BaslangicTarihi < aramaSon &&
                    s.Durum == SeferDurumlari.Aktif &&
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
                    s.BaslangicTarihi >= aramaBas && s.BaslangicTarihi < aramaSon &&
                    s.Durum == SeferDurumlari.Aktif &&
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
            

            // Seferler listesinin boş olup olmadığını kontrol et
            if (!tumUygunSeferler.Any())
            {
                TempData["Mesaj"] = "Bu tarihte ve sonraki " + (AramaGunSayisi - 1) + " günde uygun sefer bulunamadı.";
                return RedirectToAction("Index", "Anasayfa");
            }

            // ViewModel'e dönüştür (FİYAT: güzergah üzerindeki komşu segmentlerden anlık hesaplanır)
            var seferViewModelList = new List<SeferViewModel>();
            var sehirAdlari = db.Sehirler.ToList().ToDictionary(x => x.SehirID, x => x.Sehir);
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
                // Firmanın kendi segment fiyatı varsa o, yoksa ortak fiyat
                if (SeferPlanlayici.KalkisZamani(s) < DateTime.Now) continue; // kalkmış sefer satılmaz
                if (!FiyatServisi.YolculukFiyati(db, guzergahSirasi, basId, varId, s.Otobus.FirmaID, DateTime.Now, out toplamFiyat, out hata))
                {
                    fiyatEksikSeferSayisi++;
                    if (ilkEksikSegmentMesaji == null) ilkEksikSegmentMesaji = hata;
                    continue;
                }

                // Durakların tahmini saatleri (mesafeye göre) ve yolcunun biniş/iniş saatleri
                var kalkisAn = SeferPlanlayici.KalkisZamani(s);
                var saatler = DurakSaatleri.Hesapla(guzergahSirasi, kalkisAn, SeferPlanlayici.VarisZamani(s, s.Guzergah != null ? s.Guzergah.SureSaat : 0));
                var binis = saatler[guzergahSirasi.IndexOf(basId)];
                var inis = saatler[guzergahSirasi.IndexOf(varId)];
                Func<int, string> ad = id => sehirAdlari.ContainsKey(id) ? sehirAdlari[id] : id.ToString();
                var model = s.Otobus.OtobusModel;

                seferViewModelList.Add(new SeferViewModel
                {
                    SeferID = s.SeferID,
                    GuzergahID = s.GuzergahID,
                    BaslangicSehirID = basId,
                    VarisSehirID = varId,
                    FirmaAdi = s.Otobus.Firma.FirmaAdi,
                    KalkisYeri = ad(basId),
                    VarisYeri = ad(varId),
                    KalkisSaati = binis.ToString("HH:mm"),
                    Tarih = binis.ToString("dd.MM.yyyy"),
                    OtobusPlaka = s.Otobus.Plaka,
                    Saat = s.BaslangicTarihi,
                    Fiyat = toplamFiyat,
                    KoltukDuzeni = model != null ? model.KoltukDuzeni : null,
                    KoltukSayisi = model != null ? model.KoltukSayisi : 0,
                    BinisZamani = binis,
                    InisZamani = inis,
                    SureMetni = DurakSaatleri.SureYaz(inis - binis),
                    GuzergahMetni = string.Join(" → ", guzergahSirasi.Select(ad)),
                    Duraklar = guzergahSirasi.Select((id, i) => new DurakSecenek { SehirID = id, Ad = ad(id), Saat = saatler[i].ToString("HH:mm") }).ToList()
                });
            }
            seferViewModelList = seferViewModelList.OrderBy(x => x.BinisZamani).ToList();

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
            TempData["AramaTarihi"] = Tarih.Date;
            return RedirectToAction("OtobusSecme", "Anasayfa");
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
