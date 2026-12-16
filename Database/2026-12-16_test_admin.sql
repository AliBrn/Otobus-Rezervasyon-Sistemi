-- Admin paneli kontrolü için yerel test admin hesabı. Şifre: test_hesaplari.md
-- Geri almak için:
--   DELETE FROM dbo.Admin WHERE KullaniciID = (SELECT KullaniciID FROM dbo.Kullanici WHERE KullaniciAdi = 'testadmin');
--   DELETE FROM dbo.Kullanici WHERE KullaniciAdi = 'testadmin';
SET XACT_ABORT ON;
BEGIN TRAN;
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanici WHERE KullaniciAdi = 'testadmin')
BEGIN
    INSERT INTO dbo.Kullanici (Ad, Soyad, Telefon, Email, KullaniciAdi, Sifre, Sil)
    VALUES ('Test', 'Admin', '05000000001', 'testadmin@busefer.test', 'testadmin', 'uZQTuzxsahTN', 1);
    INSERT INTO dbo.Admin (KullaniciID, YetkiSeviyesi) VALUES (SCOPE_IDENTITY(), '3');
END
COMMIT;
