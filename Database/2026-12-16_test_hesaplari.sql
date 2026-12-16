-- Farklı firma ve rollerde yerel test hesapları. Şifreler: test_hesaplari.md
-- Geri almak için: 2026-12-16_test_hesaplari_temizle.sql
SET XACT_ABORT ON; SET NOCOUNT ON; BEGIN TRAN;
DECLARE @k INT, @p INT;
INSERT INTO dbo.Kullanici (Ad, Soyad, Telefon, Email, KullaniciAdi, Sifre, Sil) VALUES ('Metro', 'Yonetici', '05000000012', 'metroyonetici@busefer.test', 'metroyonetici', 'fT3wQ8HhRf', 1); SET @k = SCOPE_IDENTITY();
INSERT INTO dbo.FirmaPersonel (FirmaID, KullaniciID, YetkiTipi, Maas, AktifMi) VALUES (1, @k, 1, 0, 1); SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Kullanici (Ad, Soyad, Telefon, Email, KullaniciAdi, Sifre, Sil) VALUES ('Pamukkale', 'Sofor', '05000000013', 'pamukkalesofor@busefer.test', 'pamukkalesofor', 'PGGTVPbDJw', 1); SET @k = SCOPE_IDENTITY();
INSERT INTO dbo.FirmaPersonel (FirmaID, KullaniciID, YetkiTipi, Maas, AktifMi) VALUES (2, @k, 3, 0, 1); SET @p = SCOPE_IDENTITY();
UPDATE dbo.Sefer SET SurucuID = @p WHERE SeferID IN (231, 232, 236) AND SurucuID IS NULL;
INSERT INTO dbo.Kullanici (Ad, Soyad, Telefon, Email, KullaniciAdi, Sifre, Sil) VALUES ('BestVan', 'Sofor', '05000000014', 'bestvansofor@busefer.test', 'bestvansofor', 'IVEkod1VfL', 1); SET @k = SCOPE_IDENTITY();
INSERT INTO dbo.FirmaPersonel (FirmaID, KullaniciID, YetkiTipi, Maas, AktifMi) VALUES (22, @k, 3, 0, 1); SET @p = SCOPE_IDENTITY();
UPDATE dbo.Sefer SET SurucuID = @p WHERE SeferID IN (241, 242) AND SurucuID IS NULL; UPDATE dbo.Otobus SET SurucuID = @p WHERE OtobusID = 68 AND SurucuID IS NULL;
INSERT INTO dbo.Kullanici (Ad, Soyad, Telefon, Email, KullaniciAdi, Sifre, Sil) VALUES ('KamilKoc', 'Yazihane', '05000000015', 'kamilkocyazihane@busefer.test', 'kamilkocyazihane', '7Zl3AjEDQj', 1); SET @k = SCOPE_IDENTITY();
INSERT INTO dbo.FirmaPersonel (FirmaID, KullaniciID, YetkiTipi, Maas, AktifMi) VALUES (7, @k, 4, 0, 1); SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Kullanici (Ad, Soyad, Telefon, Email, KullaniciAdi, Sifre, Sil) VALUES ('Ozlem', 'Calisan', '05000000016', 'ozlemcalisan@busefer.test', 'ozlemcalisan', 'MPkAe2BU8d', 1); SET @k = SCOPE_IDENTITY();
INSERT INTO dbo.FirmaPersonel (FirmaID, KullaniciID, YetkiTipi, Maas, AktifMi) VALUES (3, @k, 2, 0, 1); SET @p = SCOPE_IDENTITY();
COMMIT;
