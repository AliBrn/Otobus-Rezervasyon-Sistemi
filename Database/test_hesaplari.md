# Yerel test hesapları

Bu dosya sadece yerel geliştirme / demo veritabanı içindir. Şifreler veritabanında BCrypt ile hashlenmiş olarak tutulur; canlıya geçmeden önce bu test şifreleri değiştirilmelidir.

| Firma | Kullanıcı adı | Şifre | Rol |
| --- | --- | --- | --- |
| Varan Turizm (FirmaID 4) | varanyonetici | C4ABZX5rp4gY | Yönetici (YetkiTipi 1) |

Oluşturma: 2026-12-15, script: `2026-12-15_varan_yonetici.sql`

## Yazıhane (Varan Turizm, YetkiTipi 4)
- Kullanıcı adı: varanyazihane
- Şifre: qqi12n69CWM7

## Müşteri (yolcu sitesi testi)
- Kullanıcı adı: testyolcu
- Şifre: Ty7k2mQp9x
- Oluşturma: 2026-12-16, Kayıt Ol sayfasından (bilet arama testi için)

## Admin (genel yönetici)
- Kullanıcı adı: testadmin
- Şifre: uZQTuzxsahTN
- Oluşturma: 2026-12-16, script: `2026-12-16_test_admin.sql`

## Rol testi hesapları (2026-12-16, script: `2026-12-16_test_hesaplari.sql`)
| Kullanıcı adı | Şifre | Rol |
| --- | --- | --- |
| metroyonetici | fT3wQ8HhRf | Yönetici (Metro Turizm) |
| pamukkalesofor | PGGTVPbDJw | Şoför (Pamukkale) |
| bestvansofor | IVEkod1VfL | Şoför (Best Van) |
| kamilkocyazihane | 7Zl3AjEDQj | Yazıhane (Kamil Koç) |
| ozlemcalisan | MPkAe2BU8d | Çalışan (Özlem Diyarbakır) |
