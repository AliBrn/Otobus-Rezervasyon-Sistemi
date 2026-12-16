using BuSefer.Infrastructure;
using BuSefer.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BuSefer.Controllers
{
    /*
     * ===========================================
     * ADMIN CONTROLLER - ADMİN PANEL YÖNETİMİ
     * ===========================================
     * 
     * Bu controller sistem yöneticisi dashboard'u için kullanılır:
     * 
     * 1. ADMİN DASHBOARD:
     *    - Index(): Sistem geneli istatistikleri
     *    - Degerler model'i ile veri toplama
     *    - Tüm firma verilerini özetleme
     * 
     * 2. İSTATİSTİKLER:
     *    - Toplam firma sayısı
     *    - Toplam personel/kullanıcı sayıları  
     *    - Otobüs ve güzergah istatistikleri
     *    - Bilet satış verileri
     *    - Gelir/gider hesaplamaları
     * 
     * 3. YETKİ KONTROLÜ:
     *    - Sadece Admin rolü erişebilir
     *    - Diğer roller kendi panellerine yönlendirilir
     * 
     * 4. VERİ MODELİ:
     *    - Degerler.cs ViewModel kullanımı
     *    - Dashboard kartları için özelleştirilmiş veriler
     * 
     * NOT: Bu dashboard tüm sistem verilerini gösterir
     *      Firma yetkilileri sadece kendi firma verilerini görür
     */
    public class AdminController : Controller
    {
        // Entity Framework veritabanı bağlantısı
        BuSeferEntities db = new BuSeferEntities();

        // GET: Admin - Admin dashboard sayfası
        public ActionResult Index()
        {
            // GÜVENLİK KONTROLÜ 1: Giriş yapmış mı?
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // GÜVENLİK KONTROLÜ 2: Admin yetkisi var mı?
            var rol = Session["Rol"] as string;
            if (rol != "Admin")
            {
                // Diğer rolleri kendi panellerine yönlendir
                if (rol == "FirmaYetkili")
                    return RedirectToAction("Index", "FirmaPanel");
                if (rol == "Kullanici")
                    return RedirectToAction("Index", "Anasayfa");
                return RedirectToAction("Index", "Login");
            }

            var now = DateTime.Now;
            // DbFunctions sadece LINQ to Entities içinde kullanılabilir; burada normal DateTime kullanıyoruz.
            var today = now.Date;
            var nowTod = now.TimeOfDay;

            // Empty-table safe aggregates (sadece güncel tarih aralığındaki fiyatlar)
            var enDusuk = db.SehirFiyat
                .Where(sf => sf.BaslangicTarihi <= now && sf.BitisTarihi >= now)
                .Select(sf => (decimal?)sf.Fiyat)
                .DefaultIfEmpty(0m)
                .Min() ?? 0m;
            var enYuksek = db.SehirFiyat
                .Where(sf => sf.BaslangicTarihi <= now && sf.BitisTarihi >= now)
                .Select(sf => (decimal?)sf.Fiyat)
                .DefaultIfEmpty(0m)
                .Max() ?? 0m;

            // Toplam gelir: tüm firmalardaki geçerli (iptal edilmemiş) biletler; BiletFiyati indirimden sonraki ödenen tutardır
            var toplamGelir = db.Bilet
                .Where(b => b.BiletDurumu)
                .Select(b => (decimal?)b.BiletFiyati)
                .DefaultIfEmpty(0m)
                .Sum() ?? 0m;

            var toplamHarcamaTutar = db.PersonelHarcama
                .Select(ph => (decimal?)ph.Tutar)
                .DefaultIfEmpty(0m)
                .Sum() ?? 0m;

            // Aktif sefer: durumu Aktif olan (iptal edilmemiş, tamamlanmamış) seferler
            var aktifSefer = db.Sefer.Count(s => s.Durum == SeferDurumlari.Aktif);

            // “Toplam fatura” yerine: bugün kalkan sefer sayısı
            var bugunKalkanSefer = db.Sefer.Count(s => s.Durum != SeferDurumlari.Iptal &&
                System.Data.Entity.DbFunctions.TruncateTime(s.BaslangicTarihi) == today);

            // Rol kümeleri (distinct + çakışma toleranslı)
            var adminUserIds = db.Admin.Select(a => a.KullaniciID);
            var personelUserIds = db.FirmaPersonel.Select(fp => fp.KullaniciID);

            // Aktif çalışan: firma personel (AktifMi=true) + DISTINCT kişi sayısı
            // Admin ile çakışıyorsa admin say, çalışan sayma (tek role düşsün)
            var toplamAktifCalisan = db.FirmaPersonel
                .Where(fp => fp.AktifMi)
                .Select(fp => fp.KullaniciID)
                .Distinct()
                .Count(uid => !adminUserIds.Contains(uid));

            // “Toplam gider” yerine: personel maaş toplamı (aktif çalışanlar) - çakışan admin kullanıcılarını dahil etme
            var toplamPersonelMaas = db.FirmaPersonel
                .Where(fp => fp.AktifMi && !adminUserIds.Contains(fp.KullaniciID))
                .Select(fp => (decimal?)fp.Maas)
                .DefaultIfEmpty(0m)
                .Sum() ?? 0m;

            // Toplam kullanıcı: Admin + FirmaYetkili hariç (kalan “normal kullanıcı”) – tek role düşsün
            var toplamNormalKullanici = db.Kullanici.Count(k => k.Sil != false && !adminUserIds.Contains(k.KullaniciID) && !personelUserIds.Contains(k.KullaniciID));

            var degerler = new Degerler
            {
                // FİRMA İSTATİSTİKLERİ (soft delete filtreli)
                // Toplam firma: sistemde kayıtlı tüm firmalar (aktif/pasif dahil)
                ToplamFirma = db.Firma.Count(f => f.Sil != false),
                ToplamCalisan = toplamAktifCalisan,
                FirmaCalisan = db.FirmaPersonel.Count(),

                // ULAŞIM İSTATİSTİKLERİ
                // Toplam otobüs: sistemde kayıtlı tüm otobüsler (aktif/pasif dahil)
                ToplamOtobus = db.Otobus.Count(o => o.Sil != false),
                // “Toplam güzergah” kartı aktif güzergahı gösterecek; bu alanı genel sayım için koruyoruz.
                TanimliGuzergah = db.Guzergah.Count(),
                ToplamSehir = db.Sehirler.Count(),

                // FİYAT İSTATİSTİKLERİ (empty safe)
                EnDusukFiyat = enDusuk,
                EnYuksekFiyat = enYuksek,

                // KULLANICI İSTATİSTİKLERİ
                ToplamKullanici = toplamNormalKullanici,

                // BİLET VE SATIŞ
                ToplamBilet = db.Bilet.Count(),
                ToplamFatura = bugunKalkanSefer,

                // HARCAMA
                ToplamHarcama = db.PersonelHarcama.Count(),
                ToplamHarcamaTutar = toplamHarcamaTutar,

                // Dashboard ek alanlar
                AktifSefer = aktifSefer,
                AktifGuzergah = db.Guzergah.Count(g => g.AktifMi),
                PasifGuzergah = db.Guzergah.Count(g => !g.AktifMi),
                ToplamGelir = toplamGelir,
                ToplamPersonelMaas = toplamPersonelMaas,
                BugunKalkanSefer = bugunKalkanSefer,

                // Eski alanlar (geriye dönük)
                GelirHarcama = 0m,
                GiderHarcama = toplamHarcamaTutar
            };

            // Dashboard view'ını Degerler modeli ile birlikte döndür
            return View(degerler);
        }
    }
}