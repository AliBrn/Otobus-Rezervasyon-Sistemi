using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using BuSefer.Infrastructure;

namespace BuSefer.Controllers
{
    /*
     * ŞEHİR YÖNETİMİ ve ŞEHİRLER ARASI FİYAT
     * Akış: 1) Komşu iller arasındaki fiyat burada girilir
     *       2) Güzergah komşu illerle kurulur, toplam fiyat bu fiyatlardan hesaplanır
     *       3) Sefer güzergahla planlanır; bilet = binilen-inilen il arası fiyatların toplamı
     * Firma yöneticisi kendi firmasının fiyatlarını girer (SehirFiyat.FirmaID).
     * Admin ortak fiyatları (FirmaID NULL) yönetir; firmanın fiyatı olmayan yerde ortak fiyat kullanılır.
     * Fiyat yönden bağımsızdır: Malatya ↔ Elazığ tek kayıttır.
     */
    public class SehirController : Controller
    {
        BuSeferEntities db = new BuSeferEntities();

        private string Rol { get { return Session["Rol"] as string; } }
        private bool YetkiliMi { get { return Session["KullaniciID"] != null && (Rol == "Admin" || Rol == "FirmaYetkili"); } }
        private bool AdminMi { get { return Session["KullaniciID"] != null && Rol == "Admin"; } }
        // Fiyat kapsamı: Admin ortak (null), firma yöneticisi kendi firması
        private int? Kapsam { get { return AdminMi ? null : (Session["FirmaID"] as int?); } }

        private JsonResult Sonuc(bool basarili, string mesaj, object ek = null)
        {
            return Json(new { success = basarili, message = mesaj, data = ek }, JsonRequestBehavior.AllowGet);
        }

        // Şehirler ve fiyatlar: firmanın şehirler arası bilet fiyat tablosu.
        public ActionResult Index()
        {
            if (Session["KullaniciID"] == null) return RedirectToAction("Index", "Login");
            if (!YetkiliMi) return RedirectToAction("Index", Rol == "Kullanici" ? "Anasayfa" : "Login");

            var simdi = DateTime.Now;
            var kapsam = Kapsam;
            var sehirAdlari = db.Sehirler.ToList().ToDictionary(s => s.SehirID, s => s.Sehir);

            var kayitlar = db.SehirFiyat.Where(sf => sf.FirmaID == null || (kapsam.HasValue && sf.FirmaID == kapsam.Value)).ToList();
            Func<SehirFiyat, FiyatSatir> donustur = sf => new FiyatSatir
            {
                SehirFiyatID = sf.SehirFiyatID,
                AID = sf.BaslangicSehirID,
                BID = sf.VarisSehirID,
                A = sehirAdlari.ContainsKey(sf.BaslangicSehirID) ? sehirAdlari[sf.BaslangicSehirID] : "?",
                B = sehirAdlari.ContainsKey(sf.VarisSehirID) ? sehirAdlari[sf.VarisSehirID] : "?",
                Fiyat = sf.Fiyat,
                Gecerli = sf.BaslangicTarihi <= simdi && sf.BitisTarihi >= simdi,
                BitisTarihi = sf.BitisTarihi
            };

            // Aynı çiftten birden fazla kayıt varsa geçerli ve en yenisi gösterilir
            Func<IEnumerable<SehirFiyat>, List<FiyatSatir>> tekil = q => q
                .GroupBy(sf => FiyatServisi.Anahtar(sf.BaslangicSehirID, sf.VarisSehirID))
                .Select(g => g.OrderByDescending(x => x.BaslangicTarihi <= simdi && x.BitisTarihi >= simdi).ThenByDescending(x => x.BaslangicTarihi).First())
                .Select(donustur)
                .OrderBy(x => x.A, StringComparer.Create(new CultureInfo("tr-TR"), true)).ThenBy(x => x.B)
                .ToList();

            var ortak = tekil(kayitlar.Where(x => x.FirmaID == null));
            var firmanin = kapsam.HasValue ? tekil(kayitlar.Where(x => x.FirmaID == kapsam.Value)) : new List<FiyatSatir>();
            var firmaAnahtarlari = new HashSet<string>(firmanin.Select(x => FiyatServisi.Anahtar(x.AID, x.BID)));
            foreach (var o in ortak) o.FirmadaVar = firmaAnahtarlari.Contains(FiyatServisi.Anahtar(o.AID, o.BID));

            ViewBag.FirmaFiyatlari = firmanin;
            ViewBag.OrtakFiyatlar = ortak;
            ViewBag.AdminMi = AdminMi;

            // Şehir listesi: komşu sayısı ve fiyatı girilmiş komşu sayısı
            var gecerliAnahtarlar = new HashSet<string>((AdminMi ? ortak : firmanin.Concat(ortak)).Where(x => x.Gecerli).Select(x => FiyatServisi.Anahtar(x.AID, x.BID)));
            var tr = new CultureInfo("tr-TR");
            var adToId = sehirAdlari.GroupBy(kv => kv.Value.Trim().ToLower(tr)).ToDictionary(g => g.Key, g => g.First().Key);
            ViewBag.Sehirler = sehirAdlari
                .OrderBy(kv => kv.Value, StringComparer.Create(tr, true))
                .Select(kv =>
                {
                    var komsuIds = GeoNeighbors.GetNeighbors(kv.Value)
                        .Select(n => n.Trim().ToLower(tr)).Where(adToId.ContainsKey).Select(n => adToId[n]).ToList();
                    return new SehirSatir
                    {
                        SehirID = kv.Key,
                        Sehir = kv.Value,
                        Komsular = string.Join(", ", komsuIds.Select(id => sehirAdlari[id])),
                        KomsuSayisi = komsuIds.Count,
                        FiyatliKomsu = komsuIds.Count(id => gecerliAnahtarlar.Contains(FiyatServisi.Anahtar(kv.Key, id)))
                    };
                }).ToList();

            return View();
        }

        // Seçilen şehrin komşu illerini döner (fiyat girerken öneri için).
        [HttpGet]
        public JsonResult KomsuSehirler(int sehirId)
        {
            if (!YetkiliMi) return Sonuc(false, "Yetkisiz.");
            var sehir = db.Sehirler.Find(sehirId);
            if (sehir == null) return Sonuc(false, "Şehir bulunamadı.");
            var tr = new CultureInfo("tr-TR");
            var komsu = new HashSet<string>(GeoNeighbors.GetNeighbors(sehir.Sehir).Select(x => x.Trim().ToLower(tr)));
            var liste = db.Sehirler.ToList().Where(s => komsu.Contains((s.Sehir ?? "").Trim().ToLower(tr)))
                .OrderBy(s => s.Sehir, StringComparer.Create(tr, true))
                .Select(s => new { s.SehirID, s.Sehir }).ToList();
            return Sonuc(true, null, liste);
        }

        // Ekle / güncelle: aynı çift için kapsamda tek geçerli kayıt
        [HttpPost]
        public JsonResult Kaydet(int BaslangicSehirID, int VarisSehirID, string Fiyat)
        {
            if (!YetkiliMi) return Sonuc(false, "Bu işlem için yetkiniz bulunmamaktadır.");
            if (!AdminMi && !Kapsam.HasValue) return Sonuc(false, "Firma bilgisi bulunamadı, tekrar giriş yapın.");
            try
            {
                decimal fiyat;
                var metin = (Fiyat ?? "").Trim().Replace(" ", "");
                // "150,50" Türkçe ondalık, "150.50" nokta ondalık kabul edilir; binlik ayırıcı kullanılmaz
                if (!decimal.TryParse(metin.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out fiyat))
                    return Sonuc(false, "Fiyatı sayı olarak girin. Örn: 150 veya 150,50");
                if (fiyat <= 0 || fiyat > 100000) return Sonuc(false, "Fiyat 0'dan büyük olmalı.");

                var a = db.Sehirler.Find(BaslangicSehirID);
                var b = db.Sehirler.Find(VarisSehirID);
                if (a == null || b == null) return Sonuc(false, "Şehir bulunamadı.");
                if (!GeoNeighbors.AreNeighbors(a.Sehir, b.Sehir))
                    return Sonuc(false, a.Sehir + " ile " + b.Sehir + " komşu değil. Fiyat sadece komşu iller arasında girilir; uzak iller arası fiyat güzergahta otomatik toplanır.");

                var simdi = DateTime.Now;
                var kapsam = Kapsam;
                var mevcut = db.SehirFiyat.Where(sf => sf.FirmaID == kapsam
                        && ((sf.BaslangicSehirID == a.SehirID && sf.VarisSehirID == b.SehirID) || (sf.BaslangicSehirID == b.SehirID && sf.VarisSehirID == a.SehirID)))
                    .ToList()
                    .OrderByDescending(sf => sf.BitisTarihi)
                    .ToList();

                if (mevcut.Any())
                {
                    var k = mevcut.First();
                    k.Fiyat = fiyat;
                    if (k.BaslangicTarihi > simdi) k.BaslangicTarihi = simdi.AddMinutes(-1);
                    if (k.BitisTarihi < simdi.AddYears(1)) k.BitisTarihi = simdi.AddYears(5);
                    foreach (var fazla in mevcut.Skip(1)) db.SehirFiyat.Remove(fazla);
                    db.SaveChanges();
                    return Sonuc(true, a.Sehir + " ↔ " + b.Sehir + " fiyatı güncellendi: " + fiyat.ToString("N2", new CultureInfo("tr-TR")) + " ₺");
                }

                db.SehirFiyat.Add(new SehirFiyat
                {
                    FirmaID = kapsam,
                    BaslangicSehirID = a.SehirID,
                    VarisSehirID = b.SehirID,
                    Fiyat = fiyat,
                    BaslangicTarihi = simdi.AddMinutes(-1),
                    BitisTarihi = simdi.AddYears(5)
                });
                db.SaveChanges();
                return Sonuc(true, a.Sehir + " ↔ " + b.Sehir + " fiyatı eklendi: " + fiyat.ToString("N2", new CultureInfo("tr-TR")) + " ₺");
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // Şehirler arası fiyat kaydını siler.
        [HttpPost]
        public JsonResult Sil(int SehirFiyatID)
        {
            if (!YetkiliMi) return Sonuc(false, "Bu işlem için yetkiniz bulunmamaktadır.");
            var k = db.SehirFiyat.Find(SehirFiyatID);
            if (k == null || k.FirmaID != Kapsam) return Sonuc(false, "Kayıt bulunamadı.");
            db.SehirFiyat.Remove(k);
            db.SaveChanges();
            return Sonuc(true, AdminMi ? "Ortak fiyat silindi." : "Firma fiyatı silindi; bu iki il arasında artık ortak fiyat (varsa) kullanılır.");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }

    public class FiyatSatir
    {
        public int SehirFiyatID { get; set; }
        public int AID { get; set; }
        public int BID { get; set; }
        public string A { get; set; }
        public string B { get; set; }
        public decimal Fiyat { get; set; }
        public bool Gecerli { get; set; }
        public DateTime BitisTarihi { get; set; }
        public bool FirmadaVar { get; set; }
    }

    public class SehirSatir
    {
        public int SehirID { get; set; }
        public string Sehir { get; set; }
        public string Komsular { get; set; }
        public int KomsuSayisi { get; set; }
        public int FiyatliKomsu { get; set; }
    }
}
