using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using BuSefer.Infrastructure;
using BuSefer.Models;

namespace BuSefer.Controllers
{
    /*
     * GÜZERGAH YÖNETİMİ
     * - Her firma kendi güzergahlarını yönetir (Guzergah.FirmaID). FirmaID NULL olanlar ortak şablondur;
     *   firma yöneticisi şablonu tek tıkla kendi firmasına kopyalar.
     * - Güzergah adım adım oluşturulur: başlangıç ili seçilir, sonra sadece bir önceki ile KOMŞU iller eklenebilir
     *   (Diyarbakır'dan doğrudan İstanbul'a geçilemez; Elazığ, Malatya ... sırayla eklenir).
     * - Kaydederken ters yön (dönüş) güzergahı otomatik oluşturulur / güncellenir.
     * - Fiyat: güzergahtaki her komşu il çifti (segment) için firma kendi fiyatını girer;
     *   girmediği segmentte ortak fiyat kullanılır. Bilet fiyatı = binilen ve inilen il arasındaki segmentlerin toplamı.
     */
    public class GuzergahController : Controller
    {
        BuSeferEntities db = new BuSeferEntities();

        private string Rol { get { return Session["Rol"] as string; } }
        private bool YoneticiMi { get { return Session["KullaniciID"] != null && (Rol == "Admin" || Rol == "FirmaYetkili"); } }
        private bool AdminMi { get { return Session["KullaniciID"] != null && Rol == "Admin"; } }
        private int? FirmaId { get { return Session["FirmaID"] as int?; } }

        private JsonResult Sonuc(bool basarili, string mesaj, object ek = null)
        {
            return Json(new { success = basarili, message = mesaj, data = ek }, JsonRequestBehavior.AllowGet);
        }

        // Düzenleme yetkisi: Admin her şeyi; firma yöneticisi sadece kendi firmasının güzergahını
        private bool DuzenleyebilirMi(Guzergah g)
        {
            if (g == null || !YoneticiMi) return false;
            if (AdminMi) return true;
            return g.FirmaID.HasValue && g.FirmaID == FirmaId;
        }

        private class Durak { public int SehirID; public string Sehir; }

        private Dictionary<int, List<Durak>> DurakHaritasi(ICollection<int> guzergahIds)
        {
            return db.GuzergahSehirleri
                .Where(gs => guzergahIds.Contains(gs.GuzergahID))
                .OrderBy(gs => gs.SiraNo)
                .Select(gs => new { gs.GuzergahID, gs.SehirID, gs.Sehirler.Sehir })
                .ToList()
                .GroupBy(x => x.GuzergahID)
                .ToDictionary(g => g.Key, g => g.Select(x => new Durak { SehirID = x.SehirID, Sehir = x.Sehir }).ToList());
        }

        // Komşu olmayan ardışık durakları döner (boşsa zincir geçerli)
        private static List<string> KomsuOlmayanlar(List<Durak> duraklar)
        {
            var liste = new List<string>();
            for (int i = 0; i + 1 < duraklar.Count; i++)
                if (!GeoNeighbors.AreNeighbors(duraklar[i].Sehir, duraklar[i + 1].Sehir))
                    liste.Add(duraklar[i].Sehir + " → " + duraklar[i + 1].Sehir);
            return liste;
        }

        // =========================
        // LİSTE
        // =========================
        public ActionResult Index()
        {
            if (Session["KullaniciID"] == null) return RedirectToAction("Index", "Login");
            if (!YoneticiMi) return RedirectToAction("Index", Rol == "Kullanici" ? "Anasayfa" : "Login");

            // Numarasız güzergahlara numara ver; ters yönü olmayanın dönüşünü oluştur (gidiş tek, dönüş çift numara)
            var numaraFirmalari = AdminMi
                ? db.Guzergah.Select(x => x.FirmaID).Distinct().ToList()
                : new List<int?> { FirmaId };
            foreach (var nf in numaraFirmalari)
            {
                if (!nf.HasValue && !AdminMi) continue;
                using (var tx = db.Database.BeginTransaction())
                {
                    GuzergahNumara.Tamamla(db, nf, TersOlustur);
                    tx.Commit();
                }
            }

            IQueryable<Guzergah> sorgu = db.Guzergah;
            if (!AdminMi)
            {
                var fid = FirmaId;
                sorgu = sorgu.Where(g => g.FirmaID == fid || g.FirmaID == null);
            }
            var guzler = sorgu.ToList();
            var ids = guzler.Select(g => g.GuzergahID).ToList();
            var duraklar = DurakHaritasi(ids);
            var seferSayilari = db.Sefer.Where(s => ids.Contains(s.GuzergahID) && s.Durum == SeferDurumlari.Aktif)
                .GroupBy(s => s.GuzergahID).Select(g => new { g.Key, Sayi = g.Count() }).ToList()
                .ToDictionary(x => x.Key, x => x.Sayi);
            var firmaAdlari = db.Firma.ToList().ToDictionary(f => f.FirmaID, f => f.FirmaAdi);
            var numaralar = GuzergahNumara.Numaralar(db, ids);

            var simdi = DateTime.Now;
            var satirlar = new List<GuzergahSatir>();
            foreach (var g in guzler)
            {
                List<Durak> d;
                if (!duraklar.TryGetValue(g.GuzergahID, out d)) d = new List<Durak>();
                decimal toplam = 0;
                string fiyatHata = null;
                if (d.Count >= 2)
                    FiyatServisi.YolculukFiyati(db, d.Select(x => x.SehirID).ToList(), d.First().SehirID, d.Last().SehirID, g.FirmaID, simdi, out toplam, out fiyatHata);
                else fiyatHata = "Durak yok";
                int aktifSefer;
                seferSayilari.TryGetValue(g.GuzergahID, out aktifSefer);
                satirlar.Add(new GuzergahSatir
                {
                    GuzergahID = g.GuzergahID,
                    GuzergahNo = numaralar.ContainsKey(g.GuzergahID) ? (int?)numaralar[g.GuzergahID] : null,
                    GuzergahAdi = g.GuzergahAdi,
                    MesafeKm = g.MesafeKm,
                    SureSaat = g.SureSaat,
                    AktifMi = g.AktifMi,
                    FirmaID = g.FirmaID,
                    FirmaAdi = g.FirmaID.HasValue && firmaAdlari.ContainsKey(g.FirmaID.Value) ? firmaAdlari[g.FirmaID.Value] : null,
                    Duraklar = string.Join(" → ", d.Select(x => x.Sehir)),
                    DurakIdleri = string.Join(",", d.Select(x => x.SehirID)),
                    DurakSayisi = d.Count,
                    ToplamFiyat = fiyatHata == null ? (decimal?)toplam : null,
                    FiyatNotu = fiyatHata,
                    KomsulukHatasi = string.Join(", ", KomsuOlmayanlar(d)),
                    AktifSeferSayisi = aktifSefer,
                    Duzenlenebilir = DuzenleyebilirMi(g)
                });
            }

            ViewBag.FirmaGuzergahlari = satirlar.Where(x => x.FirmaID.HasValue).OrderBy(x => x.FirmaAdi).ThenBy(x => x.GuzergahNo ?? int.MaxValue).ThenBy(x => x.GuzergahAdi).ToList();
            ViewBag.Sablonlar = satirlar.Where(x => !x.FirmaID.HasValue).OrderBy(x => x.GuzergahNo ?? int.MaxValue).ThenBy(x => x.GuzergahAdi).ToList();
            ViewBag.AdminMi = AdminMi;
            ViewBag.SehirList = db.Sehirler.OrderBy(s => s.Sehir).Select(s => new SelectListItem { Value = s.SehirID.ToString(), Text = s.Sehir }).ToList();
            return View();
        }

        // Bir ilin komşu illeri (veritabanındaki şehir kayıtlarıyla)
        [HttpGet]
        public JsonResult KomsuSehirler(int sehirId)
        {
            if (!YoneticiMi) return Sonuc(false, "Yetkisiz.");
            var sehir = db.Sehirler.Find(sehirId);
            if (sehir == null) return Sonuc(false, "Şehir bulunamadı.");
            var komsuAdlar = GeoNeighbors.GetNeighbors(sehir.Sehir);
            var tr = CultureInfo.GetCultureInfo("tr-TR");
            var komsuSet = new HashSet<string>(komsuAdlar.Select(x => x.Trim().ToLower(tr)));
            var liste = db.Sehirler.ToList()
                .Where(s => komsuSet.Contains((s.Sehir ?? "").Trim().ToLower(tr)))
                .OrderBy(s => s.Sehir)
                .Select(s => new { s.SehirID, s.Sehir })
                .ToList();
            return Sonuc(true, null, liste);
        }

        // =========================
        // KAYDET (yeni / düzenle) + ters güzergah
        // =========================
        [HttpPost]
        public JsonResult GuzergahKaydet(int? guzergahId, string guzergahAdi, int[] sehirIdSirasi, int mesafeKm, string sureSaat, bool aktifMi, int? firmaId = null)
        {
            if (!YoneticiMi) return Sonuc(false, "Güzergahları sadece firma yöneticisi düzenleyebilir.");
            try
            {
                decimal sure;
                if (!TryParseDecimalFlexible(sureSaat, out sure) || sure <= 0 || sure > 72)
                    return Sonuc(false, "Yolculuk süresi (saat) 0'dan büyük olmalı. Örn: 21 veya 21,5");
                if (mesafeKm < 0) mesafeKm = 0;
                if (sehirIdSirasi == null || sehirIdSirasi.Length < 2) return Sonuc(false, "En az 2 il eklemelisiniz.");
                if (sehirIdSirasi.Distinct().Count() != sehirIdSirasi.Length) return Sonuc(false, "Aynı il güzergahta iki kez olamaz.");

                var sehirler = db.Sehirler.Where(s => sehirIdSirasi.Contains(s.SehirID)).ToList();
                if (sehirler.Count != sehirIdSirasi.Length) return Sonuc(false, "Seçilen illerden bazıları bulunamadı.");
                var duraklar = sehirIdSirasi.Select(id => new Durak { SehirID = id, Sehir = sehirler.First(s => s.SehirID == id).Sehir }).ToList();
                var komsuDegil = KomsuOlmayanlar(duraklar);
                if (komsuDegil.Any())
                    return Sonuc(false, "Ardışık iller komşu olmalı. Komşu olmayan geçiş: " + string.Join(", ", komsuDegil) + ". Aradaki illeri sırayla ekleyin.");

                Guzergah g;
                int? hedefFirma;
                if (guzergahId.HasValue)
                {
                    g = db.Guzergah.Find(guzergahId.Value);
                    if (!DuzenleyebilirMi(g)) return Sonuc(false, "Bu güzergahı düzenleyemezsiniz. Ortak şablonsa önce firmanıza kopyalayın.");
                    hedefFirma = g.FirmaID;
                    var eskiSira = FiyatServisi.Duraklar(db, g.GuzergahID);
                    if (!eskiSira.SequenceEqual(sehirIdSirasi) && db.Sefer.Any(s => s.GuzergahID == g.GuzergahID && s.Durum == SeferDurumlari.Aktif))
                        return Sonuc(false, "Bu güzergahta aktif seferler var; durakları değiştirilemez. Yeni bir güzergah oluşturup seferlerde 'Güzergah değiştir' kullanın. (Süre, mesafe ve aktiflik değiştirilebilir.)");
                }
                else
                {
                    hedefFirma = AdminMi ? firmaId : FirmaId;   // Admin firma seçmezse ortak şablon oluşur
                    g = null;
                }

                var ad = NormalizeGuzergahAdi(guzergahAdi);
                if (string.IsNullOrWhiteSpace(ad)) ad = duraklar.First().Sehir + " - " + duraklar.Last().Sehir;
                var adKucuk = ad.ToLower();
                var gid = g != null ? g.GuzergahID : 0;
                if (db.Guzergah.Any(x => x.FirmaID == hedefFirma && x.GuzergahID != gid && x.GuzergahAdi.ToLower() == adKucuk))
                    return Sonuc(false, "Bu isimde bir güzergahınız zaten var: " + ad + ". Farklı bir ad yazın (ör. \"" + ad + " (Sivas üzerinden)\").");

                string tersNot;
                using (var tx = db.Database.BeginTransaction())
                {
                    if (g == null)
                    {
                        g = new Guzergah { FirmaID = hedefFirma };
                        db.Guzergah.Add(g);
                    }
                    g.GuzergahAdi = ad;
                    g.MesafeKm = mesafeKm;
                    g.SureSaat = sure;
                    g.AktifMi = aktifMi;
                    db.SaveChanges();
                    DuraklariYaz(g.GuzergahID, sehirIdSirasi.ToList());
                    db.SaveChanges();

                    tersNot = TersGuzergahiHazirla(g, duraklar);
                    GuzergahNumara.Tamamla(db, hedefFirma);
                    tx.Commit();
                }
                var no = GuzergahNumara.Numara(db, g.GuzergahID);
                var tersNo = sonTersId.HasValue ? GuzergahNumara.Numara(db, sonTersId.Value) : null;
                var noNotu = no.HasValue ? " Numarası: " + no.Value + (tersNo.HasValue ? ", dönüşün numarası: " + tersNo.Value : "") + "." : "";
                return Sonuc(true, "Güzergah kaydedildi: " + ad + "." + noNotu + " " + tersNot);
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        private void DuraklariYaz(int guzergahId, List<int> sira)
        {
            var eski = db.GuzergahSehirleri.Where(gs => gs.GuzergahID == guzergahId).ToList();
            db.GuzergahSehirleri.RemoveRange(eski);
            db.SaveChanges();
            for (int i = 0; i < sira.Count; i++)
                db.GuzergahSehirleri.Add(new GuzergahSehirleri { GuzergahID = guzergahId, SehirID = sira[i], SiraNo = i + 1 });
        }

        private int? sonTersId;   // TersGuzergahiHazirla'nın bulduğu ya da oluşturduğu dönüş

        // Numaralandırma sırasında ters yönü olmayan eski güzergah için dönüşü oluşturur
        private int? TersOlustur(int guzergahId)
        {
            var g = db.Guzergah.Find(guzergahId);
            List<Durak> d;
            if (g == null || !DurakHaritasi(new[] { guzergahId }).TryGetValue(guzergahId, out d) || d.Count < 2) return null;
            TersGuzergahiHazirla(g, d);
            return sonTersId;
        }

        // Aynı firmada tam ters sıralı güzergah yoksa oluşturur; varsa süre/mesafe/aktifliği eşitler
        private string TersGuzergahiHazirla(Guzergah g, List<Durak> duraklar)
        {
            sonTersId = null;
            var ters = duraklar.Select(d => d.SehirID).Reverse().ToList();
            var firma = g.FirmaID;
            var adaylar = db.Guzergah.Where(x => x.FirmaID == firma && x.GuzergahID != g.GuzergahID).Select(x => x.GuzergahID).ToList();
            var harita = DurakHaritasi(adaylar);
            var mevcutId = harita.Where(kv => kv.Value.Select(d => d.SehirID).SequenceEqual(ters)).Select(kv => (int?)kv.Key).FirstOrDefault();
            if (mevcutId.HasValue)
            {
                var t = db.Guzergah.Find(mevcutId.Value);
                t.MesafeKm = g.MesafeKm;
                t.SureSaat = g.SureSaat;
                t.AktifMi = g.AktifMi;
                db.SaveChanges();
                sonTersId = t.GuzergahID;
                return "Dönüş güzergahı da güncellendi: " + t.GuzergahAdi + ".";
            }

            var temelAd = duraklar.Last().Sehir + " - " + duraklar.First().Sehir;
            var ad = temelAd;
            for (int n = 2; db.Guzergah.Any(x => x.FirmaID == firma && x.GuzergahAdi.ToLower() == ad.ToLower()); n++)
                ad = temelAd + " (" + n + ")";
            var yeni = new Guzergah { GuzergahAdi = ad, FirmaID = firma, MesafeKm = g.MesafeKm, SureSaat = g.SureSaat, AktifMi = g.AktifMi };
            db.Guzergah.Add(yeni);
            db.SaveChanges();
            DuraklariYaz(yeni.GuzergahID, ters);
            db.SaveChanges();
            sonTersId = yeni.GuzergahID;
            return "Dönüş güzergahı otomatik oluşturuldu: " + ad + ".";
        }

        // =========================
        // ORTAK ŞABLONU FİRMAYA KOPYALA
        // =========================
        [HttpPost]
        public JsonResult SablonKopyala(int guzergahId)
        {
            if (!YoneticiMi || AdminMi || !FirmaId.HasValue) return Sonuc(false, "Şablonu firma yöneticisi kendi firmasına kopyalar.");
            try
            {
                var sablon = db.Guzergah.Find(guzergahId);
                if (sablon == null || sablon.FirmaID.HasValue) return Sonuc(false, "Şablon bulunamadı.");
                var d = DurakHaritasi(new[] { guzergahId });
                if (!d.ContainsKey(guzergahId) || d[guzergahId].Count < 2) return Sonuc(false, "Şablonda en az 2 durak olmalı.");
                var duraklar = d[guzergahId];
                var sira = duraklar.Select(x => x.SehirID).ToList();

                var firma = FirmaId.Value;
                var firmaninkiler = db.Guzergah.Where(x => x.FirmaID == firma).Select(x => x.GuzergahID).ToList();
                if (DurakHaritasi(firmaninkiler).Any(kv => kv.Value.Select(x => x.SehirID).SequenceEqual(sira)))
                    return Sonuc(false, "Firmanızda aynı duraklara sahip güzergah zaten var.");

                var ad = sablon.GuzergahAdi;
                for (int n = 2; db.Guzergah.Any(x => x.FirmaID == firma && x.GuzergahAdi.ToLower() == ad.ToLower()); n++)
                    ad = sablon.GuzergahAdi + " (" + n + ")";

                string tersNot;
                using (var tx = db.Database.BeginTransaction())
                {
                    var g = new Guzergah { GuzergahAdi = ad, FirmaID = firma, MesafeKm = sablon.MesafeKm, SureSaat = sablon.SureSaat, AktifMi = true };
                    db.Guzergah.Add(g);
                    db.SaveChanges();
                    DuraklariYaz(g.GuzergahID, sira);
                    db.SaveChanges();
                    tersNot = TersGuzergahiHazirla(g, duraklar);
                    GuzergahNumara.Tamamla(db, firma);
                    tx.Commit();
                }

                var msj = "Şablon firmanıza kopyalandı: " + ad + ". " + tersNot;
                var komsuDegil = KomsuOlmayanlar(duraklar);
                if (komsuDegil.Any()) msj += " Dikkat: şablonda komşu olmayan geçiş var (" + string.Join(", ", komsuDegil) + "); düzenleyip aradaki illeri ekleyin.";
                if (sablon.SureSaat <= 0) msj += " Yolculuk süresi girilmemiş; sefer planlamadan önce süreyi girin.";
                return Sonuc(true, msj);
            }
            catch (Exception ex)
            {
                return Sonuc(false, HataKaydi.Mesaj(ex));
            }
        }

        // Güzergahı aktif/pasif yapar (pasif güzergahla yeni sefer planlanamaz).
        [HttpPost]
        public JsonResult GuzergahAktiflikGuncelle(int guzergahId, bool aktifMi)
        {
            var g = db.Guzergah.Find(guzergahId);
            if (!DuzenleyebilirMi(g)) return Sonuc(false, "Bu güzergahı düzenleyemezsiniz.");
            g.AktifMi = aktifMi;
            db.SaveChanges();
            return Sonuc(true, "Güzergah " + (aktifMi ? "aktif" : "pasif") + " yapıldı.");
        }

        // Güzergahı siler; seferlerde kullanılmışsa silinmez, pasife alınması önerilir.
        [HttpPost]
        public JsonResult GuzergahSil(int guzergahId)
        {
            var g = db.Guzergah.Find(guzergahId);
            if (!DuzenleyebilirMi(g)) return Sonuc(false, "Bu güzergahı silemezsiniz.");
            if (db.Sefer.Any(s => s.GuzergahID == guzergahId))
                return Sonuc(false, "Bu güzergah seferlerde kullanılmış; silmek yerine pasif yapın.");
            using (var tx = db.Database.BeginTransaction())
            {
                db.GuzergahSehirleri.RemoveRange(db.GuzergahSehirleri.Where(gs => gs.GuzergahID == guzergahId).ToList());
                db.Guzergah.Remove(g);
                db.SaveChanges();
                tx.Commit();
            }
            return Sonuc(true, "Güzergah silindi.");
        }

        // Güzergah kurarken canlı fiyat: her ara durak çiftinin şehirler arası fiyatı ve toplam
        [HttpPost]
        public JsonResult RotaFiyati(int[] sehirIds)
        {
            if (!YoneticiMi) return Sonuc(false, "Yetkisiz.");
            var ids = (sehirIds ?? new int[0]).ToList();
            if (ids.Count < 2) return Sonuc(true, null, new { segmentler = new object[0], toplam = 0m, eksik = 0 });
            var harita = FiyatServisi.SegmentHaritasi(db, ids, AdminMi ? null : FirmaId, DateTime.Now);
            var adlar = db.Sehirler.Where(s => ids.Contains(s.SehirID)).ToList().ToDictionary(s => s.SehirID, s => s.Sehir);
            var liste = new List<object>();
            decimal toplam = 0; int eksik = 0;
            for (int i = 0; i + 1 < ids.Count; i++)
            {
                Tuple<decimal, bool> f;
                var bulundu = harita.TryGetValue(FiyatServisi.Anahtar(ids[i], ids[i + 1]), out f);
                if (bulundu) toplam += f.Item1; else eksik++;
                liste.Add(new
                {
                    Metin = (adlar.ContainsKey(ids[i]) ? adlar[ids[i]] : "?") + " - " + (adlar.ContainsKey(ids[i + 1]) ? adlar[ids[i + 1]] : "?"),
                    Fiyat = bulundu ? (decimal?)f.Item1 : null,
                    Kaynak = !bulundu ? "Fiyat yok" : (f.Item2 ? "Firma fiyatı" : "Ortak fiyat")
                });
            }
            return Sonuc(true, null, new { segmentler = liste, toplam, eksik });
        }

        // =========================
        // SEGMENT FİYATLARI (firmaya özel)
        // =========================
        [HttpGet]
        public JsonResult SegmentFiyatlari(int guzergahId)
        {
            var g = db.Guzergah.Find(guzergahId);
            if (!DuzenleyebilirMi(g)) return Sonuc(false, "Bu güzergahın fiyatlarını düzenleyemezsiniz.");
            var d = DurakHaritasi(new[] { guzergahId });
            if (!d.ContainsKey(guzergahId) || d[guzergahId].Count < 2) return Sonuc(false, "Güzergahta durak yok.");
            var duraklar = d[guzergahId];
            var ids = duraklar.Select(x => x.SehirID).ToList();
            var simdi = DateTime.Now;
            var firmaninki = g.FirmaID.HasValue ? FiyatServisi.SegmentHaritasi(db, ids, g.FirmaID, simdi) : null;
            var ortak = FiyatServisi.SegmentHaritasi(db, ids, null, simdi);

            var liste = new List<object>();
            for (int i = 0; i + 1 < duraklar.Count; i++)
            {
                decimal oFiyat;
                Tuple<decimal, bool> f = null;
                var firmaVar = firmaninki != null && firmaninki.TryGetValue(FiyatServisi.Anahtar(ids[i], ids[i + 1]), out f) && f.Item2;
                var fFiyat = firmaVar ? f.Item1 : 0m;
                var ortakVar = FiyatServisi.SegmentFiyati(ortak, ids[i], ids[i + 1], out oFiyat);
                liste.Add(new
                {
                    A = ids[i], B = ids[i + 1],
                    Metin = duraklar[i].Sehir + " ↔ " + duraklar[i + 1].Sehir,
                    FirmaFiyati = firmaVar ? (decimal?)fFiyat : null,
                    OrtakFiyat = ortakVar ? (decimal?)oFiyat : null
                });
            }
            return Sonuc(true, null, new { ortakMi = !g.FirmaID.HasValue, segmentler = liste });
        }

        // fiyatlar: "A-B-Fiyat" listesi; boş fiyat = firmaya özel fiyatı kaldır (ortak fiyata dön)
        [HttpPost]
        public JsonResult SegmentFiyatKaydet(int guzergahId, string[] fiyatlar)
        {
            var g = db.Guzergah.Find(guzergahId);
            if (!DuzenleyebilirMi(g)) return Sonuc(false, "Bu güzergahın fiyatlarını düzenleyemezsiniz.");
            var ids = FiyatServisi.Duraklar(db, guzergahId);
            var simdi = DateTime.Now;
            var degisen = 0;
            foreach (var satir in fiyatlar ?? new string[0])
            {
                var p = (satir ?? "").Split('|');
                int a, b;
                if (p.Length != 3 || !int.TryParse(p[0], out a) || !int.TryParse(p[1], out b)) continue;
                var ia = ids.IndexOf(a);
                if (ia == -1 || ia + 1 >= ids.Count || ids[ia + 1] != b) continue; // sadece güzergahtaki komşu çiftler

                var firma = g.FirmaID;
                var mevcut = db.SehirFiyat.Where(sf => sf.FirmaID == firma && sf.BaslangicTarihi <= simdi && sf.BitisTarihi >= simdi
                    && ((sf.BaslangicSehirID == a && sf.VarisSehirID == b) || (sf.BaslangicSehirID == b && sf.VarisSehirID == a))).ToList();

                decimal fiyat;
                if (string.IsNullOrWhiteSpace(p[2]))
                {
                    if (firma.HasValue && mevcut.Any()) { foreach (var m in mevcut) m.BitisTarihi = simdi; degisen++; }
                    continue;
                }
                if (!TryParseDecimalFlexible(p[2], out fiyat) || fiyat <= 0 || fiyat > 100000)
                    return Sonuc(false, "Geçersiz fiyat: " + p[2]);
                if (mevcut.Any())
                {
                    if (mevcut[0].Fiyat != fiyat) { mevcut[0].Fiyat = fiyat; degisen++; }
                }
                else
                {
                    db.SehirFiyat.Add(new SehirFiyat
                    {
                        FirmaID = firma,
                        BaslangicSehirID = a,
                        VarisSehirID = b,
                        Fiyat = fiyat,
                        BaslangicTarihi = simdi.AddMinutes(-1),
                        BitisTarihi = simdi.AddYears(5)
                    });
                    degisen++;
                }
            }
            db.SaveChanges();
            return Sonuc(true, degisen + " segment fiyatı kaydedildi. Bu fiyatlar firmanızın bu iller arasındaki tüm güzergahlarında (gidiş ve dönüş) geçerlidir.");
        }

        // =========================
        // YARDIMCILAR
        // =========================
        private static string NormalizeGuzergahAdi(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            // GuzergahAdi kolonu varchar: "→" saklanamıyor (› olarak bozuluyor), ayraç " - "
            var s = input.Trim().Replace("->", "-").Replace("→", "-").Replace("›", "-").Replace(">", "-");
            while (s.Contains("  ")) s = s.Replace("  ", " ");
            s = s.Replace(" -", "-").Replace("- ", "-").Replace("-", " - ");
            while (s.Contains("  ")) s = s.Replace("  ", " ");
            return s.Trim();
        }

        private static bool TryParseDecimalFlexible(string input, out decimal value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;
            var s = input.Trim();
            var tr = CultureInfo.GetCultureInfo("tr-TR");
            if (s.Contains(".") && !s.Contains(","))
                return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
            if (decimal.TryParse(s, NumberStyles.Number, tr, out value)) return true;
            return decimal.TryParse(s.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }

    public class GuzergahSatir
    {
        public int GuzergahID { get; set; }
        public int? GuzergahNo { get; set; }
        public string GuzergahAdi { get; set; }
        public int MesafeKm { get; set; }
        public decimal SureSaat { get; set; }
        public bool AktifMi { get; set; }
        public int? FirmaID { get; set; }
        public string FirmaAdi { get; set; }
        public string Duraklar { get; set; }
        public string DurakIdleri { get; set; }
        public int DurakSayisi { get; set; }
        public decimal? ToplamFiyat { get; set; }
        public string FiyatNotu { get; set; }
        public string KomsulukHatasi { get; set; }
        public int AktifSeferSayisi { get; set; }
        public bool Duzenlenebilir { get; set; }
    }
}
