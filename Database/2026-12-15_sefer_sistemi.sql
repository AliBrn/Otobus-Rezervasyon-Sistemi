-- Sefer / güzergah sistemi için şema değişiklikleri (2026-12-15)
-- Sefer.Durum: 1 = Aktif, 2 = İptal, 3 = Tamamlandı
-- Guzergah.FirmaID / SehirFiyat.FirmaID: NULL = ortak şablon (Admin), dolu = o firmaya ait
-- FirmaPersonel.YetkiTipi: 4 = Yazıhane (şema değişikliği gerekmez)
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO
BEGIN TRAN;

IF COL_LENGTH('dbo.Guzergah', 'FirmaID') IS NULL
    ALTER TABLE dbo.Guzergah ADD FirmaID int NULL
        CONSTRAINT FK_Guzergah_Firma REFERENCES dbo.Firma(FirmaID);

IF COL_LENGTH('dbo.SehirFiyat', 'FirmaID') IS NULL
    ALTER TABLE dbo.SehirFiyat ADD FirmaID int NULL
        CONSTRAINT FK_SehirFiyat_Firma REFERENCES dbo.Firma(FirmaID);

IF COL_LENGTH('dbo.Sefer', 'Durum') IS NULL
    ALTER TABLE dbo.Sefer ADD Durum tinyint NOT NULL CONSTRAINT DF_Sefer_Durum DEFAULT (1);
IF COL_LENGTH('dbo.Sefer', 'VarisZamani') IS NULL
    ALTER TABLE dbo.Sefer ADD VarisZamani datetime NULL;
IF COL_LENGTH('dbo.Sefer', 'GecikmeDakika') IS NULL
    ALTER TABLE dbo.Sefer ADD GecikmeDakika int NOT NULL CONSTRAINT DF_Sefer_Gecikme DEFAULT (0);
IF COL_LENGTH('dbo.Sefer', 'IptalNedeni') IS NULL
    ALTER TABLE dbo.Sefer ADD IptalNedeni nvarchar(250) NULL;

IF OBJECT_ID('dbo.SeferPlan') IS NULL
    CREATE TABLE dbo.SeferPlan (
        SeferPlanID      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SeferPlan PRIMARY KEY,
        FirmaID          int NOT NULL CONSTRAINT FK_SeferPlan_Firma REFERENCES dbo.Firma(FirmaID),
        OtobusID         int NOT NULL CONSTRAINT FK_SeferPlan_Otobus REFERENCES dbo.Otobus(OtobusID),
        SurucuID         int NULL     CONSTRAINT FK_SeferPlan_Surucu REFERENCES dbo.FirmaPersonel(PersonelID),
        GuzergahID       int NOT NULL CONSTRAINT FK_SeferPlan_Guzergah REFERENCES dbo.Guzergah(GuzergahID),
        DonusGuzergahID  int NOT NULL CONSTRAINT FK_SeferPlan_DonusGuzergah REFERENCES dbo.Guzergah(GuzergahID),
        IlkKalkis        datetime NOT NULL,
        DinlenmeGun      int NOT NULL,
        BitisTarihi      date NOT NULL,
        Durum            tinyint NOT NULL CONSTRAINT DF_SeferPlan_Durum DEFAULT (1),
        OlusturmaTarihi  datetime NOT NULL CONSTRAINT DF_SeferPlan_Olusturma DEFAULT (GETDATE()),
        CONSTRAINT CK_SeferPlan_Dinlenme CHECK (DinlenmeGun >= 0)
    );
COMMIT;
GO

-- SeferPlanID kolonu (SeferPlan tablosu oluştuktan sonra)
IF COL_LENGTH('dbo.Sefer', 'SeferPlanID') IS NULL
    ALTER TABLE dbo.Sefer ADD SeferPlanID int NULL
        CONSTRAINT FK_Sefer_SeferPlan REFERENCES dbo.SeferPlan(SeferPlanID);
GO

-- Geçmiş seferleri kapat (Tamamlandı). Silinmez.
UPDATE dbo.Sefer SET Durum = 3 WHERE BaslangicTarihi < CAST(GETDATE() AS date) AND Durum = 1;
GO
