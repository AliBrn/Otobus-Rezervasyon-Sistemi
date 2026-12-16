using BuSefer.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using BuSefer.Infrastructure;

namespace BuSefer.Controllers
{
    /*
     * YOLCU CONTROLLER - Satılmış biletlerin yolcu listesi (Admin, firma yöneticisi, yazıhane)
     * - YolcuYonetimi: biletler yolcu bilgileriyle listelenir (firma kullanıcıları kendi firmasını görür).
     * - BiletIptalEt: kalkışa 24 saatten az kalan bilet iptal EDİLEMEZ (kural bilerek tüm rollerde geçerli).
     * - BiletAktifEt: iptal edilen bilet, koltuk boşsa ve sefer kalkmadıysa geri açılır.
     * - Başka firmanın biletine işlem yapılamaz; firma kontrolü durum kontrolünden önce yapılır.
     */
    public class YolcuController : Controller
    {
        private readonly BuSeferEntities db = new BuSeferEntities();

        // GET: /Yolcu/YolcuYonetimi
        public ActionResult YolcuYonetimi()
        {
            if (Session["KullaniciID"] == null)
                return RedirectToAction("Index", "Login");

            var rol = Session["Rol"] as string;
            if (rol != "Admin" && rol != "FirmaYetkili" && rol != "Yazihane")
            {
                if (rol == "Kullanici") return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            int? firmaID = null;
            if (rol == "FirmaYetkili" || rol == "Yazihane")
                firmaID = (int)Session["FirmaID"];

            var list = (from b in db.Bilet
                        join y in db.Yolcu on b.YolcuID equals y.YolcuID
                        join s in db.Sefer on b.SeferID equals s.SeferID
                        join o in db.Otobus on s.OtobusID equals o.OtobusID
                        join g in db.Guzergah on s.GuzergahID equals g.GuzergahID
                        join n1 in db.Sehirler on b.BaslangicSehirID equals n1.SehirID
                        join n2 in db.Sehirler on b.VarisSehirID equals n2.SehirID
                        where !firmaID.HasValue || o.FirmaID == firmaID.Value
                        orderby b.AlisTarihi descending, b.BiletID descending
                        select new YolcuBiletListItemViewModel
                        {
                            BiletID = b.BiletID,
                            PNR = b.PNR,
                            KoltukNo = b.KoltukNo,
                            BiletDurumu = b.BiletDurumu,
                            YolcuAdi = y.Ad + " " + y.Soyad,
                            Telefon = y.Telefon,
                            AlisTarihi = b.AlisTarihi,
                            BiletFiyati = b.BiletFiyati,
                            SeferID = s.SeferID,
                            SeferTarihi = s.BaslangicTarihi,
                            KalkisZamani = s.KalkisZamani,
                            GuzergahAdi = g.GuzergahAdi,
                            Plaka = o.Plaka,
                            Nereden = n1.Sehir,
                            Nereye = n2.Sehir
                        }).ToList();

            return View(list);
        }

        // Bileti iptal eder. KURAL: kalkışa 24 saatten az kalan biletler iptal edilemez (yazıhane dahil).
        [HttpPost]
        public JsonResult BiletIptalEt(int biletID, string iptalNedeni)
        {
            try
            {
                if (Session["KullaniciID"] == null)
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });

                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili" && rol != "Yazihane")
                    return Json(new { success = false, message = "Bu işlem için yetkiniz yok." });

                var bilet = db.Bilet.FirstOrDefault(b => b.BiletID == biletID);
                if (bilet == null)
                    return Json(new { success = false, message = "Bilet bulunamadı." });

                if (rol == "FirmaYetkili" || rol == "Yazihane")
                {
                    var firmaID = (int)Session["FirmaID"];
                    var ok = (from b in db.Bilet
                              join s in db.Sefer on b.SeferID equals s.SeferID
                              join o in db.Otobus on s.OtobusID equals o.OtobusID
                              where b.BiletID == biletID && o.FirmaID == firmaID
                              select b.BiletID).Any();

                    if (!ok)
                        return Json(new { success = false, message = "Sadece kendi firmanızın biletini iptal edebilirsiniz." });
                }

                if (bilet.BiletDurumu == false)
                    return Json(new { success = false, message = "Bu bilet zaten iptal edilmiş." });

                // 24 saat kuralı: kalkışa 24 saatten az kaldıysa iptal yok
                var sefer = db.Sefer.FirstOrDefault(s => s.SeferID == bilet.SeferID);
                if (sefer == null)
                    return Json(new { success = false, message = "Sefer bulunamadı." });

                var kalkis = sefer.BaslangicTarihi.Date.Add(sefer.KalkisZamani);
                var kalan = kalkis - DateTime.Now;
                if (kalan < TimeSpan.FromHours(24))
                    return Json(new { success = false, message = "Kalkışa 24 saatten az kaldığı için bilet iptal edilemez." });

                bilet.BiletDurumu = false;
                bilet.IptalTarihi = DateTime.Now;
                if (!string.IsNullOrWhiteSpace(iptalNedeni))
                {
                    var neden = iptalNedeni.Trim();
                    bilet.IptalNedeni = (neden.Length > 200) ? neden.Substring(0, 200) : neden;
                }
                else
                {
                    bilet.IptalNedeni = null;
                }
                db.SaveChanges();


                return Json(new { success = true, message = "Bilet iptal edildi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }

        // İptal edilmiş bileti geri açar; koltuk o arada başkasına satıldıysa izin vermez.
        [HttpPost]
        public JsonResult BiletAktifEt(int biletID)
        {
            try
            {
                if (Session["KullaniciID"] == null)
                    return Json(new { success = false, message = "Oturum süresi dolmuş. Lütfen tekrar giriş yapın." });

                var rol = Session["Rol"] as string;
                if (rol != "Admin" && rol != "FirmaYetkili" && rol != "Yazihane")
                    return Json(new { success = false, message = "Bu işlem için yetkiniz yok." });

                var bilet = db.Bilet.FirstOrDefault(b => b.BiletID == biletID);
                if (bilet == null)
                    return Json(new { success = false, message = "Bilet bulunamadı." });

                if (rol == "FirmaYetkili" || rol == "Yazihane")
                {
                    var firmaID = (int)Session["FirmaID"];
                    var ok = (from b in db.Bilet
                              join s in db.Sefer on b.SeferID equals s.SeferID
                              join o in db.Otobus on s.OtobusID equals o.OtobusID
                              where b.BiletID == biletID && o.FirmaID == firmaID
                              select b.BiletID).Any();

                    if (!ok)
                        return Json(new { success = false, message = "Sadece kendi firmanızın biletini aktif edebilirsiniz." });
                }

                if (bilet.BiletDurumu == true)
                    return Json(new { success = false, message = "Bu bilet zaten aktif." });

                var sefer = db.Sefer.FirstOrDefault(s => s.SeferID == bilet.SeferID);
                if (sefer == null)
                    return Json(new { success = false, message = "Sefer bulunamadı." });

                if (sefer.Durum != 1)
                    return Json(new { success = false, message = "Sefer aktif değil (iptal/tamamlandı); bilet aktif edilemez." });
                var kalkis = sefer.BaslangicTarihi.Date.Add(sefer.KalkisZamani);
                if (kalkis <= DateTime.Now)
                    return Json(new { success = false, message = "Kalkış geçmiş seferlerde bilet tekrar aktif edilemez." });

                // Koltuk/segment çakışması kontrolü
                if (!KoltukUygunMu(sefer.GuzergahID, bilet.SeferID, bilet.BaslangicSehirID, bilet.VarisSehirID, bilet.KoltukNo, bilet.BiletID))
                    return Json(new { success = false, message = "Bu koltuk ve segment başka bir bilet tarafından alınmış. Aktif edilemez." });

                bilet.BiletDurumu = true;
                bilet.IptalTarihi = null;
                bilet.IptalNedeni = null;
                db.SaveChanges();

                return Json(new { success = true, message = "Bilet tekrar aktif edildi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = HataKaydi.Mesaj(ex) });
            }
        }

        private bool KoltukUygunMu(int guzergahID, int seferID, int baslangicSehirID, int varisSehirID, string koltukNoCsv, int currentBiletId)
        {
            // 1) Şehir sıra map
            var siraMap = db.GuzergahSehirleri
                .Where(gs => gs.GuzergahID == guzergahID)
                .Select(gs => new { gs.SehirID, gs.SiraNo })
                .ToList()
                .ToDictionary(x => x.SehirID, x => x.SiraNo);

            int reqStartSira, reqEndSira;
            if (!siraMap.TryGetValue(baslangicSehirID, out reqStartSira) || !siraMap.TryGetValue(varisSehirID, out reqEndSira))
                return false;

            if (reqStartSira == reqEndSira) return false;
            if (reqStartSira > reqEndSira)
            {
                var tmp = reqStartSira;
                reqStartSira = reqEndSira;
                reqEndSira = tmp;
            }

            if (string.IsNullOrWhiteSpace(koltukNoCsv)) return false;
            var requestedSeats = koltukNoCsv
                .Split(new[] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToList();

            // 2) Aktif biletleri çek (kendisi hariç)
            var biletler = db.Bilet
                .Where(b => b.SeferID == seferID && b.BiletDurumu == true && b.BiletID != currentBiletId)
                .Select(b => new { b.KoltukNo, b.BaslangicSehirID, b.VarisSehirID })
                .ToList();

            foreach (var b in biletler)
            {
                int bStartSira, bEndSira;
                if (!siraMap.TryGetValue(b.BaslangicSehirID, out bStartSira) || !siraMap.TryGetValue(b.VarisSehirID, out bEndSira))
                    continue;
                if (bStartSira == bEndSira) continue;
                if (bStartSira > bEndSira)
                {
                    var tmp = bStartSira;
                    bStartSira = bEndSira;
                    bEndSira = tmp;
                }

                var overlap = Math.Max(reqStartSira, bStartSira) < Math.Min(reqEndSira, bEndSira);
                if (!overlap) continue;

                if (string.IsNullOrEmpty(b.KoltukNo)) continue;
                var otherSeats = b.KoltukNo
                    .Split(new[] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Where(x => x.Length > 0)
                    .ToList();

                // Koltuk çakışması var mı?
                foreach (var rs in requestedSeats)
                {
                    if (otherSeats.Contains(rs))
                        return false;
                }
            }

            return true;
        }
    }
}


