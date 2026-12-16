-- Varan Turizm (FirmaID = 4) için Yönetici hesabı. Şifre: test_hesaplari.md
-- Geri almak için:
--   DELETE FROM dbo.FirmaPersonel WHERE KullaniciID = (SELECT KullaniciID FROM dbo.Kullanici WHERE KullaniciAdi = 'varanyonetici');
--   DELETE FROM dbo.Kullanici WHERE KullaniciAdi = 'varanyonetici';
SET XACT_ABORT ON;
BEGIN TRAN;
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanici WHERE KullaniciAdi = 'varanyonetici')
BEGIN
    INSERT INTO dbo.Kullanici (Ad, Soyad, Telefon, Email, KullaniciAdi, Sifre, Sil)
    VALUES ('Varan', 'Yonetici', '05000000000', 'varanyonetici@busefer.test', 'varanyonetici', 'C4ABZX5rp4gY', 1);

    INSERT INTO dbo.FirmaPersonel (FirmaID, KullaniciID, YetkiTipi, Maas, AktifMi)
    VALUES (4, SCOPE_IDENTITY(), 1, 0, 1);
END
COMMIT;
