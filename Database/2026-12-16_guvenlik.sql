-- Canlıya hazırlık güvenlik değişiklikleri (2026-12-16)
-- 1) Şifre sütunu BCrypt hash'i (60 karakter) için genişletilir. Düz metin şifreler uygulama ilk açıldığında hash'lenir.
-- 2) Bileti hangi üyenin aldığı (müşterinin kendi biletini görmesi ve iptal etmesi için).
-- 3) E-postayla şifre sıfırlama bağlantıları.
SET XACT_ABORT ON;
BEGIN TRAN;
ALTER TABLE dbo.Kullanici ALTER COLUMN Sifre VARCHAR(100) NOT NULL;

IF COL_LENGTH('dbo.Bilet', 'AlanKullaniciID') IS NULL
    ALTER TABLE dbo.Bilet ADD AlanKullaniciID INT NULL CONSTRAINT FK_Bilet_AlanKullanici REFERENCES dbo.Kullanici(KullaniciID);

IF OBJECT_ID('dbo.SifreSifirlama') IS NULL
    CREATE TABLE dbo.SifreSifirlama (
        SifirlamaID INT IDENTITY(1,1) PRIMARY KEY,
        KullaniciID INT NOT NULL CONSTRAINT FK_SifreSifirlama_Kullanici REFERENCES dbo.Kullanici(KullaniciID),
        TokenHash CHAR(64) NOT NULL,
        OlusturmaTarihi DATETIME NOT NULL DEFAULT GETDATE(),
        SonGecerlilik DATETIME NOT NULL,
        KullanildiMi BIT NOT NULL DEFAULT 0,
        IstekIp VARCHAR(45) NULL
    );
COMMIT;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_SifreSifirlama_Token')
    CREATE UNIQUE INDEX IX_SifreSifirlama_Token ON dbo.SifreSifirlama(TokenHash);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Bilet_AlanKullanici')
    CREATE INDEX IX_Bilet_AlanKullanici ON dbo.Bilet(AlanKullaniciID);
