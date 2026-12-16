-- Gişe (yazıhane) satışı ve şoför yoklaması için Bilet sütunları
IF COL_LENGTH('dbo.Bilet', 'BindiMi') IS NULL
    ALTER TABLE dbo.Bilet ADD BindiMi BIT NOT NULL CONSTRAINT DF_Bilet_BindiMi DEFAULT (0);
IF COL_LENGTH('dbo.Bilet', 'BinisZamani') IS NULL
    ALTER TABLE dbo.Bilet ADD BinisZamani DATETIME NULL;
IF COL_LENGTH('dbo.Bilet', 'SatisKanali') IS NULL
    ALTER TABLE dbo.Bilet ADD SatisKanali NVARCHAR(20) NULL;   -- 'Online' / 'Gişe'
