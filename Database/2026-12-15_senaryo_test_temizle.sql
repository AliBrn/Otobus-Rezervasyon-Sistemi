-- Sefer sistemi senaryo testinin oluşturduğu deneme kayıtlarını siler (Varan Turizm).
-- Silinenler: TEST PNR'li 6 bilet (2'si indirim testinden), plan #1 ve #2'nin seferleri (216-221) ve planlar.
-- Güzergah 27/28 (İstanbul - Diyarbakır, komşu illerle) ve segment fiyatları kalır; istenirse en alttaki satırları açın.
SET XACT_ABORT ON;
BEGIN TRAN;
DELETE FROM dbo.Bilet WHERE PNR IN ('TEST1055','TEST1056','TEST1057','TEST1058','TEST1059','TEST1060');
IF OBJECT_ID('dbo.IndirimKuponu') IS NOT NULL UPDATE dbo.IndirimKuponu SET KullanimSayisi = 0 WHERE Kod = 'YILBASI25';
DELETE FROM dbo.Sefer WHERE SeferPlanID IN (1, 2);
DELETE FROM dbo.SeferPlan WHERE SeferPlanID IN (1, 2);
-- DELETE FROM dbo.SehirFiyat WHERE FirmaID = 4;
-- DELETE FROM dbo.GuzergahSehirleri WHERE GuzergahID IN (27, 28);
-- DELETE FROM dbo.Guzergah WHERE GuzergahID IN (27, 28) AND FirmaID = 4;
COMMIT;
