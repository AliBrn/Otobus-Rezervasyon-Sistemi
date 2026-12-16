-- 2026-12-16_test_hesaplari.sql ile eklenen test hesaplarını siler.
SET XACT_ABORT ON; BEGIN TRAN;
DECLARE @ids TABLE (KullaniciID INT); INSERT @ids SELECT KullaniciID FROM dbo.Kullanici WHERE KullaniciAdi IN ('metroyonetici','pamukkalesofor','bestvansofor','kamilkocyazihane','ozlemcalisan');
DECLARE @p TABLE (PersonelID INT); INSERT @p SELECT PersonelID FROM dbo.FirmaPersonel WHERE KullaniciID IN (SELECT KullaniciID FROM @ids);
UPDATE dbo.Sefer SET SurucuID = NULL WHERE SurucuID IN (SELECT PersonelID FROM @p);
UPDATE dbo.Otobus SET SurucuID = NULL WHERE SurucuID IN (SELECT PersonelID FROM @p);
DELETE FROM dbo.PersonelHarcama WHERE FirmaPersonelID IN (SELECT PersonelID FROM @p);
DELETE FROM dbo.FirmaPersonel WHERE PersonelID IN (SELECT PersonelID FROM @p);
DELETE FROM dbo.Kullanici WHERE KullaniciID IN (SELECT KullaniciID FROM @ids);
COMMIT;
