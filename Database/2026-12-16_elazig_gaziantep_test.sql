-- Bilet arama testi: 4 firma (Varan, Metro, Pamukkale, Kamil Koç) için 17.12.2026 Elazığ -> Gaziantep seferleri.
-- Her firmaya kendi güzergahı ve kendi şehirler arası fiyatları; her plan gidiş (17.12) + dönüş (18.12).
-- Ek: Metro'nun bugün 08:00'de kalkmış bir seferi (aramada GÖRÜNMEMELİ) ve Pamukkale'nin bugün 20:00 seferi (görünmeli).
-- Geri almak için: 2026-12-16_elazig_gaziantep_test_temizle.sql
SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRAN;

DECLARE @simdi DATETIME = DATEADD(MINUTE, -1, GETDATE()), @bitis DATETIME = DATEADD(YEAR, 5, GETDATE());

-- ---------- Güzergahlar (firmaya özel) ----------
DECLARE @mG INT, @mD INT, @pG INT, @pD INT, @kG INT, @kD INT;
-- Metro: Elazığ - Malatya - Adıyaman - Gaziantep
INSERT Guzergah (GuzergahAdi, MesafeKm, SureSaat, AktifMi, FirmaID) VALUES ('Elazig - Gaziantep (Malatya, Adiyaman)', 400, 6.5, 1, 1); SET @mG = SCOPE_IDENTITY();
INSERT GuzergahSehirleri (GuzergahID, SehirID, SiraNo) VALUES (@mG, 23, 1), (@mG, 44, 2), (@mG, 2, 3), (@mG, 27, 4);
INSERT Guzergah (GuzergahAdi, MesafeKm, SureSaat, AktifMi, FirmaID) VALUES ('Gaziantep - Elazig (Adiyaman, Malatya)', 400, 6.5, 1, 1); SET @mD = SCOPE_IDENTITY();
INSERT GuzergahSehirleri (GuzergahID, SehirID, SiraNo) VALUES (@mD, 27, 1), (@mD, 2, 2), (@mD, 44, 3), (@mD, 23, 4);
-- Pamukkale: Elazığ - Diyarbakır - Şanlıurfa - Gaziantep
INSERT Guzergah (GuzergahAdi, MesafeKm, SureSaat, AktifMi, FirmaID) VALUES ('Elazig - Gaziantep (Diyarbakir, Sanliurfa)', 560, 7.5, 1, 2); SET @pG = SCOPE_IDENTITY();
INSERT GuzergahSehirleri (GuzergahID, SehirID, SiraNo) VALUES (@pG, 23, 1), (@pG, 21, 2), (@pG, 63, 3), (@pG, 27, 4);
INSERT Guzergah (GuzergahAdi, MesafeKm, SureSaat, AktifMi, FirmaID) VALUES ('Gaziantep - Elazig (Sanliurfa, Diyarbakir)', 560, 7.5, 1, 2); SET @pD = SCOPE_IDENTITY();
INSERT GuzergahSehirleri (GuzergahID, SehirID, SiraNo) VALUES (@pD, 27, 1), (@pD, 63, 2), (@pD, 21, 3), (@pD, 23, 4);
-- Kamil Koç: Elazığ - Malatya - Kahramanmaraş - Gaziantep
INSERT Guzergah (GuzergahAdi, MesafeKm, SureSaat, AktifMi, FirmaID) VALUES ('Elazig - Gaziantep (Malatya, Kahramanmaras)', 430, 6.0, 1, 7); SET @kG = SCOPE_IDENTITY();
INSERT GuzergahSehirleri (GuzergahID, SehirID, SiraNo) VALUES (@kG, 23, 1), (@kG, 44, 2), (@kG, 46, 3), (@kG, 27, 4);
INSERT Guzergah (GuzergahAdi, MesafeKm, SureSaat, AktifMi, FirmaID) VALUES ('Gaziantep - Elazig (Kahramanmaras, Malatya)', 430, 6.0, 1, 7); SET @kD = SCOPE_IDENTITY();
INSERT GuzergahSehirleri (GuzergahID, SehirID, SiraNo) VALUES (@kD, 27, 1), (@kD, 46, 2), (@kD, 44, 3), (@kD, 23, 4);

-- ---------- Firmaya özel komşu il fiyatları ----------
INSERT SehirFiyat (BaslangicSehirID, VarisSehirID, Fiyat, BaslangicTarihi, BitisTarihi, FirmaID) VALUES
 (23, 44, 160, @simdi, @bitis, 1), (44, 2, 140, @simdi, @bitis, 1), (2, 27, 170, @simdi, @bitis, 1),
 (23, 21, 200, @simdi, @bitis, 2), (21, 63, 230, @simdi, @bitis, 2), (63, 27, 240, @simdi, @bitis, 2),
 (23, 44, 175, @simdi, @bitis, 7), (44, 46, 210, @simdi, @bitis, 7), (46, 27, 150, @simdi, @bitis, 7);

-- ---------- Planlar ve seferler ----------
DECLARE @plan INT;
-- Varan (16NOP19, şoför 20): mevcut güzergah 29/30, 17.12 09:00 gidiş, 18.12 09:00 dönüş
INSERT SeferPlan (FirmaID, OtobusID, SurucuID, GuzergahID, DonusGuzergahID, IlkKalkis, DinlenmeGun, BitisTarihi, Durum, OlusturmaTarihi)
VALUES (4, 19, 20, 29, 30, '2026-12-17 09:00', 0, '2026-12-18', 1, GETDATE()); SET @plan = SCOPE_IDENTITY();
INSERT Sefer (OtobusID, GuzergahID, KalkisYeriID, VarisYeriID, KalkisZamani, BaslangicTarihi, PeriyotGun, PeriyotSuresi, SeferOlusturulduMu, SurucuID, Durum, VarisZamani, GecikmeDakika, SeferPlanID) VALUES
 (19, 29, 23, 27, '09:00', '2026-12-17', 0, 2, 1, 20, 1, '2026-12-17 16:00', 0, @plan),
 (19, 30, 27, 23, '09:00', '2026-12-18', 0, 2, 1, 20, 1, '2026-12-18 16:00', 0, @plan);

-- Metro (34ABC03, şoför Zeynep Aslan #4): 17.12 10:30
INSERT SeferPlan (FirmaID, OtobusID, SurucuID, GuzergahID, DonusGuzergahID, IlkKalkis, DinlenmeGun, BitisTarihi, Durum, OlusturmaTarihi)
VALUES (1, 1, 4, @mG, @mD, '2026-12-17 10:30', 0, '2026-12-18', 1, GETDATE()); SET @plan = SCOPE_IDENTITY();
INSERT Sefer (OtobusID, GuzergahID, KalkisYeriID, VarisYeriID, KalkisZamani, BaslangicTarihi, PeriyotGun, PeriyotSuresi, SeferOlusturulduMu, SurucuID, Durum, VarisZamani, GecikmeDakika, SeferPlanID) VALUES
 (1, @mG, 23, 27, '10:30', '2026-12-17', 0, 2, 1, 4, 1, '2026-12-17 17:00', 0, @plan),
 (1, @mD, 27, 23, '10:30', '2026-12-18', 0, 2, 1, 4, 1, '2026-12-18 17:00', 0, @plan);

-- Pamukkale (06STU12, şoförsüz): 17.12 13:00
INSERT SeferPlan (FirmaID, OtobusID, SurucuID, GuzergahID, DonusGuzergahID, IlkKalkis, DinlenmeGun, BitisTarihi, Durum, OlusturmaTarihi)
VALUES (2, 12, NULL, @pG, @pD, '2026-12-17 13:00', 0, '2026-12-18', 1, GETDATE()); SET @plan = SCOPE_IDENTITY();
INSERT Sefer (OtobusID, GuzergahID, KalkisYeriID, VarisYeriID, KalkisZamani, BaslangicTarihi, PeriyotGun, PeriyotSuresi, SeferOlusturulduMu, SurucuID, Durum, VarisZamani, GecikmeDakika, SeferPlanID) VALUES
 (12, @pG, 23, 27, '13:00', '2026-12-17', 0, 2, 1, NULL, 1, '2026-12-17 20:30', 0, @plan),
 (12, @pD, 27, 23, '13:00', '2026-12-18', 0, 2, 1, NULL, 1, '2026-12-18 20:30', 0, @plan);

-- Kamil Koç (23DMR12, şoförsüz): 17.12 22:00 gece seferi
INSERT SeferPlan (FirmaID, OtobusID, SurucuID, GuzergahID, DonusGuzergahID, IlkKalkis, DinlenmeGun, BitisTarihi, Durum, OlusturmaTarihi)
VALUES (7, 48, NULL, @kG, @kD, '2026-12-17 22:00', 0, '2026-12-18', 1, GETDATE()); SET @plan = SCOPE_IDENTITY();
INSERT Sefer (OtobusID, GuzergahID, KalkisYeriID, VarisYeriID, KalkisZamani, BaslangicTarihi, PeriyotGun, PeriyotSuresi, SeferOlusturulduMu, SurucuID, Durum, VarisZamani, GecikmeDakika, SeferPlanID) VALUES
 (48, @kG, 23, 27, '22:00', '2026-12-17', 0, 2, 1, NULL, 1, '2026-12-18 04:00', 0, @plan),
 (48, @kD, 27, 23, '22:00', '2026-12-18', 0, 2, 1, NULL, 1, '2026-12-19 04:00', 0, @plan);

-- Bugün: Metro 08:00 (kalkmış, aramada çıkmamalı) ve Pamukkale 20:00 (çıkmalı)
INSERT SeferPlan (FirmaID, OtobusID, SurucuID, GuzergahID, DonusGuzergahID, IlkKalkis, DinlenmeGun, BitisTarihi, Durum, OlusturmaTarihi)
VALUES (1, 16, 6, @mG, @mD, '2026-12-16 08:00', 0, '2026-12-16', 1, GETDATE()); SET @plan = SCOPE_IDENTITY();
INSERT Sefer (OtobusID, GuzergahID, KalkisYeriID, VarisYeriID, KalkisZamani, BaslangicTarihi, PeriyotGun, PeriyotSuresi, SeferOlusturulduMu, SurucuID, Durum, VarisZamani, GecikmeDakika, SeferPlanID) VALUES
 (16, @mG, 23, 27, '08:00', '2026-12-16', 0, 1, 1, 6, 1, '2026-12-16 14:30', 0, @plan);
INSERT SeferPlan (FirmaID, OtobusID, SurucuID, GuzergahID, DonusGuzergahID, IlkKalkis, DinlenmeGun, BitisTarihi, Durum, OlusturmaTarihi)
VALUES (2, 3, NULL, @pG, @pD, '2026-12-16 20:00', 0, '2026-12-16', 1, GETDATE()); SET @plan = SCOPE_IDENTITY();
INSERT Sefer (OtobusID, GuzergahID, KalkisYeriID, VarisYeriID, KalkisZamani, BaslangicTarihi, PeriyotGun, PeriyotSuresi, SeferOlusturulduMu, SurucuID, Durum, VarisZamani, GecikmeDakika, SeferPlanID) VALUES
 (3, @pG, 23, 27, '20:00', '2026-12-16', 0, 1, 1, NULL, 1, '2026-12-17 03:30', 0, @plan);

COMMIT;

SELECT 'Guzergahlar' AS Bilgi, @mG mG, @mD mD, @pG pG, @pD pD, @kG kG, @kD kD;
SELECT sp.SeferPlanID, f.FirmaAdi, o.Plaka, s.SeferID, s.BaslangicTarihi, s.KalkisZamani
FROM SeferPlan sp JOIN Firma f ON f.FirmaID = sp.FirmaID JOIN Otobus o ON o.OtobusID = sp.OtobusID JOIN Sefer s ON s.SeferPlanID = sp.SeferPlanID
WHERE sp.GuzergahID IN (29, @mG, @pG, @kG) AND sp.IlkKalkis >= '2026-12-16' ORDER BY s.BaslangicTarihi, s.KalkisZamani;
