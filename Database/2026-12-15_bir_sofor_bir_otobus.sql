-- Bir şoför aynı anda sadece bir otobüse kayıtlı olabilir.
-- Şoförsüz (NULL) otobüsler sınırsız olabilir.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
-- Geri almak için: DROP INDEX UX_Otobus_SurucuID ON dbo.Otobus;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Otobus_SurucuID' AND object_id = OBJECT_ID('dbo.Otobus'))
    CREATE UNIQUE NONCLUSTERED INDEX UX_Otobus_SurucuID
        ON dbo.Otobus (SurucuID)
        WHERE SurucuID IS NOT NULL;
