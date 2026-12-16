-- İki "Mersin Nur Seyahat" kaydını tek firmada birleştirir: FirmaID 21'in her şeyi FirmaID 8'e taşınır, 21 silinmiş (Sil=0) olur.
-- Firma 8'in banka hesabı korunur. Firma 21'in hesabı: TR217105203530000028383449
-- Geri almak için: aşağıdaki "taşınan kayıtlar" çıktısındaki ID'leri FirmaID=21'e geri güncelleyip Firma 21'i Sil=1 yapın.
SET XACT_ABORT ON; SET NOCOUNT ON;
BEGIN TRAN;
SELECT 'Otobus' tablo, OtobusID id FROM Otobus WHERE FirmaID = 21
UNION ALL SELECT 'FirmaPersonel', PersonelID FROM FirmaPersonel WHERE FirmaID = 21
UNION ALL SELECT 'Guzergah', GuzergahID FROM Guzergah WHERE FirmaID = 21
UNION ALL SELECT 'SehirFiyat', SehirFiyatID FROM SehirFiyat WHERE FirmaID = 21
UNION ALL SELECT 'SeferPlan', SeferPlanID FROM SeferPlan WHERE FirmaID = 21
UNION ALL SELECT 'IndirimKuponu', KuponID FROM IndirimKuponu WHERE FirmaID = 21
UNION ALL SELECT 'SadakatKurali', KuralID FROM SadakatKurali WHERE FirmaID = 21;
UPDATE Otobus SET FirmaID = 8 WHERE FirmaID = 21;
UPDATE FirmaPersonel SET FirmaID = 8 WHERE FirmaID = 21;
UPDATE Guzergah SET FirmaID = 8, GuzergahNo = NULL WHERE FirmaID = 21;
UPDATE SehirFiyat SET FirmaID = 8 WHERE FirmaID = 21;
UPDATE SeferPlan SET FirmaID = 8 WHERE FirmaID = 21;
UPDATE IndirimKuponu SET FirmaID = 8 WHERE FirmaID = 21;
UPDATE SadakatKurali SET FirmaID = 8 WHERE FirmaID = 21;
UPDATE Firma SET Sil = 0 WHERE FirmaID = 21;
COMMIT;
SELECT FirmaID, FirmaAdi, Sil FROM Firma WHERE FirmaAdi LIKE 'Mersin%';
SELECT 'otobus' t, COUNT(*) n FROM Otobus WHERE FirmaID = 8 UNION ALL SELECT 'personel', COUNT(*) FROM FirmaPersonel WHERE FirmaID = 8;
