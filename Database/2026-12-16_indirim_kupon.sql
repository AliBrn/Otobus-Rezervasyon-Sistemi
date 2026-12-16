-- İndirim kuponları, sadık yolcu indirimi ve bilete uygulanan indirim bilgisi
SET XACT_ABORT ON;
BEGIN TRAN;

IF OBJECT_ID('dbo.IndirimKuponu') IS NULL
CREATE TABLE dbo.IndirimKuponu (
    KuponID         INT IDENTITY(1,1) PRIMARY KEY,
    FirmaID         INT NOT NULL REFERENCES dbo.Firma(FirmaID),
    Kod             NVARCHAR(30) NOT NULL,
    Aciklama        NVARCHAR(200) NULL,
    IndirimTipi     TINYINT NOT NULL,            -- 1 yüzde, 2 sabit tutar (TL)
    IndirimDegeri   DECIMAL(10,2) NOT NULL,
    MinTutar        DECIMAL(10,2) NULL,          -- bu tutarın altındaki biletlerde geçmez
    BaslangicTarihi DATETIME NOT NULL,
    BitisTarihi     DATETIME NOT NULL,
    KullanimLimiti  INT NULL,                    -- toplam kaç bilette kullanılabilir (NULL = sınırsız)
    KullanimSayisi  INT NOT NULL CONSTRAINT DF_IndirimKuponu_Kullanim DEFAULT 0,
    AktifMi         BIT NOT NULL CONSTRAINT DF_IndirimKuponu_Aktif DEFAULT 1,
    OlusturmaTarihi DATETIME NOT NULL CONSTRAINT DF_IndirimKuponu_Olusturma DEFAULT GETDATE(),
    CONSTRAINT UX_IndirimKuponu_FirmaKod UNIQUE (FirmaID, Kod),
    CONSTRAINT CK_IndirimKuponu_Tip CHECK (IndirimTipi IN (1,2) AND IndirimDegeri > 0)
);

IF OBJECT_ID('dbo.SadakatKurali') IS NULL
CREATE TABLE dbo.SadakatKurali (
    KuralID         INT IDENTITY(1,1) PRIMARY KEY,
    FirmaID         INT NOT NULL REFERENCES dbo.Firma(FirmaID),
    Ad              NVARCHAR(100) NOT NULL,
    GerekenSefer    INT NOT NULL,                -- son GunSayisi günde en az bu kadar bilet
    GunSayisi       INT NOT NULL,
    IndirimTipi     TINYINT NOT NULL,            -- 1 yüzde, 2 sabit tutar
    IndirimDegeri   DECIMAL(10,2) NOT NULL,
    AktifMi         BIT NOT NULL CONSTRAINT DF_SadakatKurali_Aktif DEFAULT 1,
    OlusturmaTarihi DATETIME NOT NULL CONSTRAINT DF_SadakatKurali_Olusturma DEFAULT GETDATE(),
    CONSTRAINT CK_SadakatKurali CHECK (GerekenSefer > 0 AND GunSayisi > 0 AND IndirimTipi IN (1,2) AND IndirimDegeri > 0)
);

IF COL_LENGTH('dbo.Bilet', 'IndirimTutari') IS NULL
    ALTER TABLE dbo.Bilet ADD IndirimTutari DECIMAL(10,2) NULL, KuponID INT NULL REFERENCES dbo.IndirimKuponu(KuponID), IndirimAciklama NVARCHAR(150) NULL;

COMMIT;
