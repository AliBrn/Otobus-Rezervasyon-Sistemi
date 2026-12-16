-- 2026-12-16_elazig_gaziantep_test.sql ile eklenen deneme verilerini siler.
-- Seferler 227-236 (planlar 4-9), güzergahlar 31-36 ve Metro/Pamukkale/Kamil Koç firma fiyatları.
-- Bu seferlere bilet kesildiyse önce o biletler silinir.
SET XACT_ABORT ON;
BEGIN TRAN;
DELETE FROM dbo.Bilet WHERE SeferID BETWEEN 227 AND 236;
-- Test ödemesinde oluşan yolcu (TC 10000000146), başka bileti yoksa
DELETE FROM dbo.Yolcu WHERE TCNo = '10000000146' AND NOT EXISTS (SELECT 1 FROM dbo.Bilet b WHERE b.YolcuID = dbo.Yolcu.YolcuID);
DELETE FROM dbo.Sefer WHERE SeferID BETWEEN 227 AND 236 AND SeferPlanID BETWEEN 4 AND 9;
DELETE FROM dbo.SeferPlan WHERE SeferPlanID BETWEEN 4 AND 9;
DELETE FROM dbo.GuzergahSehirleri WHERE GuzergahID BETWEEN 31 AND 36;
DELETE FROM dbo.Guzergah WHERE GuzergahID BETWEEN 31 AND 36 AND FirmaID IN (1, 2, 7);
DELETE FROM dbo.SehirFiyat WHERE FirmaID IN (1, 2, 7) AND BaslangicSehirID IN (23, 44, 2, 21, 63, 46) AND VarisSehirID IN (44, 2, 27, 21, 63, 46);
COMMIT;
