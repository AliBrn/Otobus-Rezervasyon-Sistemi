# BuSefer - Otobüs Bilet Yönetim Sistemi

BuSefer, otobüs seferleri, bilet satışları ve ilgili işlemleri yönetmek için tasarlanmış bir ASP.NET MVC web uygulamasıdır.

## Proje Yapısı

Proje standart bir ASP.NET MVC uygulaması yapısına sahiptir:

- **Controllers**: Kullanıcı etkileşimi ve uygulama mantığını yönetir.
- **Models**: Veri yapısını temsil eder, Entity Framework EDMX modellerini (`Model1.edmx`) içerir.
- **Views**: Arayüz dosyaları (Razor views).
- **App_Data**: Veri dosyaları.
- **bin/obj**: Derlenmiş dosyalar ve geçici dosyalar.

## Kullanılan Teknolojiler

- **ASP.NET MVC**: Web uygulaması için ana çerçeve.
- **Entity Framework (EF)**: Veritabanı erişimi için ORM.
- **C#**: Temel programlama dili.
- **HTML/CSS/JavaScript**: Ön yüz teknolojileri.

## Kurulum ve Başlangıç

1.  Depoyu (repository) klonlayın.
2.  `BuSefer.sln` çözüm dosyasını Visual Studio'da açın.
3.  NuGet paketlerini geri yükleyin (Restore NuGet Packages).
4.  `Web.config` dosyasındaki veritabanı bağlantı dizesini (connection string) yapılandırın.
5.  Uygulamayı derleyin ve başlatın.
