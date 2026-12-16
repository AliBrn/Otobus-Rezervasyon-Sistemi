-- 2026-12-16_diyarbakir_istanbul_test.sql ile eklenen deneme verilerini siler.
-- Seferler 237-242 (planlar 10-12), güzergahlar 37-42, Özlem/Yeni Diyarbakır/Best Van fiyatları, Best Van firması (22), otobüsü ve modeli.
SET XACT_ABORT ON;
BEGIN TRAN;
DECLARE @bestOtobus INT = (SELECT TOP 1 OtobusID FROM dbo.Otobus WHERE FirmaID = 22 AND Plaka = '65 BV 650');
DECLARE @bestModel INT = (SELECT ModelID FROM dbo.Otobus WHERE OtobusID = @bestOtobus);
DELETE FROM dbo.Bilet WHERE SeferID BETWEEN 237 AND 242;
DELETE FROM dbo.Sefer WHERE SeferID BETWEEN 237 AND 242 AND SeferPlanID BETWEEN 10 AND 12;
DELETE FROM dbo.SeferPlan WHERE SeferPlanID BETWEEN 10 AND 12;
DELETE FROM dbo.GuzergahSehirleri WHERE GuzergahID BETWEEN 37 AND 42;
DELETE FROM dbo.Guzergah WHERE GuzergahID BETWEEN 37 AND 42 AND FirmaID IN (3, 11, 22);
DELETE FROM dbo.SehirFiyat WHERE FirmaID IN (3, 11, 22);
DELETE FROM dbo.Otobus WHERE OtobusID = @bestOtobus;
DELETE FROM dbo.OtobusModel WHERE ModelID = @bestModel;
DELETE FROM dbo.Firma WHERE FirmaID = 22 AND FirmaAdi = 'Best Van';
COMMIT;
