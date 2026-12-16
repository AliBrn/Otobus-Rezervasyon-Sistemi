# BuSefer · Otobüs Bilet Sistemi

> **kolay biletin adresi.** Yolcunun internetten bilet aldığı, yazıhanenin gişeden bilet kestiği, şoförün yolcu yoklaması aldığı, otobüs firmalarının filosunu ve seferlerini yönettiği, adminin de bütün sistemi denetlediği çok firmalı bir otobüs bileti platformu.

![Müşteri ana sayfası](docs/gorseller/02-musteri-anasayfa.jpg)

---

## İçindekiler

1. [Öne çıkan özellikler](#öne-çıkan-özellikler)
2. [Roller ve yetkiler](#roller-ve-yetkiler)
3. [Test hesapları](#test-hesapları)
4. [Rol rol ekranlar](#rol-rol-ekranlar)
5. [Bilet satın alma akışı](#bilet-satın-alma-akışı)
6. [İş kuralları](#iş-kuralları)
7. [Güvenlik](#güvenlik)
8. [Kullanılan teknolojiler](#kullanılan-teknolojiler)
9. [Kurulum](#kurulum)
10. [Klasör yapısı](#klasör-yapısı)

---

## Öne çıkan özellikler

| Alan | Neler var |
| --- | --- |
| **Online bilet** | Nereden, nereye ve tarihle arama yapılır; seçilen günden itibaren 7 günün seferleri listelenir. Biniş ve iniş durağı seçilebilir, fiyat bu ikisine göre hesaplanır. Koltuk 2+1 ya da 2+2 plan üzerinden seçilir; cinsiyete göre yan koltuk kontrolü yapılır. Ardından kartla ödeme yapılır ve PNR verilir. |
| **İndirimler** | Firmaya özel kupon kodları (yüzde ya da sabit tutar, tarih aralığı, kullanım limiti) ve sadık yolcu kuralları (ör. 30 günde 3 sefer yapana %10). |
| **Gişe satışı** | Yazıhane, koltuk planından boş koltuğa tıklar; yolcunun adını, soyadını, T.C. numarasını, telefonunu ve ödeme şeklini girerek bilet keser. "Ücret tahsil edildi" onayı olmadan bilet kesilmez. |
| **Şoför ekranı** | Şoför sefer yolcu listesini ve durak planını (tahmini saatler, hangi durakta kaç kişinin binip ineceği) görür. "Bindi" anahtarıyla yoklama alır, gecikme bildirir ve listeyi yazdırır. |
| **Sefer planlama** | Sefer planı gidiş-dönüş ve dinlenme günleriyle tek seferde oluşturulur, kaydetmeden önce önizlenir. Seferin şoförü, güzergahı ya da otobüsü değiştirilebilir; biletler başka sefere aktarılabilir. |
| **Güzergah ve fiyat** | Güzergah il il kurulur ve komşu iller öneri olarak çıkar. Toplam fiyat, şehirler arası fiyat tablosundan kendiliğinden hesaplanır. Bir güzergah kaydedilince dönüş yönü de otomatik oluşur. |
| **Filo** | Otobüs, plaka ve koltuk düzeni yönetilir. "Bir şoför = bir otobüs" kuralı uygulanır, bakım ve arıza durumu izlenir. Filo durumu ve sefer haritası ekranları vardır. |
| **Personel** | Çalışan, sürücü ve yazıhane personeli yönetilir; maaş ve harcama kayıtları tutulur, gelir ve gider analizleri görülür. |
| **PNR sorgulama** | Giriş yapmadan PNR ile bilet sorgulanabilir. |

---

## Roller ve yetkiler

Sistemde **3 ana taraf** vardır: **müşteri (yolcu)**, **satıcı (otobüs firması ve personeli)** ve **admin (platform yöneticisi)**. Satıcı tarafı, firma içindeki görevine göre 4 role ayrılır.

```
                      ┌──────────────┐
                      │    ADMIN     │  Tüm firmalar, tüm kullanıcılar
                      └──────┬───────┘
          ┌──────────────────┴──────────────────┐
   ┌──────┴───────┐                     ┌───────┴──────┐
   │   MÜŞTERİ    │                     │    FİRMA     │
   │   (Yolcu)    │                     │  (Satıcı)    │
   └──────────────┘                     └───────┬──────┘
                    ┌──────────────┬────────────┼──────────────┐
             ┌──────┴─────┐ ┌──────┴─────┐ ┌────┴─────┐ ┌──────┴─────┐
             │   Firma    │ │  Yazıhane  │ │  Şoför   │ │  Çalışan   │
             │  Yöneticisi│ │   (gişe)   │ │ (sürücü) │ │            │
             └────────────┘ └────────────┘ └──────────┘ └────────────┘
```

### 1. Müşteri (Yolcu) — `Kullanici` rolü
Sitenin vitrin tarafını kullanır. Herkes **Kayıt Ol** sayfasından müşteri olabilir.
- Sefer arar, biniş ve iniş durağını seçer, koltuk seçer ve kartla öder.
- Kupon kodu kullanır; sadık yolcu indirimi kendiliğinden uygulanır.
- **Profilim** sayfasında biletlerini görür ve kalkışa 24 saatten fazla kalan biletini iptal eder.
- Bilgilerini ve şifresini günceller; İletişim formundan şikayet ya da öneri gönderir.
- Panel sayfalarına giremez.

### 2. Firma Yöneticisi (Firma Yetkilisi) — `FirmaYetkili` rolü
Bir otobüs firmasının sahibi ya da müdürüdür ve firmasının her şeyini yönetir.
- **Personel:** çalışan, şoför ve yazıhane ekler; maaş ve harcama kayıtlarını tutar.
- **Filo:** otobüs ekler, düzenler ve şoför atar.
- **Fiyat ve güzergah:** şehirler arası fiyat tablosunu doldurur, güzergahları kurar.
- **Sefer:** sefer planı oluşturur; şoförü, güzergahı ya da otobüsü değiştirir, biletleri başka sefere aktarır.
- **Satış:** bilet işlemlerini, yolcu listesini ve gişe satışını kullanır; kupon ve sadakat kurallarını tanımlar.
- **Raporlar:** gelir ve gider analizlerini görür.
- Yalnızca **kendi firmasının** verisini görür; başka firmanın biletine ya da seferine dokunamaz.

### 3. Yazıhane (Gişe görevlisi) — `Yazihane` rolü, YetkiTipi 4
Otogardaki bilet satış noktasıdır.
- **Bilet İşlemleri:** seferlerin doluluğunu, gelirini ve yolcu sayısını görür, koltuk planını açar.
- **Gişeden bilet keser:** biniş ve iniş durağını, ad, soyad, T.C. numarası, telefon, cinsiyet, ödeme şekli (nakit, kredi kartı POS ya da havale/EFT) ve varsa kuponu girer. Ücret kendiliğinden hesaplanır; "ödendi" onayı verilmeden bilet kesilmez.
- **Yolcu Yönetimi:** bileti iptal eder ya da iptali geri alır (24 saat kuralı geçerlidir).
- Sefer listesini görür, şoför değiştirme gibi operasyon işlerini yapar. Güzergah, fiyat ve personel yönetemez.

### 4. Şoför (Sürücü) — `Personel` rolü, YetkiTipi 3
- **Personel Paneli'nde** kendi bilgilerini, harcamalarını ve **kendi seferlerini** görür.
- **Yolcular** sayfasında şunlar vardır: biletli yolcular, binen ve henüz binmeyen sayısı, durak durak plan, "Bindi" yoklaması, arama, yazdırma ve gecikme bildirimi.
- Yoklama kalkıştan 3 saat önce açılır, varıştan 2 saat sonra kapanır.
- Başka seferin yolcu listesini göremez.

### 5. Çalışan — `Personel` rolü, YetkiTipi 2
- Personel Paneli'nde yalnızca kendi bilgilerini ve kendisine yazılan harcamaları görür.
- Ayarlar sayfasından bilgilerini ve şifresini değiştirir. Yönetim sayfalarına giremez.

### 6. Admin — `Admin` rolü
Platformun sahibidir.
- **Admin Dashboard:** toplam firma, çalışan, sefer, otobüs, bilet ve gelir istatistikleri.
- **Firma Yönetimi:** firma ekleme, düzenleme ve pasife alma.
- **Üye İşlemleri:** kullanıcıyı Admin, Firma Yetkilisi ya da Kullanıcı yapma ve pasife alma. Son admin düşürülemez.
- Firma yöneticisinin bütün ekranlarını **herhangi bir firma için** kullanabilir.
- Admin bakım işlemlerini (toplu fiyat yeniden hesaplama gibi) yapabilir.

### Yetki tablosu

| Sayfa / işlem | Müşteri | Yazıhane | Şoför | Çalışan | Firma Yön. | Admin |
| --- | :-: | :-: | :-: | :-: | :-: | :-: |
| Sefer arama, online bilet, Profilim | ✅ | | | | | |
| Personel Paneli (kendi bilgileri) | | ✅ | ✅ | ✅ | | |
| Sefer yolcu listesi ve yoklama | | | ✅ (kendi seferi) | | | |
| Bilet İşlemleri, gişe satışı | | ✅ | | | ✅ | ✅ |
| Yolcu Yönetimi (iptal / geri al) | | ✅ | | | ✅ | ✅ |
| Sefer listesi ve operasyon | | ✅ | | | ✅ | ✅ |
| Sefer planı, güzergah, fiyat | | | | | ✅ | ✅ |
| Otobüs, personel, harcama | | | | | ✅ | ✅ |
| İndirim ve kupon, raporlar | | | | | ✅ | ✅ |
| Firma yönetimi, üye işlemleri | | | | | | ✅ |
| Ayarlar (hesap ve şifre) | Profilim'den | ✅ | ✅ | ✅ | ✅ | ✅ |

Yetkisi olmayan bir sayfaya girmeye çalışan kullanıcı kendi ana sayfasına, giriş yapmamış ziyaretçi ise giriş sayfasına yönlendirilir.

---

## Test hesapları

> ⚠️ Bunlar **yalnızca yerel geliştirme veritabanı** içindir. Proje bir yere yayınlanacaksa bu şifreleri değiştirin ve bu tabloyu README'den kaldırın.

| Rol | Kullanıcı adı | Şifre | Firma | Giriş sonrası açılan sayfa |
| --- | --- | --- | --- | --- |
| Admin | `testadmin` | `uZQTuzxsahTN` | — (tüm firmalar) | `/Admin` |
| Firma Yöneticisi | `varanyonetici` | `C4ABZX5rp4gY` | Varan Turizm | `/FirmaYetkili` |
| Firma Yöneticisi | `metroyonetici` | `fT3wQ8HhRf` | Metro Turizm | `/FirmaYetkili` |
| Yazıhane | `varanyazihane` | `qqi12n69CWM7` | Varan Turizm | `/Sefer` |
| Yazıhane | `kamilkocyazihane` | `7Zl3AjEDQj` | Kamil Koç | `/Sefer` |
| Şoför | `pamukkalesofor` | `PGGTVPbDJw` | Pamukkale | `/PersonelPanel` |
| Şoför | `bestvansofor` | `IVEkod1VfL` | Best Van | `/PersonelPanel` |
| Çalışan | `ozlemcalisan` | `MPkAe2BU8d` | Özlem Diyarbakır | `/PersonelPanel` |
| Müşteri | `testyolcu` | `Ty7k2mQp9x` | — | `/Anasayfa` |

**Ödeme denemesi için kart bilgileri (gerçek ödeme alınmaz):**
- Kart no: `4111 1111 1111 1111`
- Son kullanma: Aralık / 2029
- CVV: `123`
- Yolcu T.C. kimlik no: 11 haneli herhangi bir sayı olabilir.

---

## Rol rol ekranlar

### Giriş
![Giriş sayfası](docs/gorseller/01-giris.jpg)

### Müşteri
| Koltuk seçimi (biniş ve iniş durağı, durak saatleri) | Profilim (biletler ve iptal) |
| --- | --- |
| ![Koltuk seçimi](docs/gorseller/03-musteri-koltuk-secimi.jpg) | ![Profilim](docs/gorseller/04-musteri-profilim.jpg) |

### Yazıhane
| Bilet İşlemleri (doluluk, gelir, yolcu sayısı) | Koltuk planı |
| --- | --- |
| ![Bilet işlemleri](docs/gorseller/05-yazihane-bilet-islemleri.jpg) | ![Koltuk planı](docs/gorseller/06-yazihane-koltuk-plani.jpg) |

**Gişeden bilet kesme penceresi:**
![Gişe satış](docs/gorseller/07-yazihane-gise-satis.jpg)

### Şoför
| Personel Paneli ve seferler | Sefer yolcu listesi, durak planı ve yoklama |
| --- | --- |
| ![Şoför paneli](docs/gorseller/08-sofor-panel.jpg) | ![Yolcu listesi](docs/gorseller/09-sofor-yolcu-listesi.jpg) |

### Çalışan
![Çalışan paneli](docs/gorseller/10-calisan-panel.jpg)

### Firma Yöneticisi
| Firma Dashboard | Sefer Yönetimi |
| --- | --- |
| ![Firma paneli](docs/gorseller/11-yonetici-panel.jpg) | ![Seferler](docs/gorseller/12-yonetici-seferler.jpg) |

| Güzergah Yönetimi | Otobüs Yönetimi |
| --- | --- |
| ![Güzergahlar](docs/gorseller/13-yonetici-guzergah.jpg) | ![Otobüsler](docs/gorseller/14-yonetici-otobusler.jpg) |

**İndirim ve kuponlar:**
![İndirimler](docs/gorseller/15-yonetici-indirimler.jpg)

### Admin
| Admin Dashboard | Üye İşlemleri |
| --- | --- |
| ![Admin paneli](docs/gorseller/16-admin-panel.jpg) | ![Kullanıcılar](docs/gorseller/17-admin-kullanicilar.jpg) |

**Firma yönetimi:**
![Firmalar](docs/gorseller/18-admin-firmalar.jpg)

---

## Bilet satın alma akışı

```
Ana sayfa ──► Sefer/Arama ──► Koltuk seçimi ──► Ödeme ──► Ödeme tamamlandı (PNR)
 (nereden,     (7 günlük       (biniş/iniş,      (yolcu,     │
  nereye,       sefer listesi)   koltuk,          kupon,      └─► Profilim'de görünür
  tarih)                         cinsiyet)        kart)           PNR ile sorgulanabilir
```

Gişe satışında bu akışın yerini koltuk planındaki satış penceresi alır. Satış kanalı veritabanına `Gişe` olarak, online satış ise `Online` olarak yazılır.

---

## İş kuralları

- **Fiyat sunucuda hesaplanır.** Tarayıcıdan gelen tutara güvenilmez. Fiyat, binilen ve inilen durak arasındaki firma fiyatlarının toplamıdır.
- **Segment bazlı koltuk:** Bir koltuk, boş kalan durak arası için tekrar satılabilir. Örneğin Diyarbakır → Ankara satıldıysa aynı koltuk Ankara → İstanbul için satılabilir.
- **24 saat iptal kuralı:** Kalkışa 24 saatten az kalan bilet iptal **edilemez**. Kural müşteri, yazıhane ve yönetici için aynıdır.
- **Bir şoför = bir otobüs:** Şoför başka bir otobüse atanırsa eski otobüsten alınır ve kullanıcıya bilgi verilir.
- **Firma izolasyonu:** Firma kullanıcıları yalnızca kendi firmasının verisini görür ve değiştirebilir.
- **Yoklama penceresi:** Kalkıştan 3 saat önce açılır, varıştan 2 saat sonra kapanır.

---

## Güvenlik

- Şifreler **BCrypt** ile hashlenerek saklanır; düz metin şifre tutulmaz.
- Tüm POST isteklerinde **CSRF** koruması vardır (global filtre; formlara ve fetch/AJAX isteklerine token kendiliğinden eklenir).
- 5 hatalı girişte hesap geçici olarak **kilitlenir**.
- **Şifre sıfırlama** bağlantısı tek kullanımlıktır ve süresi dolar.
- Bir kullanıcının rolü değiştirilirse açık oturumu da yeni rolüne göre yönlendirilir.
- Hata ayrıntısı kullanıcıya gösterilmez; hatalar `App_Data/Loglar` klasörüne kaydedilir. Özel 404 ve 500 sayfaları vardır.
- Güvenlik başlıkları eklenir; sunucu ve sürüm başlıkları gizlenir.

---

## Kullanılan teknolojiler

| Katman | Teknoloji |
| --- | --- |
| Sunucu | ASP.NET MVC 5.2.9, .NET Framework 4.7.2, C# |
| Veri | SQL Server Express, Entity Framework 6.5 (Database-First, `Model1.edmx`), stored procedure'ler |
| Güvenlik | BCrypt.Net-Next 4.0.3 |
| Arayüz | Razor, Bootstrap 4/5, jQuery, SweetAlert2, Bootstrap Icons / Font Awesome |

---

## Kurulum

### Gereksinimler
| Araç | Sürüm |
| --- | --- |
| Windows | 10 / 11 |
| Visual Studio | 2022 (ASP.NET ve web geliştirme iş yükü) |
| .NET Framework | 4.7.2 veya üzeri |
| SQL Server | 2016+ (Express sürümü yeterli, varsayılan örnek adı `SQLEXPRESS`) |

### Adımlar
1. **Depoyu indirin:**
   ```bash
   git clone https://github.com/AliBrn/Otob-s-Bilet.git
   ```
2. **Veritabanını kurun:** `Database/BuSefer_kurulum.sql` dosyasını SSMS'te açıp çalıştırın ya da komut satırından:
   ```bash
   sqlcmd -S .\SQLEXPRESS -E -f 65001 -i Database\BuSefer_kurulum.sql
   ```
   Script `BuSefer` veritabanını tablolar, prosedürler ve demo verilerle (firmalar, otobüsler, güzergahlar, seferler, test hesapları) birlikte oluşturur. Aynı adla bir veritabanı zaten varsa hiçbir şeye dokunmadan durur.
3. **Bağlantıyı kontrol edin:** `BuSefer/Web.config` dosyasındaki `BuSeferEntities` bağlantısı varsayılan olarak `data source=.\SQLEXPRESS` ve Windows kimlik doğrulaması kullanır. SQL Server örneğinizin adı farklıysa yalnızca `data source` değerini değiştirin.
4. **Açın ve çalıştırın:** `BuSefer.sln` dosyasını Visual Studio'da açın. NuGet paketleri ilk derlemede geri yüklenir (gerekirse *Restore NuGet Packages*). **F5** ile IIS Express üzerinde başlatın.
5. **Giriş yapın:** [Test hesapları](#test-hesapları) tablosundaki herhangi bir hesapla giriş yapın.

### Bilmeniz gerekenler
- **Şifre sıfırlama e-postaları** yerelde gerçekten gönderilmez; `BuSefer/App_Data/Mail` klasörüne `.eml` dosyası olarak yazılır. Gerçek SMTP için `Web.config` içindeki `mailSettings` bölümünde örnek bir ayar var.
- **İletişim formu** mesajları `BuSefer/App_Data/Iletisim` klasörüne kaydedilir.
- **Hata kayıtları** `BuSefer/App_Data/Loglar` klasörüne yazılır.
- Bu üç klasör `.gitignore` ile repodan hariç tutulur.
- `Database/` klasöründeki tarihli `.sql` dosyaları geliştirme sırasında yapılan değişikliklerin geçmişidir. Hepsi `BuSefer_kurulum.sql` içinde zaten var; yeni kurulumda ayrıca çalıştırmanız gerekmez.

---

## Klasör yapısı

```
BuSefer/
├── BuSefer.sln
├── README.md
├── docs/gorseller/              README ekran görüntüleri
├── Database/                    BuSefer_kurulum.sql (tam kurulum) + tarihli değişiklik scriptleri
└── BuSefer/                     Web uygulaması
    ├── Controllers/             Her sayfanın sunucu tarafı (dosya başında açıklama bloğu var)
    │   ├── AnasayfaController   Müşteri sayfaları, ödeme, Profilim, iletişim
    │   ├── LoginController      Giriş, kayıt, şifre sıfırlama
    │   ├── BiletController      Bilet işlemleri, koltuk planı, gişe satışı
    │   ├── SeferController      Sefer arama, planlama, operasyon, filo, harita
    │   ├── PersonelPanelController  Personel paneli, şoför yolcu listesi ve yoklama
    │   ├── YolcuController      Yolcu listesi, bilet iptal / geri alma
    │   ├── FirmaYetkiliController   Firma paneli, personel ve harcamalar
    │   ├── GuzergahController, SehirController, OtobusController, IndirimController
    │   ├── RaporlarController   Gelir / gider analizi
    │   ├── AdminPanelController, FirmaController, KullaniciIslemleriController (Admin)
    │   └── AyarlarController    Panel kullanıcılarının hesap ayarları
    ├── Infrastructure/          İş kuralları servisleri
    │   ├── Guvenlik.cs          BCrypt, CSRF, giriş kilidi, girdi doğrulama, hata kaydı
    │   ├── FiyatServisi.cs      Durak bazlı fiyat hesabı
    │   ├── KoltukServisi.cs     Koltuk / segment çakışma kontrolü
    │   ├── IndirimServisi.cs    Kupon ve sadakat indirimi
    │   ├── SeferPlanlayici.cs   Sefer planı ve saat hesapları
    │   ├── DurakSaatleri.cs     Durakların tahmini saatleri
    │   └── SurucuAtamaServisi.cs  "Bir şoför = bir otobüs" kuralı
    ├── Models/                  ViewModel sınıfları
    ├── Views/                   Razor sayfaları (her dosyanın başında açıklama var)
    │   └── Shared/              _Layout (panel), _KullaniciLayout (müşteri), _Guvenlik (CSRF)
    ├── Content/                 CSS, ikonlar, 404/500 sayfaları
    ├── logo/                    Firma logoları
    ├── util/                    Müşteri sitesi görselleri, CSS ve JS
    └── Model1.edmx              Entity Framework veri modeli
```
