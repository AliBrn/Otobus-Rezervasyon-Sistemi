-- Varan Turizm (FirmaID = 4) için Yazıhane (YetkiTipi 4) test hesabı. Şifre: test_hesaplari.md
-- Geri almak için:
--   DELETE FROM dbo.FirmaPersonel WHERE KullaniciID = (SELECT KullaniciID FROM dbo.Kullanici WHERE KullaniciAdi = 'varanyazihane');
--   DELETE FROM dbo.Kullanici WHERE KullaniciAdi = 'varanyazihane';
SET XACT_ABORT ON;
BEGIN TRAN;
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanici WHERE KullaniciAdi = 'varanyazihane')
BEGIN
    INSERT INTO dbo.Kullanici (Ad, Soyad, Telefon, Email, KullaniciAdi, Sifre, Sil)
    VALUES ('Varan', 'Yazihane', '05000000001', 'varanyazihane@busefer.test', 'varanyazihane', 'qqi12n69CWM7', 1);

    INSERT INTO dbo.FirmaPersonel (FirmaID, KullaniciID, YetkiTipi, Maas, AktifMi)
    VALUES (4, SCOPE_IDENTITY(), 4, 0, 1);
END
COMMIT;
