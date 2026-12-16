/*
  BuSefer veritabanÄ± kurulum scripti (ÅŸema + demo veri)
  KullanÄ±m: SSMS'te aÃ§Ä±p Ã§alÄ±ÅŸtÄ±rÄ±n ya da:
    sqlcmd -S .\SQLEXPRESS -E -i Database\BuSefer_kurulum.sql
  Script "BuSefer" veritabanÄ±nÄ± oluÅŸturur (varsa dokunmaz ve durur).
  Demo veride gerÃ§ek kiÅŸi bilgisi yoktur; test hesaplarÄ± README.md'de.
*/
IF DB_ID(N'BuSefer') IS NOT NULL BEGIN RAISERROR(N'BuSefer veritabanÄ± zaten var. Yeniden kurmak iÃ§in Ã¶nce silin.', 16, 1); SET NOEXEC ON; END
GO
CREATE DATABASE [BuSefer] COLLATE Turkish_CI_AS
GO
USE [BuSefer]
GO
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Yolcu](
	[YolcuID] [int] IDENTITY(1,1) NOT NULL,
	[Ad] [nvarchar](50) NOT NULL,
	[Soyad] [nvarchar](50) NOT NULL,
	[TCNo] [char](11) NOT NULL,
	[Telefon] [char](11) NOT NULL,
	[Cinsiyet] [char](1) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[YolcuID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sehirler](
	[SehirID] [int] IDENTITY(1,1) NOT NULL,
	[Sehir] [varchar](25) NOT NULL,
 CONSTRAINT [PK_Sehir] PRIMARY KEY CLUSTERED 
(
	[SehirID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OtobusModel](
	[ModelID] [int] IDENTITY(1,1) NOT NULL,
	[ModelAdi] [varchar](100) NOT NULL,
	[Marka] [varchar](100) NOT NULL,
	[KoltukSayisi] [int] NOT NULL,
	[KoltukDuzeni] [varchar](10) NOT NULL,
	[Tv] [bit] NOT NULL,
	[SarjTipi] [varchar](30) NOT NULL,
	[Internet] [bit] NOT NULL,
	[Klima] [bit] NOT NULL,
 CONSTRAINT [PK_OtobusModel] PRIMARY KEY CLUSTERED 
(
	[ModelID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Kullanici](
	[KullaniciID] [int] IDENTITY(1,1) NOT NULL,
	[Ad] [varchar](50) NOT NULL,
	[Soyad] [varchar](50) NOT NULL,
	[Telefon] [varchar](11) NOT NULL,
	[Email] [varchar](50) NOT NULL,
	[KullaniciAdi] [varchar](50) NOT NULL,
	[Sifre] [varchar](100) NOT NULL,
	[Sil] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[KullaniciID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Firma](
	[FirmaID] [int] IDENTITY(1,1) NOT NULL,
	[FirmaAdi] [varchar](100) NOT NULL,
	[BankaHesapNo] [char](26) NOT NULL,
	[Sil] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[FirmaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Guzergah](
	[GuzergahID] [int] IDENTITY(1,1) NOT NULL,
	[GuzergahAdi] [varchar](120) NOT NULL,
	[MesafeKm] [int] NOT NULL,
	[SureSaat] [decimal](5, 2) NOT NULL,
	[AktifMi] [bit] NOT NULL,
	[FirmaID] [int] NULL,
	[GuzergahNo] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[GuzergahID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FirmaPersonel](
	[PersonelID] [int] IDENTITY(1,1) NOT NULL,
	[FirmaID] [int] NOT NULL,
	[KullaniciID] [int] NOT NULL,
	[YetkiTipi] [tinyint] NOT NULL,
	[Maas] [decimal](18, 2) NOT NULL,
	[AktifMi] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[PersonelID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[IndirimKuponu](
	[KuponID] [int] IDENTITY(1,1) NOT NULL,
	[FirmaID] [int] NOT NULL,
	[Kod] [nvarchar](30) NOT NULL,
	[Aciklama] [nvarchar](200) NULL,
	[IndirimTipi] [tinyint] NOT NULL,
	[IndirimDegeri] [decimal](10, 2) NOT NULL,
	[MinTutar] [decimal](10, 2) NULL,
	[BaslangicTarihi] [datetime] NOT NULL,
	[BitisTarihi] [datetime] NOT NULL,
	[KullanimLimiti] [int] NULL,
	[KullanimSayisi] [int] NOT NULL,
	[AktifMi] [bit] NOT NULL,
	[OlusturmaTarihi] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[KuponID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Admin](
	[AdminID] [int] IDENTITY(1,1) NOT NULL,
	[KullaniciID] [int] NOT NULL,
	[YetkiSeviyesi] [varchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[AdminID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SehirFiyat](
	[SehirFiyatID] [int] IDENTITY(1,1) NOT NULL,
	[BaslangicSehirID] [int] NOT NULL,
	[VarisSehirID] [int] NOT NULL,
	[Fiyat] [decimal](10, 2) NOT NULL,
	[BaslangicTarihi] [datetime] NOT NULL,
	[BitisTarihi] [datetime] NOT NULL,
	[FirmaID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[SehirFiyatID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SifreSifirlama](
	[SifirlamaID] [int] IDENTITY(1,1) NOT NULL,
	[KullaniciID] [int] NOT NULL,
	[TokenHash] [char](64) NOT NULL,
	[OlusturmaTarihi] [datetime] NOT NULL,
	[SonGecerlilik] [datetime] NOT NULL,
	[KullanildiMi] [bit] NOT NULL,
	[IstekIp] [varchar](45) NULL,
PRIMARY KEY CLUSTERED 
(
	[SifirlamaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SadakatKurali](
	[KuralID] [int] IDENTITY(1,1) NOT NULL,
	[FirmaID] [int] NOT NULL,
	[Ad] [nvarchar](100) NOT NULL,
	[GerekenSefer] [int] NOT NULL,
	[GunSayisi] [int] NOT NULL,
	[IndirimTipi] [tinyint] NOT NULL,
	[IndirimDegeri] [decimal](10, 2) NOT NULL,
	[AktifMi] [bit] NOT NULL,
	[OlusturmaTarihi] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[KuralID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Bilet](
	[BiletID] [int] IDENTITY(1,1) NOT NULL,
	[SeferID] [int] NOT NULL,
	[YolcuID] [int] NOT NULL,
	[KoltukNo] [nvarchar](10) NOT NULL,
	[BiletFiyati] [decimal](10, 2) NOT NULL,
	[BaslangicSehirID] [int] NOT NULL,
	[VarisSehirID] [int] NOT NULL,
	[BiletDurumu] [bit] NOT NULL,
	[AlisTarihi] [datetime] NOT NULL,
	[PNR] [varchar](9) NOT NULL,
	[IptalTarihi] [datetime] NULL,
	[IptalNedeni] [nvarchar](200) NULL,
	[IndirimTutari] [decimal](10, 2) NULL,
	[KuponID] [int] NULL,
	[IndirimAciklama] [nvarchar](150) NULL,
	[AlanKullaniciID] [int] NULL,
	[BindiMi] [bit] NOT NULL,
	[BinisZamani] [datetime] NULL,
	[SatisKanali] [nvarchar](20) NULL,
 CONSTRAINT [PK__Bilet__9518DFE99FC7BCA7] PRIMARY KEY CLUSTERED 
(
	[BiletID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GuzergahSehirleri](
	[GuzergahID] [int] NOT NULL,
	[SehirID] [int] NOT NULL,
	[SiraNo] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[GuzergahID] ASC,
	[SehirID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Otobus](
	[OtobusID] [int] IDENTITY(1,1) NOT NULL,
	[FirmaID] [int] NOT NULL,
	[ModelID] [int] NOT NULL,
	[Plaka] [varchar](20) NOT NULL,
	[OtobusDurumu] [tinyint] NOT NULL,
	[Sil] [bit] NULL,
	[SurucuID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[OtobusID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Odeme](
	[OdemeID] [int] IDENTITY(1,1) NOT NULL,
	[BiletID] [int] NOT NULL,
	[OdemeTipi] [nvarchar](20) NOT NULL,
	[OdemeTarihi] [datetime] NOT NULL,
	[OdemeTutari] [decimal](10, 2) NOT NULL,
	[OdemeYapanID] [int] NOT NULL,
	[OdemeYapanTip] [nvarchar](10) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[OdemeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SeferPlan](
	[SeferPlanID] [int] IDENTITY(1,1) NOT NULL,
	[FirmaID] [int] NOT NULL,
	[OtobusID] [int] NOT NULL,
	[SurucuID] [int] NULL,
	[GuzergahID] [int] NOT NULL,
	[DonusGuzergahID] [int] NOT NULL,
	[IlkKalkis] [datetime] NOT NULL,
	[DinlenmeGun] [int] NOT NULL,
	[BitisTarihi] [date] NOT NULL,
	[Durum] [tinyint] NOT NULL,
	[OlusturmaTarihi] [datetime] NOT NULL,
 CONSTRAINT [PK_SeferPlan] PRIMARY KEY CLUSTERED 
(
	[SeferPlanID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PersonelHarcama](
	[HarcamaID] [int] IDENTITY(1,1) NOT NULL,
	[FirmaPersonelID] [int] NOT NULL,
	[HarcamaTuru] [nvarchar](100) NOT NULL,
	[Tutar] [decimal](10, 2) NOT NULL,
	[Aciklama] [nvarchar](200) NOT NULL,
	[HarcamaTipi] [bit] NOT NULL,
	[OtobusID] [int] NULL,
	[Tarih] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[HarcamaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Fatura](
	[FaturaID] [int] IDENTITY(1,1) NOT NULL,
	[OdemeID] [int] NOT NULL,
	[FaturaNo] [nvarchar](50) NOT NULL,
	[FaturaTarihi] [datetime] NOT NULL,
	[ToplamTutar] [decimal](10, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[FaturaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sefer](
	[SeferID] [int] IDENTITY(1,1) NOT NULL,
	[OtobusID] [int] NOT NULL,
	[GuzergahID] [int] NOT NULL,
	[KalkisYeriID] [int] NOT NULL,
	[VarisYeriID] [int] NOT NULL,
	[KalkisZamani] [time](7) NOT NULL,
	[BaslangicTarihi] [date] NOT NULL,
	[PeriyotGun] [tinyint] NOT NULL,
	[PeriyotSuresi] [int] NOT NULL,
	[SeferOlusturulduMu] [bit] NOT NULL,
	[SurucuID] [int] NULL,
	[Durum] [tinyint] NOT NULL,
	[VarisZamani] [datetime] NULL,
	[GecikmeDakika] [int] NOT NULL,
	[IptalNedeni] [nvarchar](250) NULL,
	[SeferPlanID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[SeferID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FaturaDetay](
	[FaturaDetayID] [int] IDENTITY(1,1) NOT NULL,
	[FaturaID] [int] NOT NULL,
	[BiletID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[FaturaDetayID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Yolcu] ON
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1, N'Ahmet', N'Yılmaz', N'12345678901', N'05551234567', N'E')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (2, N'Ayşe', N'Demir', N'23456789012', N'05441234567', N'K')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (3, N'Mehmet', N'Kaya', N'34567890123', N'05331234567', N'E')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (4, N'Fatma', N'Çelik', N'45678901234', N'05051234567', N'K')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (5, N'Can', N'Öztürk', N'56789012345', N'05551239876', N'E')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (6, N'Elif', N'Şahin', N'67890123456', N'05441239876', N'K')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (7, N'Murat', N'Aydın', N'78901234567', N'05331239876', N'E')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (8, N'Zeynep', N'Kurt', N'89012345678', N'05051239876', N'K')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (9, N'Kerem', N'Yıldız', N'90123456789', N'05551239999', N'E')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (10, N'Selin', N'Aslan', N'01234567890', N'05441239999', N'K')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (11, N'Mehmet', N'Acar', N'12345678911', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (12, N'Mert', N'Çetin', N'12345678911', N'51213123131', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (13, N'Mehmet', N'Acar', N'12345678911', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (14, N'Ayşe', N'Kaya', N'12345678999', N'12313123123', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (15, N'Mehmet', N'Acar', N'12345678900', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (16, N'Mehmet', N'Acar', N'12345678911', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (17, N'Mehmet', N'Acar', N'12345678900', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (18, N'Mehmet', N'Acar', N'12345678999', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (19, N'Mehmet', N'Acar', N'99999999999', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (20, N'Mehmet', N'Acar', N'77777777777', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (21, N'Sena', N'Mevsim', N'77773777777', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (22, N'Sena', N'Mevsim', N'12345678999', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (23, N'Mehmet', N'Acar', N'12231231231', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (24, N'Demo', N'Yolcu', N'61213123131', N'31231231231', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (25, N'Sena', N'Mevsim', N'56789002121', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (26, N'Sena', N'Mevsim', N'12345678999', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (27, N'Sena', N'Mevsim', N'99999999999', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1027, N'Sena', N'Mevsim', N'1234567899 ', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1028, N'Sena', N'Mevsim', N'12313213123', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1029, N'Sena', N'Mevsim', N'23919312313', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1030, N'Sena', N'Mevsim', N'12321312313', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1031, N'Sena', N'Mevsim', N'21522222222', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1032, N'Sena', N'Mevsim', N'78512231312', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1033, N'Mehmet', N'Kaz', N'12345678999', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1034, N'Baran', N'Yüce', N'66234234141', N'0539223123 ', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1035, N'Mehmet', N'Acar', N'12512112121', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1036, N'Mehmet Akif', N'Kara', N'12356812132', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1037, N'Ayşe', N'Yılmaz', N'12313132132', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1038, N'Fadime', N'Karaçalı', N'12612616121', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1039, N'Mustafa', N'Karaçam', N'21313131313', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1040, N'Ayşe', N'Kaya', N'25151332131', N'0541921532 ', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1041, N'Mert', N'Mevsim', N'42141414112', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1042, N'Muhammet', N'ATEŞ', N'77777777777', N'05613921236', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1043, N'Yağız  Demir', N'Bilek', N'92175712517', N'0546785213 ', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1044, N'Sudenur', N'Demir', N'26161312313', N'05496821123', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1045, N'Sena', N'Mevsim', N'21555555555', N'05392156542', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1046, N'Mehmet', N'Acar', N'45662222333', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1047, N'Mustafa', N'Acar', N'12312312313', N'05492719345', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1049, N'Test', N'Yolcu', N'10000000146', N'05550001122', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1050, N'Test', N'Yolcu', N'10000000146', N'05550001122', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1051, N'Test', N'Yolcu', N'10000000146', N'05550001122', N'0')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1052, N'Sena', N'Mevsim', N'55555555555', N'05392156542', N'0')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1053, N'Test', N'Yolcu', N'10000000146', N'05550001122', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1057, N'Ayşe', N'Kaya', N'12345678889', N'05321213121', N'0')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1058, N'Nur Yerli', N'Kaya', N'51231231233', N'05321231334', N'0')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1059, N'Sena', N'Mevsim', N'21312312313', N'05392156542', N'0')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1060, N'Cemal', N'Ak', N'22323232333', N'05654195217', N'1')
GO
INSERT [dbo].[Yolcu] ([YolcuID], [Ad], [Soyad], [TCNo], [Telefon], [Cinsiyet]) VALUES (1061, N'Ahmet', N'Mevsim', N'77451221526', N'05321521333', N'1')
GO
SET IDENTITY_INSERT [dbo].[Yolcu] OFF
GO
SET IDENTITY_INSERT [dbo].[Sehirler] ON
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (1, N'Adana')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (2, N'Adıyaman')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (3, N'Afyonkarahisar')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (4, N'Ağrı')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (5, N'Amasya')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (6, N'Ankara')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (7, N'Antalya')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (8, N'Artvin')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (9, N'Aydın')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (10, N'Balıkesir')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (11, N'Bilecik')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (12, N'Bingöl')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (13, N'Bitlis')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (14, N'Bolu')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (15, N'Burdur')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (16, N'Bursa')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (17, N'Çanakkale')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (18, N'Çankırı')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (19, N'Çorum')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (20, N'Denizli')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (21, N'Diyarbakır')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (22, N'Edirne')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (23, N'Elazığ')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (24, N'Erzincan')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (25, N'Erzurum')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (26, N'Eskişehir')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (27, N'Gaziantep')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (28, N'Giresun')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (29, N'Gümüşhane')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (30, N'Hakkâri')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (31, N'Hatay')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (32, N'Isparta')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (33, N'Mersin')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (34, N'İstanbul')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (35, N'İzmir')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (36, N'Kars')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (37, N'Kastamonu')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (38, N'Kayseri')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (39, N'Kırklareli')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (40, N'Kırşehir')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (41, N'Kocaeli')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (42, N'Konya')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (43, N'Kütahya')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (44, N'Malatya')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (45, N'Manisa')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (46, N'Kahramanmaraş')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (47, N'Mardin')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (48, N'Muğla')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (49, N'Muş')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (50, N'Nevşehir')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (51, N'Niğde')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (52, N'Ordu')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (53, N'Rize')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (54, N'Sakarya')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (55, N'Samsun')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (56, N'Siirt')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (57, N'Sinop')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (58, N'Sivas')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (59, N'Tekirdağ')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (60, N'Tokat')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (61, N'Trabzon')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (62, N'Tunceli')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (63, N'Şanlıurfa')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (64, N'Uşak')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (65, N'Van')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (66, N'Yozgat')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (67, N'Zonguldak')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (68, N'Aksaray')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (69, N'Bayburt')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (70, N'Karaman')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (71, N'Kırıkkale')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (72, N'Batman')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (73, N'Şırnak')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (74, N'Bartın')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (75, N'Ardahan')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (76, N'Iğdır')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (77, N'Yalova')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (78, N'Karabük')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (79, N'Kilis')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (80, N'Osmaniye')
GO
INSERT [dbo].[Sehirler] ([SehirID], [Sehir]) VALUES (81, N'Düzce')
GO
SET IDENTITY_INSERT [dbo].[Sehirler] OFF
GO
SET IDENTITY_INSERT [dbo].[OtobusModel] ON
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (1, N'Travego 2021', N'Mercedes', 41, N'2+1', 0, N'USB', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (2, N'Travego 2022', N'Mercedes', 41, N'2+1', 1, N'USB', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (3, N'Travego 2026', N'Mercedes', 41, N'2+1', 0, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (4, N'Tourismo 2024', N'Mercedes', 41, N'2+1', 0, N'USB', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (5, N'Intouro 2025', N'Mercedes', 41, N'2+1', 1, N'Priz', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (6, N'Safir 2021', N'Temsa', 39, N'2+1', 1, N'USB-C', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (7, N'Safir Plus 2022', N'Temsa', 41, N'2+1', 0, N'Priz', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (8, N'Maraton 2023', N'Temsa', 41, N'2+1', 0, N'USB', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (9, N'Safir 2024', N'Temsa', 41, N'2+1', 0, N'USB', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (10, N'Maraton XL 2025', N'Temsa', 41, N'2+1', 1, N'USB', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (11, N'Lion’s Coach 2021', N'MAN', 41, N'2+1', 1, N'USB', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (12, N'Lion’s Regio 2022', N'MAN', 41, N'2+1', 0, N'Priz', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (13, N'Neoplan 2023', N'MAN', 41, N'2+1', 0, N'Priz', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (14, N'Tourliner 2024', N'MAN', 41, N'2+1', 1, N'USB', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (15, N'Jetliner 2025', N'MAN', 41, N'2+1', 1, N'USB', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (16, N'Conecto 2021', N'Mercedes', 41, N'2+1', 0, N'Priz', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (17, N'Tourismo 2022', N'Mercedes', 41, N'2+1', 1, N'USB', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (18, N'Travego 2023 L', N'Mercedes', 41, N'2+1', 1, N'USB-C', 1, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (19, N'Intouro M 2024', N'Mercedes', 41, N'2+1', 1, N'USB', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (25, N'Travego 2022', N'Mercedes', 40, N'2+1', 1, N'USB-C', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (26, N'Travego 2022', N'Mercedes', 40, N'2+1', 1, N'USB-C', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (27, N'Travego 2022', N'Mercedes', 40, N'2+1', 1, N'USB-C', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (28, N'Travego 2025', N'Mercedes', 41, N'2+1', 0, N'USB-C', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (29, N'Safir 2021', N'Temsa', 41, N'2+1', 1, N'USB-C', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (30, N'Safir 2021', N'Temsa', 41, N'2+1', 1, N'USB-C', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (31, N'Safir 2021', N'Temsa', 41, N'2+1', 1, N'USB-C', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (32, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 1, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (33, N'Travego 2022', N'Mercedes', 41, N'2+1', 0, N'USB-C', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (34, N'Travego 2021', N'Mercedes', 41, N'2+1', 0, N'USB-C', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (35, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (36, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (37, N'Travego 2021', N'Mercedes', 41, N'2+1', 0, N'Priz', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (38, N'Travego 2021', N'Mercedes', 41, N'2+1', 0, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (39, N'Travego 2021', N'Mercedes', 41, N'2+1', 0, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (40, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (41, N'Travego 2021', N'Mercedes', 41, N'2+1', 0, N'USB-C', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (42, N'Travego 2021', N'Mercedes', 41, N'2+1', 0, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (43, N'Travego 2021', N'Mercedes', 42, N'2+1', 1, N'USB-C', 1, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (44, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (45, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (46, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (47, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (48, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (49, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (50, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (51, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (52, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (53, N'Travego 2021', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (54, N'Travego 2021', N'Mercedes', 41, N'2+1', 0, N'USB-C', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (55, N'Travego 2025', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (56, N'Intouro M 2024', N'Temsa', 41, N'2+1', 0, N'USB-C', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (57, N'Travego 2023', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (58, N' Travego 2025', N'Mercedes', 41, N'2+1', 1, N'USB-C', 1, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (59, N'Travego 2024', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (60, N'Travego 2023', N'Mercedes', 41, N'2+ 1', 0, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (61, N' Travego 2025', N'Mercedes', 41, N'2+1', 0, N'USB-C', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (62, N' Travego 2025', N'Mercedes', 41, N'2+1', 1, N'Priz', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (63, N' Travego 2025', N'Mercedes', 41, N'2+1', 0, N'USB', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (64, N' Travego 2025', N'Mercedes', 41, N'2+1', 0, N'USB', 1, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (65, N'Tourismo 2024', N'Mercedes-Benz ', 41, N'2+1', 1, N'USB', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (66, N'Tourismo', N'Mercedes-Benz ', 41, N'2+1', 0, N'USB', 1, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (67, N' Travego 2025', N'Mercedes', 41, N'2+1', 1, N'USB-C', 0, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (68, N' Travego 2025', N'Mercedes', 41, N'2+1', 1, N'Priz', 0, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (69, N' Travego 2025', N'Mercedes', 41, N'2+1', 0, N'USB-C', 1, 0)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (74, N'Travego 2025', N'Mercedes', 41, N'2+1', 1, N'USB-C', 1, 1)
GO
INSERT [dbo].[OtobusModel] ([ModelID], [ModelAdi], [Marka], [KoltukSayisi], [KoltukDuzeni], [Tv], [SarjTipi], [Internet], [Klima]) VALUES (75, N' Travego 2026', N'Mercedes-Benz ', 41, N'2+1', 0, N'USB', 0, 0)
GO
SET IDENTITY_INSERT [dbo].[OtobusModel] OFF
GO
SET IDENTITY_INSERT [dbo].[Kullanici] ON
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (1, N'Ali', N'Yılmaz', N'05301234567', N'aliyilmaz@ornek.test', N'aliyilmaz', N'$2a$11$aHdiGQg4c21d41MqxpGK3uMBaNTDpJg1Lf.B/PpF5cDDKr5tT1qC6', 0)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (2, N'Ayşe', N'Kara', N'05307654321', N'aysekara@ornek.test', N'aysekara', N'$2a$11$0.aBgsiQAbRbg9nky8ZPaekc3WshssRiL69whgYZGZFptK4UndBv2', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (3, N'Mehmet', N'Demir', N'05309998877', N'mehmetdemir@ornek.test', N'mehmetd', N'$2a$11$euW7MZ/3Ee9tKf1v6Lu.DeERrwO1MH8CaOunxyyssuuOwjvSFijNm', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (4, N'Zeynep', N'Aslan', N'05305556677', N'zeynepaslan@ornek.test', N'zeynepa', N'$2a$11$uvklhXHjC3pLAb5S/.91..zdCXgXb4xzhvq3O6FaKKzBavmZ0Mh06', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (5, N'Burak', N'Çelik', N'05301112233', N'burakcelik@ornek.test', N'burakc', N'$2a$11$KZKBb77EwteA/KTQqq4ANu2rVq9O5.OimXL3bM6iPo17WgTXAJmIe', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (6, N'Elif', N'Koç', N'05304445566', N'elifkoc@ornek.test', N'elifk', N'$2a$11$z0bYgsZ7ER9.RH4Wv44RUeAVMmC8KWgeQcEr.72kZLDcOnn26Z/T6', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (7, N'Emre', N'Aydın', N'05308889900', N'emreaydin@ornek.test', N'emrea', N'$2a$11$ednSQwu2TIJkQXxpIPWhjOErzsdykweQg1uE1/zT89DR5VXsi7rA.', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (8, N'Fatma', N'Şahin', N'05307778899', N'fatmasahin@ornek.test', N'fatmas', N'$2a$11$1EqkGNF8El9dsET9GKw/z.4Nf41JEuYRU1ojNdGo2oUkVl2nkDFbu', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (9, N'Ahmet', N'Öztürk', N'05302223344', N'ahmetozturk@ornek.test', N'ahmetoz', N'$2a$11$QSq1uF3Wlw3OYq7rLCypi.dJB3J63EiYVUKGgWXeRZZWtF8aT.MsC', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (10, N'Cem', N'Arslan', N'05306667788', N'cemarslan@ornek.test', N'cemars', N'$2a$11$RHn6a7jtFZRHrMpTCT38nu8X0xdGqlToDjyw82hudeBw9fZmWjGhe', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (11, N'Hülya', N'Kurt', N'05301110000', N'hulyakurt@ornek.test', N'hulyak', N'$2a$11$A.ZDMx1U/AQnFU5cQOVnzefTzLT3PBDakgfwGeHdPlc5GjCZTUof.', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (12, N'Hasan', N'Bozkurt', N'05303334455', N'hasanboz@ornek.test', N'hasanb', N'$2a$11$2zTbpljwc52JKnfzpCm6oOtWP8S2BkdTk2coeHj9NEwg84pqeYL8O', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (13, N'Melike', N'Kaya', N'05305550011', N'melikekaya@ornek.test', N'melikek', N'$2a$11$EWNSJaI5PfQntiFGwOr8wOcQBPCHxezwQfjtxLFXCX5.MvpVXz2oy', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (14, N'Yusuf', N'Uçar', N'05309991122', N'yusufucar@ornek.test', N'yusufu', N'$2a$11$BIN5LlgW9A2c75CKEj1IkuTMJE50yzVZzxbm5Kz8pzix/UbCCfWUW', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (15, N'Sevgi', N'Er', N'05307770099', N'sevgi.er@ornek.test', N'sevgie', N'$2a$11$rjwa6C/qhq4AeWsX2RLYqejsTcEOzV1cMr38kuDyNPEtbC8AJqHay', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (17, N'Demo', N'Üye 17', N'05000001017', N'uye17@busefer.test', N'uye17', N'$2a$11$KullanilamazDemoSifreKullanilamazDemoSifreKullanilama', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (18, N'Demo', N'Üye 18', N'05000001018', N'uye18@busefer.test', N'uye18', N'$2a$11$KullanilamazDemoSifreKullanilamazDemoSifreKullanilama', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (19, N'Demo', N'Üye 19', N'05000001019', N'uye19@busefer.test', N'uye19', N'$2a$11$KullanilamazDemoSifreKullanilamazDemoSifreKullanilama', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (20, N'Demo', N'Üye 20', N'05000001020', N'uye20@busefer.test', N'uye20', N'$2a$11$KullanilamazDemoSifreKullanilamazDemoSifreKullanilama', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (21, N'Demo', N'Üye 21', N'05000001021', N'uye21@busefer.test', N'uye21', N'$2a$11$KullanilamazDemoSifreKullanilamazDemoSifreKullanilama', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (22, N'Demo', N'Üye 22', N'05000001022', N'uye22@busefer.test', N'uye22', N'$2a$11$KullanilamazDemoSifreKullanilamazDemoSifreKullanilama', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (23, N'Demo', N'Üye 23', N'05000001023', N'uye23@busefer.test', N'uye23', N'$2a$11$KullanilamazDemoSifreKullanilamazDemoSifreKullanilama', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (24, N'Demo', N'Üye 24', N'05000001024', N'uye24@busefer.test', N'uye24', N'$2a$11$KullanilamazDemoSifreKullanilamazDemoSifreKullanilama', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (25, N'Demo', N'Üye 25', N'05000001025', N'uye25@busefer.test', N'uye25', N'$2a$11$KullanilamazDemoSifreKullanilamazDemoSifreKullanilama', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (26, N'Demo', N'Üye 26', N'05000001026', N'uye26@busefer.test', N'uye26', N'$2a$11$KullanilamazDemoSifreKullanilamazDemoSifreKullanilama', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (27, N'Demo', N'Üye 27', N'05000001027', N'uye27@busefer.test', N'uye27', N'$2a$11$KullanilamazDemoSifreKullanilamazDemoSifreKullanilama', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (28, N'Varan', N'Yonetici', N'05000000000', N'varanyonetici@busefer.test', N'varanyonetici', N'$2a$11$QZzWuZIcDOeMFccx3cVBSOiDorAykMqj.xtDBKV91aCCbv.Xf6Z2S', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (29, N'Varan', N'Yazihane', N'05000000001', N'varanyazihane@busefer.test', N'varanyazihane', N'$2a$11$liuTyo31Ap52Edf4lW8PoOil0eBmklX3Zbq7tcPvB.8tRRokmtcim', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (30, N'Test', N'Yolcu', N'05550001122', N'testyolcu@busefer.test', N'testyolcu', N'$2a$11$fg2TI.n4fYngroidtlCwYeXtDT2UnRkQXWBkIqBsU27uD7U2cBkQ6', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (31, N'Test', N'Admin', N'05000000001', N'testadmin@busefer.test', N'testadmin', N'$2a$11$G2X/VAn0tSra0lwDb4cdrOCXN/hViiGDEJyDRW4f6FDSRXLVa9.Qy', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (32, N'Metro', N'Yonetici', N'05000000012', N'metroyonetici@busefer.test', N'metroyonetici', N'$2a$11$gURXvtS0650xIYwo8KW40.V9G/GUFoSkQKCbv23OE5Q3FnZceyyxS', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (33, N'Pamukkale', N'Sofor', N'05000000013', N'pamukkalesofor@busefer.test', N'pamukkalesofor', N'$2a$11$WF0LayoMkUyMW2meWL1hduDNB4c2Mvk9uRmdldxdwsyE8flPk53qK', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (34, N'BestVan', N'Sofor', N'05000000014', N'bestvansofor@busefer.test', N'bestvansofor', N'$2a$11$ti.ymXN2n.jbmsTWSZyhp.vcMB8I5nRWLoeR.0fb93Lijp6sIW9DK', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (35, N'KamilKoc', N'Yazihane', N'05000000015', N'kamilkocyazihane@busefer.test', N'kamilkocyazihane', N'$2a$11$zXvdosj7lBbShKeAtIRnbO921dzDMbBD8LutS7pct9BRv3FgyMbbC', 1)
GO
INSERT [dbo].[Kullanici] ([KullaniciID], [Ad], [Soyad], [Telefon], [Email], [KullaniciAdi], [Sifre], [Sil]) VALUES (36, N'Ozlem', N'Calisan', N'05000000016', N'ozlemcalisan@busefer.test', N'ozlemcalisan', N'$2a$11$V2n/qJoaQucYKGdmQQ3w9OxZspnE/pQ.7LWkQ34skJ9ejdW9.kEJi', 1)
GO
SET IDENTITY_INSERT [dbo].[Kullanici] OFF
GO
SET IDENTITY_INSERT [dbo].[Firma] ON
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (1, N'Metro Turizm', N'TR120006200000000123456721', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (2, N'Pamukkale', N'TR560006200000000987211511', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (3, N'Özlem Diyarbakır', N'TR780006200000000111222333', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (4, N'Varan Turizm', N'TR340006200000000444555666', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (5, N'Nilüfer Turizm', N'TR990006200000000777888999', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (6, N'Ulusoy Seyahat', N'TR230006200000000000111222', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (7, N'Kamil Koç', N'TR890006200000000333444555', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (8, N'Mersin Nur Seyahat', N'TR670006200000000666777888', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (9, N'Yeni Kayısı', N'TR450006200000000999000111', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (10, N'Van Gölü', N'TR310006200000000222333424', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (11, N'Yeni Diyarbakır', N'TR210006900200030111222311', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (16, N'Has Diyarbakır', N'TR310006200000000222113424', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (19, N'Star Diyarbakır', N'TR212121200000000777888999', 1)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (20, N'Has Bingöl', N'TR414141200000000777888333', 0)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (21, N'Mersin Nur Seyahat', N'TR217105203530000028383449', 0)
GO
INSERT [dbo].[Firma] ([FirmaID], [FirmaAdi], [BankaHesapNo], [Sil]) VALUES (22, N'Best Van', N'TR990006200000000000000001', 1)
GO
SET IDENTITY_INSERT [dbo].[Firma] OFF
GO
SET IDENTITY_INSERT [dbo].[Guzergah] ON
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (1, N'İstanbul - Ankara', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 1)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (2, N'İstanbul - İzmir', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 3)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (3, N'İstanbul - Antalya', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 5)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (4, N'İstanbul - Diyarbakır', 1200, CAST(22.50 AS Decimal(5, 2)), 1, NULL, 7)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (5, N'Ankara - İstanbul', 1200, CAST(13.50 AS Decimal(5, 2)), 1, NULL, 9)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (6, N'İzmir - İstanbul', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 11)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (7, N'Antalya - İstanbul', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 13)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (8, N'Diyarbakır - İstanbul', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 15)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (9, N'Diyarbakır-Samsun', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 17)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (10, N'Diyarbakır › Malatya', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 19)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (11, N'Malatya Diyarbakır', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 20)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (12, N'Kahramanmaraş › Batman', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 21)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (13, N'Batman Kahramanmaraş', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 22)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (14, N'Batman › Kahramanmaraş', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 23)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (15, N'İstanbul › Muğla', 0, CAST(9.50 AS Decimal(5, 2)), 1, NULL, 25)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (16, N'Muğla İstanbul', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 26)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (17, N'Muğla › İstanbul', 0, CAST(9.50 AS Decimal(5, 2)), 1, NULL, 27)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (18, N'İstanbul › Trabzon', 0, CAST(15.00 AS Decimal(5, 2)), 1, NULL, 29)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (19, N'Trabzon İstanbul', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 30)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (20, N'Trabzon › İstanbul', 0, CAST(15.00 AS Decimal(5, 2)), 1, NULL, 31)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (21, N'İstanbul › Ankara', 1200, CAST(13.50 AS Decimal(5, 2)), 1, NULL, 10)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (22, N'İstanbul Bursa', 500, CAST(7.00 AS Decimal(5, 2)), 1, NULL, 33)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (23, N'Bursa › İstanbul', 500, CAST(7.00 AS Decimal(5, 2)), 1, NULL, 34)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (24, N'Diyarbakır › İstanbul', 1200, CAST(22.50 AS Decimal(5, 2)), 1, NULL, 8)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (25, N'Batman › Gaziantep', 560, CAST(7.50 AS Decimal(5, 2)), 1, NULL, 35)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (26, N'Gaziantep › Batman', 560, CAST(7.50 AS Decimal(5, 2)), 1, NULL, 36)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (27, N'İstanbul - Diyarbakır', 1350, CAST(21.00 AS Decimal(5, 2)), 1, 4, 1)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (28, N'Diyarbakır - İstanbul', 1350, CAST(21.00 AS Decimal(5, 2)), 1, 4, 2)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (29, N'Elazığ - Gaziantep', 600, CAST(7.00 AS Decimal(5, 2)), 1, 4, 3)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (30, N'Gaziantep - Elazığ', 600, CAST(7.00 AS Decimal(5, 2)), 1, 4, 4)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (31, N'Elazig - Gaziantep (Malatya, Adiyaman)', 400, CAST(6.50 AS Decimal(5, 2)), 1, 1, 1)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (32, N'Gaziantep - Elazig (Adiyaman, Malatya)', 400, CAST(6.50 AS Decimal(5, 2)), 1, 1, 2)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (33, N'Elazig - Gaziantep (Diyarbakir, Sanliurfa)', 560, CAST(7.50 AS Decimal(5, 2)), 1, 2, 1)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (34, N'Gaziantep - Elazig (Sanliurfa, Diyarbakir)', 560, CAST(7.50 AS Decimal(5, 2)), 1, 2, 2)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (35, N'Elazig - Gaziantep (Malatya, Kahramanmaras)', 430, CAST(6.00 AS Decimal(5, 2)), 1, 7, 1)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (36, N'Gaziantep - Elazig (Kahramanmaras, Malatya)', 430, CAST(6.00 AS Decimal(5, 2)), 1, 7, 2)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (37, N'Diyarbakir - Istanbul (Elazig, Kayseri, Ankara)', 1340, CAST(19.50 AS Decimal(5, 2)), 1, 3, 1)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (38, N'Istanbul - Diyarbakir (Ankara, Kayseri, Elazig)', 1340, CAST(19.50 AS Decimal(5, 2)), 1, 3, 2)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (39, N'Diyarbakir - Istanbul (Elazig, Sivas, Ankara)', 1370, CAST(20.00 AS Decimal(5, 2)), 1, 11, 1)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (40, N'Istanbul - Diyarbakir (Ankara, Sivas, Elazig)', 1370, CAST(20.00 AS Decimal(5, 2)), 1, 11, 2)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (41, N'Diyarbakir - Istanbul (Sanliurfa, Adana, Ankara)', 1520, CAST(21.50 AS Decimal(5, 2)), 1, 22, 1)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (42, N'Istanbul - Diyarbakir (Ankara, Adana, Sanliurfa)', 1520, CAST(21.50 AS Decimal(5, 2)), 1, 22, 2)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (43, N'Bursa - İstanbul', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 4)
GO
INSERT [dbo].[Guzergah] ([GuzergahID], [GuzergahAdi], [MesafeKm], [SureSaat], [AktifMi], [FirmaID], [GuzergahNo]) VALUES (44, N'Samsun - Diyarbakır', 0, CAST(0.00 AS Decimal(5, 2)), 1, NULL, 18)
GO
SET IDENTITY_INSERT [dbo].[Guzergah] OFF
GO
SET IDENTITY_INSERT [dbo].[FirmaPersonel] ON
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (2, 1, 2, 2, CAST(4500.50 AS Decimal(18, 2)), 0)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (3, 1, 3, 2, CAST(4600.00 AS Decimal(18, 2)), 0)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (4, 1, 4, 3, CAST(3000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (5, 1, 5, 1, CAST(9000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (6, 1, 6, 3, CAST(3200.75 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (7, 2, 7, 2, CAST(10000.00 AS Decimal(18, 2)), 0)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (8, 2, 8, 3, CAST(3100.00 AS Decimal(18, 2)), 0)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (9, 2, 9, 1, CAST(8500.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (10, 2, 10, 2, CAST(4700.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (11, 9, 15, 1, CAST(15000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (12, 8, 12, 3, CAST(10000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (13, 6, 10, 3, CAST(15000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (16, 1, 19, 1, CAST(14000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (17, 4, 22, 3, CAST(12000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (18, 9, 27, 2, CAST(20000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (19, 4, 11, 3, CAST(23000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (20, 4, 23, 3, CAST(27000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (21, 4, 13, 2, CAST(25000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (22, 8, 26, 1, CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (23, 4, 28, 1, CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (24, 4, 29, 4, CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (25, 4, 14, 3, CAST(55000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (27, 4, 18, 3, CAST(58000.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (29, 1, 32, 1, CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (30, 2, 33, 3, CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (31, 22, 34, 3, CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (32, 7, 35, 4, CAST(0.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[FirmaPersonel] ([PersonelID], [FirmaID], [KullaniciID], [YetkiTipi], [Maas], [AktifMi]) VALUES (33, 3, 36, 2, CAST(0.00 AS Decimal(18, 2)), 1)
GO
SET IDENTITY_INSERT [dbo].[FirmaPersonel] OFF
GO
SET IDENTITY_INSERT [dbo].[IndirimKuponu] ON
GO
INSERT [dbo].[IndirimKuponu] ([KuponID], [FirmaID], [Kod], [Aciklama], [IndirimTipi], [IndirimDegeri], [MinTutar], [BaslangicTarihi], [BitisTarihi], [KullanimLimiti], [KullanimSayisi], [AktifMi], [OlusturmaTarihi]) VALUES (1, 4, N'YILBASI25', N'Yılbaşı kampanyası', 1, CAST(25.00 AS Decimal(10, 2)), NULL, CAST(N'2026-12-15T00:00:00.000' AS DateTime), CAST(N'2027-01-05T23:59:59.000' AS DateTime), 100, 2, 1, CAST(N'2026-12-16T00:36:20.420' AS DateTime))
GO
INSERT [dbo].[IndirimKuponu] ([KuponID], [FirmaID], [Kod], [Aciklama], [IndirimTipi], [IndirimDegeri], [MinTutar], [BaslangicTarihi], [BitisTarihi], [KullanimLimiti], [KullanimSayisi], [AktifMi], [OlusturmaTarihi]) VALUES (2, 4, N'SONSEFER', N'Son yıllara özgü kupon', 1, CAST(15.00 AS Decimal(10, 2)), CAST(1000.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:00:00.000' AS DateTime), CAST(N'2027-01-16T23:59:59.000' AS DateTime), 200, 0, 1, CAST(N'2026-12-16T00:44:09.693' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[IndirimKuponu] OFF
GO
SET IDENTITY_INSERT [dbo].[Admin] ON
GO
INSERT [dbo].[Admin] ([AdminID], [KullaniciID], [YetkiSeviyesi]) VALUES (2, 17, N'3')
GO
INSERT [dbo].[Admin] ([AdminID], [KullaniciID], [YetkiSeviyesi]) VALUES (3, 31, N'3')
GO
SET IDENTITY_INSERT [dbo].[Admin] OFF
GO
SET IDENTITY_INSERT [dbo].[SehirFiyat] ON
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (1, 1, 46, CAST(120.00 AS Decimal(10, 2)), CAST(N'2025-08-05T20:41:54.627' AS DateTime), CAST(N'2026-08-05T20:41:54.627' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (2, 54, 11, CAST(90.00 AS Decimal(10, 2)), CAST(N'2025-08-05T20:42:14.123' AS DateTime), CAST(N'2026-08-05T20:42:14.123' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (3, 21, 72, CAST(120.00 AS Decimal(10, 2)), CAST(N'2025-08-05T20:42:25.157' AS DateTime), CAST(N'2026-08-05T20:42:25.157' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (4, 80, 31, CAST(150.00 AS Decimal(10, 2)), CAST(N'2025-08-05T20:42:39.530' AS DateTime), CAST(N'2026-08-05T20:42:39.530' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (5, 21, 49, CAST(160.00 AS Decimal(10, 2)), CAST(N'2025-08-05T20:42:51.697' AS DateTime), CAST(N'2026-08-05T20:42:51.697' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (6, 63, 47, CAST(180.00 AS Decimal(10, 2)), CAST(N'2025-08-05T20:43:06.447' AS DateTime), CAST(N'2026-08-05T20:43:06.447' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (7, 27, 46, CAST(155.00 AS Decimal(10, 2)), CAST(N'2025-08-05T20:43:17.150' AS DateTime), CAST(N'2026-08-05T20:43:17.150' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (8, 21, 63, CAST(280.00 AS Decimal(10, 2)), CAST(N'2025-07-01T00:00:00.000' AS DateTime), CAST(N'2025-12-31T00:00:00.000' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (9, 63, 27, CAST(300.00 AS Decimal(10, 2)), CAST(N'2025-07-01T00:00:00.000' AS DateTime), CAST(N'2025-12-31T00:00:00.000' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (10, 27, 80, CAST(200.00 AS Decimal(10, 2)), CAST(N'2025-07-01T00:00:00.000' AS DateTime), CAST(N'2025-12-31T00:00:00.000' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (11, 80, 1, CAST(200.00 AS Decimal(10, 2)), CAST(N'2025-10-27T00:00:00.000' AS DateTime), CAST(N'2025-12-31T00:00:00.000' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (12, 21, 23, CAST(300.00 AS Decimal(10, 2)), CAST(N'2025-08-02T00:00:00.000' AS DateTime), CAST(N'2025-12-30T00:00:00.000' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (13, 1, 68, CAST(250.00 AS Decimal(10, 2)), CAST(N'2025-10-30T00:00:00.000' AS DateTime), CAST(N'2025-11-30T00:00:00.000' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (14, 22, 37, CAST(120.00 AS Decimal(10, 2)), CAST(N'2025-05-30T00:00:00.000' AS DateTime), CAST(N'2025-10-30T00:00:00.000' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (19, 6, 14, CAST(350.00 AS Decimal(10, 2)), CAST(N'2025-08-04T07:40:16.170' AS DateTime), CAST(N'2026-08-04T07:40:16.170' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (20, 14, 54, CAST(180.00 AS Decimal(10, 2)), CAST(N'2025-08-04T01:04:33.423' AS DateTime), CAST(N'2026-08-04T01:04:33.423' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (21, 54, 81, CAST(100.00 AS Decimal(10, 2)), CAST(N'2025-12-26T11:28:45.053' AS DateTime), CAST(N'2026-12-26T11:28:45.053' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (22, 41, 34, CAST(120.00 AS Decimal(10, 2)), CAST(N'2025-12-24T18:34:16.250' AS DateTime), CAST(N'2026-12-24T18:34:16.250' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (23, 44, 58, CAST(120.00 AS Decimal(10, 2)), CAST(N'2025-12-24T14:14:30.617' AS DateTime), CAST(N'2026-12-24T14:14:30.617' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (24, 21, 12, CAST(180.00 AS Decimal(10, 2)), CAST(N'2025-12-24T14:15:52.913' AS DateTime), CAST(N'2026-12-24T14:15:52.913' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (25, 34, 59, CAST(270.00 AS Decimal(10, 2)), CAST(N'2025-12-24T14:18:20.213' AS DateTime), CAST(N'2026-12-24T14:18:20.213' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (26, 44, 23, CAST(170.00 AS Decimal(10, 2)), CAST(N'2025-12-24T14:19:11.120' AS DateTime), CAST(N'2026-12-24T14:19:11.120' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (31, 23, 44, CAST(170.00 AS Decimal(10, 2)), CAST(N'2025-12-24T00:00:00.000' AS DateTime), CAST(N'2026-12-24T00:00:00.000' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (32, 46, 44, CAST(200.00 AS Decimal(10, 2)), CAST(N'2025-12-24T16:25:53.207' AS DateTime), CAST(N'2026-12-24T16:25:53.207' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (33, 41, 16, CAST(140.00 AS Decimal(10, 2)), CAST(N'2025-12-24T18:34:47.137' AS DateTime), CAST(N'2026-12-24T18:34:47.137' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (34, 16, 10, CAST(165.00 AS Decimal(10, 2)), CAST(N'2025-12-24T18:35:22.590' AS DateTime), CAST(N'2026-12-24T18:35:22.590' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (35, 10, 45, CAST(170.00 AS Decimal(10, 2)), CAST(N'2025-12-24T18:35:35.690' AS DateTime), CAST(N'2026-12-24T18:35:35.690' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (36, 45, 35, CAST(180.00 AS Decimal(10, 2)), CAST(N'2025-12-24T18:36:08.577' AS DateTime), CAST(N'2026-12-24T18:36:08.577' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (37, 35, 9, CAST(150.00 AS Decimal(10, 2)), CAST(N'2025-12-24T18:36:29.827' AS DateTime), CAST(N'2026-12-24T18:36:29.827' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (38, 9, 48, CAST(145.00 AS Decimal(10, 2)), CAST(N'2025-12-24T18:36:47.060' AS DateTime), CAST(N'2026-12-24T18:36:47.060' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (39, 41, 54, CAST(150.00 AS Decimal(10, 2)), CAST(N'2025-12-26T11:24:18.250' AS DateTime), CAST(N'2026-12-26T11:24:18.250' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (40, 81, 67, CAST(120.00 AS Decimal(10, 2)), CAST(N'2025-12-26T11:24:43.503' AS DateTime), CAST(N'2026-12-26T11:24:43.503' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (41, 67, 74, CAST(130.00 AS Decimal(10, 2)), CAST(N'2025-12-26T11:26:05.053' AS DateTime), CAST(N'2026-12-26T11:26:05.053' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (42, 74, 37, CAST(165.00 AS Decimal(10, 2)), CAST(N'2025-12-26T11:26:18.393' AS DateTime), CAST(N'2026-12-26T11:26:18.393' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (43, 37, 57, CAST(180.00 AS Decimal(10, 2)), CAST(N'2025-12-26T11:26:32.630' AS DateTime), CAST(N'2026-12-26T11:26:32.630' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (44, 57, 55, CAST(200.00 AS Decimal(10, 2)), CAST(N'2025-12-26T11:26:49.553' AS DateTime), CAST(N'2026-12-26T11:26:49.553' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (45, 55, 52, CAST(110.00 AS Decimal(10, 2)), CAST(N'2025-12-26T11:27:33.220' AS DateTime), CAST(N'2026-12-26T11:27:33.220' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (46, 52, 28, CAST(175.00 AS Decimal(10, 2)), CAST(N'2025-12-26T11:27:47.913' AS DateTime), CAST(N'2026-12-26T11:27:47.913' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (47, 28, 61, CAST(200.00 AS Decimal(10, 2)), CAST(N'2025-12-26T11:28:01.980' AS DateTime), CAST(N'2026-12-26T11:28:01.980' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (48, 12, 49, CAST(120.00 AS Decimal(10, 2)), CAST(N'2025-12-26T15:06:51.637' AS DateTime), CAST(N'2026-12-26T15:06:51.637' AS DateTime), NULL)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (49, 34, 41, CAST(100.00 AS Decimal(10, 2)), CAST(N'2026-12-15T23:43:28.447' AS DateTime), CAST(N'2031-12-15T23:44:28.447' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (50, 41, 54, CAST(110.00 AS Decimal(10, 2)), CAST(N'2026-12-15T23:43:28.447' AS DateTime), CAST(N'2031-12-15T23:44:28.447' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (51, 54, 14, CAST(120.00 AS Decimal(10, 2)), CAST(N'2026-12-15T23:43:28.447' AS DateTime), CAST(N'2031-12-15T23:44:28.447' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (52, 14, 6, CAST(130.00 AS Decimal(10, 2)), CAST(N'2026-12-15T23:43:28.447' AS DateTime), CAST(N'2031-12-15T23:44:28.447' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (53, 6, 40, CAST(140.00 AS Decimal(10, 2)), CAST(N'2026-12-15T23:43:28.447' AS DateTime), CAST(N'2031-12-15T23:44:28.447' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (54, 40, 38, CAST(150.00 AS Decimal(10, 2)), CAST(N'2026-12-15T23:43:28.447' AS DateTime), CAST(N'2031-12-15T23:44:28.447' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (55, 38, 58, CAST(160.00 AS Decimal(10, 2)), CAST(N'2026-12-15T23:43:28.447' AS DateTime), CAST(N'2031-12-15T23:44:28.447' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (56, 58, 44, CAST(170.00 AS Decimal(10, 2)), CAST(N'2026-12-15T23:43:28.447' AS DateTime), CAST(N'2031-12-15T23:44:28.447' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (57, 44, 23, CAST(180.00 AS Decimal(10, 2)), CAST(N'2026-12-15T23:43:28.447' AS DateTime), CAST(N'2031-12-15T23:44:28.447' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (58, 23, 21, CAST(190.00 AS Decimal(10, 2)), CAST(N'2026-12-15T23:43:28.447' AS DateTime), CAST(N'2031-12-15T23:44:28.447' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (60, 34, 59, CAST(250.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:00:29.997' AS DateTime), CAST(N'2031-12-16T00:01:29.997' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (61, 1, 31, CAST(120.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:07:00.843' AS DateTime), CAST(N'2031-12-16T00:08:00.843' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (62, 1, 46, CAST(150.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:07:00.870' AS DateTime), CAST(N'2031-12-16T00:08:00.870' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (63, 1, 38, CAST(200.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:07:00.887' AS DateTime), CAST(N'2031-12-16T00:08:00.887' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (64, 1, 33, CAST(230.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:07:00.903' AS DateTime), CAST(N'2031-12-16T00:08:00.903' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (65, 1, 51, CAST(220.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:07:00.920' AS DateTime), CAST(N'2031-12-16T00:08:00.920' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (66, 1, 80, CAST(220.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:07:00.933' AS DateTime), CAST(N'2031-12-16T00:08:00.933' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (67, 21, 63, CAST(220.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:08:04.613' AS DateTime), CAST(N'2031-12-16T00:09:04.613' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (68, 63, 27, CAST(250.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:08:12.353' AS DateTime), CAST(N'2031-12-16T00:09:12.353' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (69, 6, 18, CAST(300.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:08:25.033' AS DateTime), CAST(N'2031-12-16T00:09:25.033' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (70, 23, 24, CAST(120.00 AS Decimal(10, 2)), CAST(N'2026-12-16T00:51:48.170' AS DateTime), CAST(N'2031-12-16T00:52:48.170' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (71, 23, 44, CAST(160.00 AS Decimal(10, 2)), CAST(N'2026-12-16T14:16:27.950' AS DateTime), CAST(N'2031-12-16T14:17:27.950' AS DateTime), 1)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (72, 44, 2, CAST(140.00 AS Decimal(10, 2)), CAST(N'2026-12-16T14:16:27.950' AS DateTime), CAST(N'2031-12-16T14:17:27.950' AS DateTime), 1)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (73, 2, 27, CAST(170.00 AS Decimal(10, 2)), CAST(N'2026-12-16T14:16:27.950' AS DateTime), CAST(N'2031-12-16T14:17:27.950' AS DateTime), 1)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (74, 23, 21, CAST(200.00 AS Decimal(10, 2)), CAST(N'2026-12-16T14:16:27.950' AS DateTime), CAST(N'2031-12-16T14:17:27.950' AS DateTime), 2)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (75, 21, 63, CAST(230.00 AS Decimal(10, 2)), CAST(N'2026-12-16T14:16:27.950' AS DateTime), CAST(N'2031-12-16T14:17:27.950' AS DateTime), 2)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (76, 63, 27, CAST(240.00 AS Decimal(10, 2)), CAST(N'2026-12-16T14:16:27.950' AS DateTime), CAST(N'2031-12-16T14:17:27.950' AS DateTime), 2)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (77, 23, 44, CAST(175.00 AS Decimal(10, 2)), CAST(N'2026-12-16T14:16:27.950' AS DateTime), CAST(N'2031-12-16T14:17:27.950' AS DateTime), 7)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (78, 44, 46, CAST(210.00 AS Decimal(10, 2)), CAST(N'2026-12-16T14:16:27.950' AS DateTime), CAST(N'2031-12-16T14:17:27.950' AS DateTime), 7)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (79, 46, 27, CAST(150.00 AS Decimal(10, 2)), CAST(N'2026-12-16T14:16:27.950' AS DateTime), CAST(N'2031-12-16T14:17:27.950' AS DateTime), 7)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (80, 21, 23, CAST(190.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 3)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (81, 23, 44, CAST(180.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 3)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (82, 44, 38, CAST(260.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 3)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (83, 38, 40, CAST(150.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 3)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (84, 40, 6, CAST(140.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 3)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (85, 6, 14, CAST(170.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 3)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (86, 14, 81, CAST(90.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 3)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (87, 81, 54, CAST(70.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 3)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (88, 54, 41, CAST(80.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 3)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (89, 41, 34, CAST(110.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 3)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (90, 21, 23, CAST(185.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 11)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (91, 23, 44, CAST(175.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 11)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (92, 44, 58, CAST(210.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 11)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (93, 58, 66, CAST(160.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 11)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (94, 66, 71, CAST(120.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 11)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (95, 71, 6, CAST(80.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 11)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (96, 6, 14, CAST(165.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 11)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (97, 14, 81, CAST(85.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 11)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (98, 81, 54, CAST(70.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 11)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (99, 54, 41, CAST(80.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 11)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (100, 41, 34, CAST(105.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 11)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (101, 21, 63, CAST(200.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (102, 63, 27, CAST(210.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (103, 27, 80, CAST(130.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (104, 80, 1, CAST(110.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (105, 1, 51, CAST(190.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (106, 51, 68, CAST(120.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (107, 68, 6, CAST(170.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (108, 6, 14, CAST(170.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (109, 14, 81, CAST(90.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (110, 81, 54, CAST(70.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (111, 54, 41, CAST(80.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (112, 41, 34, CAST(110.00 AS Decimal(10, 2)), CAST(N'2026-12-16T15:01:24.850' AS DateTime), CAST(N'2031-12-16T15:02:24.850' AS DateTime), 22)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (113, 80, 27, CAST(180.00 AS Decimal(10, 2)), CAST(N'2026-12-16T16:39:54.010' AS DateTime), CAST(N'2031-12-16T16:40:54.010' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (114, 2, 21, CAST(150.00 AS Decimal(10, 2)), CAST(N'2026-12-16T22:01:01.937' AS DateTime), CAST(N'2031-12-16T22:02:01.937' AS DateTime), 4)
GO
INSERT [dbo].[SehirFiyat] ([SehirFiyatID], [BaslangicSehirID], [VarisSehirID], [Fiyat], [BaslangicTarihi], [BitisTarihi], [FirmaID]) VALUES (115, 4, 13, CAST(300.00 AS Decimal(10, 2)), CAST(N'2026-12-16T22:01:07.887' AS DateTime), CAST(N'2031-12-16T22:02:07.887' AS DateTime), 4)
GO
SET IDENTITY_INSERT [dbo].[SehirFiyat] OFF
GO
SET IDENTITY_INSERT [dbo].[SadakatKurali] ON
GO
INSERT [dbo].[SadakatKurali] ([KuralID], [FirmaID], [Ad], [GerekenSefer], [GunSayisi], [IndirimTipi], [IndirimDegeri], [AktifMi], [OlusturmaTarihi]) VALUES (1, 4, N'Sadık yolcu indirimi', 4, 90, 1, CAST(10.00 AS Decimal(10, 2)), 1, CAST(N'2026-12-16T00:36:20.400' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[SadakatKurali] OFF
GO
SET IDENTITY_INSERT [dbo].[Bilet] ON
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1, 1, 1, N'13', CAST(0.00 AS Decimal(10, 2)), 54, 21, 1, CAST(N'2025-07-28T09:00:00.000' AS DateTime), N'DEF789012', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (2, 1, 2, N'12', CAST(0.00 AS Decimal(10, 2)), 63, 21, 1, CAST(N'2025-07-28T09:10:00.000' AS DateTime), N'GFC634521', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (3, 1, 3, N'21', CAST(0.00 AS Decimal(10, 2)), 27, 63, 1, CAST(N'2025-07-28T09:20:00.000' AS DateTime), N'AFK664521', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (4, 1, 3, N'32', CAST(0.00 AS Decimal(10, 2)), 27, 21, 1, CAST(N'2025-07-28T09:30:00.000' AS DateTime), N'JCKC63411', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (5, 1, 4, N'31', CAST(0.00 AS Decimal(10, 2)), 6, 27, 1, CAST(N'2025-07-28T09:40:00.000' AS DateTime), N'MNM617529', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (6, 1, 5, N'35', CAST(0.00 AS Decimal(10, 2)), 6, 21, 1, CAST(N'2025-07-28T09:50:00.000' AS DateTime), N'YTA617521', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (7, 1, 6, N'37', CAST(0.00 AS Decimal(10, 2)), 6, 63, 1, CAST(N'2025-07-28T10:00:00.000' AS DateTime), N'MRE365521', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (8, 1, 7, N'18', CAST(0.00 AS Decimal(10, 2)), 34, 21, 1, CAST(N'2025-07-28T10:10:00.000' AS DateTime), N'KKE931252', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (9, 1, 8, N'19', CAST(0.00 AS Decimal(10, 2)), 34, 81, 1, CAST(N'2025-07-28T10:20:00.000' AS DateTime), N'ABF163452', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (10, 1, 9, N'10', CAST(0.00 AS Decimal(10, 2)), 34, 41, 1, CAST(N'2025-07-28T10:30:00.000' AS DateTime), N'MHR634521', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (15, 1, 10, N'15', CAST(0.00 AS Decimal(10, 2)), 34, 21, 1, CAST(N'2025-08-04T10:21:52.040' AS DateTime), N'DES634510', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (16, 5, 9, N'12', CAST(0.00 AS Decimal(10, 2)), 21, 27, 1, CAST(N'2025-08-05T19:22:19.397' AS DateTime), N'577018341', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (17, 9, 10, N'12', CAST(0.00 AS Decimal(10, 2)), 21, 27, 1, CAST(N'2025-08-05T20:14:51.840' AS DateTime), N'970695244', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (18, 0, 0, N'', CAST(0.00 AS Decimal(10, 2)), 0, 0, 1, CAST(N'2025-08-05T20:41:09.580' AS DateTime), N'403258794', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (26, 24, 19, N'41,37', CAST(2400.00 AS Decimal(10, 2)), 55, 21, 1, CAST(N'2025-08-07T11:06:30.373' AS DateTime), N'930079030', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (27, 24, 20, N'25,24', CAST(2400.00 AS Decimal(10, 2)), 55, 21, 1, CAST(N'2025-08-07T11:07:45.630' AS DateTime), N'419607317', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (28, 37, 21, N'40', CAST(1200.00 AS Decimal(10, 2)), 55, 21, 1, CAST(N'2025-08-07T11:15:10.267' AS DateTime), N'679966201', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (29, 24, 22, N'35', CAST(1200.00 AS Decimal(10, 2)), 55, 21, 1, CAST(N'2025-08-07T11:46:43.543' AS DateTime), N'193546917', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (30, 26, 23, N'25', CAST(1200.00 AS Decimal(10, 2)), 55, 21, 1, CAST(N'2025-08-07T13:16:46.290' AS DateTime), N'165980151', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (31, 26, 24, N'31', CAST(1200.00 AS Decimal(10, 2)), 55, 21, 1, CAST(N'2025-08-07T13:20:32.850' AS DateTime), N'343289167', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (32, 61, 25, N'30', CAST(1200.00 AS Decimal(10, 2)), 55, 21, 1, CAST(N'2025-08-11T23:29:26.273' AS DateTime), N'969717019', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (33, 69, 26, N'37', CAST(1200.00 AS Decimal(10, 2)), 55, 21, 1, CAST(N'2025-08-19T14:55:08.910' AS DateTime), N'221181539', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (34, 46, 27, N'25', CAST(600.00 AS Decimal(10, 2)), 21, 55, 1, CAST(N'2025-08-24T15:59:34.633' AS DateTime), N'284244319', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1034, 98, 1027, N'41,36', CAST(100.00 AS Decimal(10, 2)), 55, 21, 1, CAST(N'2025-09-07T15:04:02.793' AS DateTime), N'726596544', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1035, 108, 1028, N'35,38,29', CAST(150.00 AS Decimal(10, 2)), 55, 21, 1, CAST(N'2025-12-23T00:20:00.753' AS DateTime), N'657648696', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1036, 110, 1029, N'23', CAST(300.00 AS Decimal(10, 2)), 55, 21, 1, CAST(N'2025-12-24T15:38:19.467' AS DateTime), N'330894682', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1037, 120, 1030, N'22', CAST(300.00 AS Decimal(10, 2)), 44, 21, 1, CAST(N'2025-12-24T15:42:36.163' AS DateTime), N'855796377', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1038, 120, 1031, N'34', CAST(470.00 AS Decimal(10, 2)), 44, 21, 1, CAST(N'2025-12-24T16:11:52.813' AS DateTime), N'565323015', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1039, 141, 1032, N'27,34', CAST(1580.00 AS Decimal(10, 2)), 46, 72, 1, CAST(N'2025-12-24T16:33:00.807' AS DateTime), N'843927993', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1040, 156, 1033, N'19', CAST(1070.00 AS Decimal(10, 2)), 34, 48, 1, CAST(N'2025-12-24T18:42:04.103' AS DateTime), N'034111783', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1041, 156, 1034, N'34', CAST(925.00 AS Decimal(10, 2)), 34, 48, 1, CAST(N'2025-12-24T18:43:02.517' AS DateTime), N'874560911', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1042, 156, 1035, N'3', CAST(925.00 AS Decimal(10, 2)), 34, 48, 1, CAST(N'2025-12-24T19:24:41.423' AS DateTime), N'164553986', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1043, 156, 1036, N'8', CAST(665.00 AS Decimal(10, 2)), 16, 9, 1, CAST(N'2025-12-24T19:52:48.797' AS DateTime), N'633386493', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1044, 156, 1037, N'29', CAST(805.00 AS Decimal(10, 2)), 41, 9, 1, CAST(N'2025-12-24T20:15:42.217' AS DateTime), N'726100135', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1045, 157, 1038, N'10', CAST(330.00 AS Decimal(10, 2)), 9, 45, 1, CAST(N'2025-12-24T20:16:41.330' AS DateTime), N'013453701', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1046, 159, 1039, N'13', CAST(665.00 AS Decimal(10, 2)), 9, 16, 1, CAST(N'2025-12-25T13:45:55.667' AS DateTime), N'654244880', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1047, 157, 1040, N'7', CAST(150.00 AS Decimal(10, 2)), 9, 35, 1, CAST(N'2025-12-25T14:41:52.177' AS DateTime), N'895455119', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1048, 120, 1041, N'5,2', CAST(940.00 AS Decimal(10, 2)), 44, 21, 1, CAST(N'2025-12-25T14:46:05.570' AS DateTime), N'236024705', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1049, 143, 1042, N'8,9', CAST(240.00 AS Decimal(10, 2)), 21, 72, 1, CAST(N'2025-12-26T11:04:31.733' AS DateTime), N'178197560', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1050, 143, 1043, N'41,10,23,1', CAST(480.00 AS Decimal(10, 2)), 21, 72, 1, CAST(N'2025-12-26T11:09:36.310' AS DateTime), N'106007174', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1051, 172, 1044, N'16,17,18', CAST(2055.00 AS Decimal(10, 2)), 61, 57, 1, CAST(N'2025-12-26T11:37:36.457' AS DateTime), N'097843329', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1052, 171, 1045, N'4', CAST(1650.00 AS Decimal(10, 2)), 34, 61, 1, CAST(N'2025-12-26T11:46:08.680' AS DateTime), N'208185166', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1053, 175, 1046, N'4', CAST(490.00 AS Decimal(10, 2)), 34, 67, 1, CAST(N'2025-12-28T18:59:46.663' AS DateTime), N'560219972', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1054, 175, 1047, N'29', CAST(370.00 AS Decimal(10, 2)), 34, 81, 1, CAST(N'2025-12-28T19:18:33.607' AS DateTime), N'217877009', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1055, 219, 1, N'1', CAST(1450.00 AS Decimal(10, 2)), 21, 34, 1, CAST(N'2026-12-15T23:44:48.997' AS DateTime), N'TEST1055', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1056, 219, 2, N'5', CAST(1450.00 AS Decimal(10, 2)), 21, 34, 1, CAST(N'2026-12-15T23:44:49.013' AS DateTime), N'TEST1056', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1057, 219, 2, N'39', CAST(620.00 AS Decimal(10, 2)), 44, 6, 1, CAST(N'2026-12-15T23:44:49.020' AS DateTime), N'TEST1057', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1058, 216, 1, N'12', CAST(620.00 AS Decimal(10, 2)), 6, 44, 1, CAST(N'2026-12-15T23:44:49.027' AS DateTime), N'TEST1058', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1059, 221, 1, N'7', CAST(1015.00 AS Decimal(10, 2)), 21, 34, 1, CAST(N'2026-12-16T00:36:26.057' AS DateTime), N'TEST1059', NULL, NULL, CAST(435.00 AS Decimal(10, 2)), NULL, N'Test kuralı (%30, son 30 günde 2 yolculuk)', NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1060, 221, 1, N'8', CAST(1087.50 AS Decimal(10, 2)), 21, 34, 1, CAST(N'2026-12-16T00:36:30.567' AS DateTime), N'TEST1060', NULL, NULL, CAST(362.50 AS Decimal(10, 2)), 1, N'Kupon YILBASI25 (%25)', NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1070, 229, 1049, N'5,6', CAST(620.00 AS Decimal(10, 2)), 44, 27, 0, CAST(N'2026-12-16T14:21:25.033' AS DateTime), N'458045321', CAST(N'2026-12-16T14:35:56.660' AS DateTime), N'Test: iptal sonrası koltuk kontrolü', NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1071, 227, 1050, N'10', CAST(495.00 AS Decimal(10, 2)), 23, 27, 1, CAST(N'2026-12-16T14:35:51.760' AS DateTime), N'295992103', NULL, NULL, CAST(165.00 AS Decimal(10, 2)), 1, N'Kupon YILBASI25 (%25)', NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1072, 231, 1051, N'12', CAST(670.00 AS Decimal(10, 2)), 23, 27, 1, CAST(N'2026-12-16T14:46:46.653' AS DateTime), N'400755717', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1073, 238, 1052, N'11,12', CAST(2880.00 AS Decimal(10, 2)), 34, 21, 0, CAST(N'2026-12-16T16:56:43.360' AS DateTime), N'690384763', CAST(N'2026-12-16T22:30:29.207' AS DateTime), N'Yolcu tarafından çevrimiçi iptal', NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1074, 241, 1053, N'9', CAST(1650.00 AS Decimal(10, 2)), 21, 34, 1, CAST(N'2026-12-16T17:01:35.207' AS DateTime), N'441084842', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1078, 221, 1057, N'21', CAST(1450.00 AS Decimal(10, 2)), 21, 34, 1, CAST(N'2026-12-16T22:25:39.563' AS DateTime), N'567032034', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, N'Gişe')
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1079, 221, 1058, N'30', CAST(1120.00 AS Decimal(10, 2)), 21, 14, 1, CAST(N'2026-12-16T22:26:14.167' AS DateTime), N'525626361', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, N'Gişe')
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1080, 221, 1059, N'35,36', CAST(2900.00 AS Decimal(10, 2)), 21, 34, 1, CAST(N'2026-12-16T22:28:46.107' AS DateTime), N'290435188', NULL, NULL, NULL, NULL, NULL, 25, 0, NULL, N'Online')
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1081, 221, 1060, N'19', CAST(1350.00 AS Decimal(10, 2)), 21, 41, 1, CAST(N'2026-12-16T22:35:16.377' AS DateTime), N'614857389', NULL, NULL, NULL, NULL, NULL, NULL, 0, NULL, N'Gişe')
GO
INSERT [dbo].[Bilet] ([BiletID], [SeferID], [YolcuID], [KoltukNo], [BiletFiyati], [BaslangicSehirID], [VarisSehirID], [BiletDurumu], [AlisTarihi], [PNR], [IptalTarihi], [IptalNedeni], [IndirimTutari], [KuponID], [IndirimAciklama], [AlanKullaniciID], [BindiMi], [BinisZamani], [SatisKanali]) VALUES (1082, 238, 1061, N'24', CAST(1440.00 AS Decimal(10, 2)), 34, 21, 1, CAST(N'2026-12-16T22:37:19.483' AS DateTime), N'712391466', NULL, NULL, NULL, NULL, NULL, 25, 0, NULL, N'Online')
GO
SET IDENTITY_INSERT [dbo].[Bilet] OFF
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (2, 16, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (2, 34, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (4, 1, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (4, 6, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (4, 14, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (4, 21, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (4, 27, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (4, 34, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (4, 41, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (4, 54, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (4, 63, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (4, 68, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (4, 81, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (5, 6, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (5, 14, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (5, 34, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (5, 41, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (5, 54, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (5, 81, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (9, 21, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (9, 23, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (9, 24, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (9, 29, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (9, 52, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (9, 55, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (9, 61, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (9, 62, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (10, 21, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (10, 23, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (10, 44, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (11, 21, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (11, 23, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (11, 44, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (12, 21, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (12, 23, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (12, 44, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (12, 46, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (12, 72, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (13, 21, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (13, 23, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (13, 44, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (13, 46, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (13, 72, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (14, 21, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (14, 23, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (14, 44, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (14, 46, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (14, 72, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (15, 9, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (15, 10, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (15, 16, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (15, 34, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (15, 35, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (15, 41, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (15, 45, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (15, 48, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (16, 9, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (16, 10, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (16, 16, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (16, 34, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (16, 35, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (16, 41, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (16, 45, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (16, 48, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (17, 9, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (17, 10, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (17, 16, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (17, 34, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (17, 35, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (17, 41, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (17, 45, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (17, 48, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 28, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 34, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 37, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 41, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 52, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 54, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 55, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 57, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 61, 12)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 67, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 74, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (18, 81, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 28, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 34, 12)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 37, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 41, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 52, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 54, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 55, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 57, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 61, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 67, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 74, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (19, 81, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 28, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 34, 12)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 37, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 41, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 52, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 54, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 55, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 57, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 61, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 67, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 74, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (20, 81, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (21, 6, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (21, 14, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (21, 34, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (21, 41, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (21, 54, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (21, 81, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (22, 16, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (22, 34, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (22, 41, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (23, 16, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (23, 34, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (23, 41, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (24, 1, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (24, 6, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (24, 14, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (24, 21, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (24, 27, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (24, 34, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (24, 41, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (24, 54, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (24, 63, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (24, 68, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (24, 81, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (25, 21, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (25, 27, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (25, 63, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (25, 72, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (26, 21, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (26, 27, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (26, 63, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (26, 72, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (27, 6, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (27, 14, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (27, 21, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (27, 23, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (27, 34, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (27, 38, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (27, 40, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (27, 41, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (27, 44, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (27, 54, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (27, 58, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (28, 6, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (28, 14, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (28, 21, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (28, 23, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (28, 34, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (28, 38, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (28, 40, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (28, 41, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (28, 44, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (28, 54, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (28, 58, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (29, 21, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (29, 23, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (29, 27, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (29, 63, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (30, 21, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (30, 23, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (30, 27, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (30, 63, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (31, 2, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (31, 23, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (31, 27, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (31, 44, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (32, 2, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (32, 23, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (32, 27, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (32, 44, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (33, 21, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (33, 23, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (33, 27, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (33, 63, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (34, 21, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (34, 23, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (34, 27, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (34, 63, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (35, 23, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (35, 27, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (35, 44, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (35, 46, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (36, 23, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (36, 27, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (36, 44, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (36, 46, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (37, 6, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (37, 14, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (37, 21, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (37, 23, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (37, 34, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (37, 38, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (37, 40, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (37, 41, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (37, 44, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (37, 54, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (37, 81, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (38, 6, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (38, 14, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (38, 21, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (38, 23, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (38, 34, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (38, 38, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (38, 40, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (38, 41, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (38, 44, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (38, 54, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (38, 81, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 6, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 14, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 21, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 23, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 34, 12)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 41, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 44, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 54, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 58, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 66, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 71, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (39, 81, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 6, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 14, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 21, 12)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 23, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 34, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 41, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 44, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 54, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 58, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 66, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 71, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (40, 81, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 1, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 6, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 14, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 21, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 27, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 34, 13)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 41, 12)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 51, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 54, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 63, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 68, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 80, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (41, 81, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 1, 9)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 6, 6)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 14, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 21, 13)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 27, 11)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 34, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 41, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 51, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 54, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 63, 12)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 68, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 80, 10)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (42, 81, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (43, 16, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (43, 34, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (44, 21, 8)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (44, 23, 7)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (44, 24, 5)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (44, 29, 4)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (44, 52, 2)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (44, 55, 1)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (44, 61, 3)
GO
INSERT [dbo].[GuzergahSehirleri] ([GuzergahID], [SehirID], [SiraNo]) VALUES (44, 62, 6)
GO
SET IDENTITY_INSERT [dbo].[Otobus] ON
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (1, 1, 1, N'34ABC03', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (2, 1, 2, N'34ABC02', 2, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (3, 2, 3, N'06DEF03', 1, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (4, 2, 1, N'06DEF04', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (5, 3, 4, N'35GHF05', 2, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (6, 3, 5, N'35GHI06', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (7, 4, 6, N'16JKL07', 3, 1, 17)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (8, 4, 7, N'16JKL02', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (9, 5, 8, N'42MNO09', 2, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (10, 5, 9, N'42MNO10', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (11, 1, 10, N'34PQR11', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (12, 2, 11, N'06STU12', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (13, 3, 12, N'35VWX13', 2, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (14, 4, 13, N'16YZA14', 3, 1, 19)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (15, 5, 14, N'42BCD15', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (16, 1, 15, N'34EFG16', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (17, 2, 16, N'06HIJ17', 2, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (18, 3, 17, N'35KLM18', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (19, 4, 18, N'16NOP19', 3, 1, 20)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (20, 5, 19, N'42QRS20', 2, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (47, 7, 2, N'42FKR23', 2, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (48, 7, 1, N'23DMR12', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (49, 7, 1, N'23ABC51', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (50, 8, 1, N'33MER33', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (51, 8, 57, N'21 FAT 37', 2, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (52, 11, 58, N'21CFE41', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (53, 6, 59, N'21 KTR 43', 2, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (54, 8, 60, N'43 ACK 21', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (55, 9, 61, N'44 FKE  21', 2, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (56, 9, 62, N'44 DRD 23', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (57, 9, 63, N'44 MLT 44', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (58, 9, 64, N'44 MTY 213', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (59, 9, 65, N'44 FAS 21', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (60, 9, 66, N'44 KAL 441', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (61, 4, 67, N'33 MKE 412', 3, 1, 25)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (62, 4, 68, N'06 DKE 213', 1, 1, 27)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (63, 1, 69, N'34 KTR 21', 3, 1, NULL)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (68, 22, 74, N'65 BV 650', 3, 1, 31)
GO
INSERT [dbo].[Otobus] ([OtobusID], [FirmaID], [ModelID], [Plaka], [OtobusDurumu], [Sil], [SurucuID]) VALUES (69, 4, 75, N'27 AFK 321', 3, 1, NULL)
GO
SET IDENTITY_INSERT [dbo].[Otobus] OFF
GO
SET IDENTITY_INSERT [dbo].[Odeme] ON
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (23, 1, N'Kredi Kartı', CAST(N'2025-07-28T09:30:00.000' AS DateTime), CAST(150.00 AS Decimal(10, 2)), 5, N'Kullanıcı')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (24, 2, N'Elden', CAST(N'2025-07-28T10:00:00.000' AS DateTime), CAST(100.00 AS Decimal(10, 2)), 3, N'Yetkili')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (25, 3, N'Kredi Kartı', CAST(N'2025-07-28T10:15:00.000' AS DateTime), CAST(120.00 AS Decimal(10, 2)), 6, N'Kullanıcı')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (26, 4, N'Elden', CAST(N'2025-07-28T10:30:00.000' AS DateTime), CAST(130.00 AS Decimal(10, 2)), 4, N'Yetkili')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (27, 5, N'Kredi Kartı', CAST(N'2025-07-28T10:45:00.000' AS DateTime), CAST(110.00 AS Decimal(10, 2)), 7, N'Kullanıcı')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (28, 6, N'Elden', CAST(N'2025-07-28T11:00:00.000' AS DateTime), CAST(140.00 AS Decimal(10, 2)), 2, N'Yetkili')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (29, 7, N'Kredi Kartı', CAST(N'2025-07-28T11:15:00.000' AS DateTime), CAST(115.00 AS Decimal(10, 2)), 8, N'Kullanıcı')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (30, 8, N'Elden', CAST(N'2025-07-28T11:30:00.000' AS DateTime), CAST(105.00 AS Decimal(10, 2)), 1, N'Yetkili')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (31, 9, N'Kredi Kartı', CAST(N'2025-07-28T11:45:00.000' AS DateTime), CAST(125.00 AS Decimal(10, 2)), 9, N'Kullanıcı')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (32, 10, N'Elden', CAST(N'2025-07-28T12:00:00.000' AS DateTime), CAST(135.00 AS Decimal(10, 2)), 10, N'Yetkili')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (34, 1078, N'Nakit', CAST(N'2026-12-16T22:25:39.590' AS DateTime), CAST(1450.00 AS Decimal(10, 2)), 29, N'Yazıhane')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (35, 1079, N'Nakit', CAST(N'2026-12-16T22:26:14.170' AS DateTime), CAST(1120.00 AS Decimal(10, 2)), 29, N'Yazıhane')
GO
INSERT [dbo].[Odeme] ([OdemeID], [BiletID], [OdemeTipi], [OdemeTarihi], [OdemeTutari], [OdemeYapanID], [OdemeYapanTip]) VALUES (36, 1081, N'Nakit', CAST(N'2026-12-16T22:35:16.380' AS DateTime), CAST(1350.00 AS Decimal(10, 2)), 29, N'Yazıhane')
GO
SET IDENTITY_INSERT [dbo].[Odeme] OFF
GO
SET IDENTITY_INSERT [dbo].[SeferPlan] ON
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (1, 4, 19, 20, 27, 28, CAST(N'2026-12-21T17:00:00.000' AS DateTime), 1, CAST(N'2026-12-27' AS Date), 1, CAST(N'2026-12-15T23:44:34.980' AS DateTime))
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (2, 4, 62, 20, 27, 28, CAST(N'2026-12-16T08:00:00.000' AS DateTime), 0, CAST(N'2026-12-17' AS Date), 1, CAST(N'2026-12-15T23:44:48.933' AS DateTime))
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (3, 4, 61, 25, 29, 30, CAST(N'2026-12-17T19:00:00.000' AS DateTime), 1, CAST(N'2026-12-23' AS Date), 1, CAST(N'2026-12-16T14:13:20.333' AS DateTime))
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (4, 4, 19, 20, 29, 30, CAST(N'2026-12-17T09:00:00.000' AS DateTime), 0, CAST(N'2026-12-18' AS Date), 1, CAST(N'2026-12-16T14:17:27.950' AS DateTime))
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (5, 1, 1, 4, 31, 32, CAST(N'2026-12-17T10:30:00.000' AS DateTime), 0, CAST(N'2026-12-18' AS Date), 1, CAST(N'2026-12-16T14:17:27.950' AS DateTime))
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (6, 2, 12, NULL, 33, 34, CAST(N'2026-12-17T13:00:00.000' AS DateTime), 0, CAST(N'2026-12-18' AS Date), 1, CAST(N'2026-12-16T14:17:27.950' AS DateTime))
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (7, 7, 48, NULL, 35, 36, CAST(N'2026-12-17T22:00:00.000' AS DateTime), 0, CAST(N'2026-12-18' AS Date), 1, CAST(N'2026-12-16T14:17:27.950' AS DateTime))
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (8, 1, 16, 6, 31, 32, CAST(N'2026-12-16T08:00:00.000' AS DateTime), 0, CAST(N'2026-12-16' AS Date), 1, CAST(N'2026-12-16T14:17:27.950' AS DateTime))
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (9, 2, 3, NULL, 33, 34, CAST(N'2026-12-16T20:00:00.000' AS DateTime), 0, CAST(N'2026-12-16' AS Date), 1, CAST(N'2026-12-16T14:17:27.950' AS DateTime))
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (10, 3, 6, NULL, 37, 38, CAST(N'2026-12-17T17:00:00.000' AS DateTime), 1, CAST(N'2026-12-19' AS Date), 1, CAST(N'2026-12-16T15:02:24.850' AS DateTime))
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (11, 11, 52, NULL, 39, 40, CAST(N'2026-12-17T19:30:00.000' AS DateTime), 1, CAST(N'2026-12-19' AS Date), 1, CAST(N'2026-12-16T15:02:24.853' AS DateTime))
GO
INSERT [dbo].[SeferPlan] ([SeferPlanID], [FirmaID], [OtobusID], [SurucuID], [GuzergahID], [DonusGuzergahID], [IlkKalkis], [DinlenmeGun], [BitisTarihi], [Durum], [OlusturmaTarihi]) VALUES (12, 22, 68, NULL, 41, 42, CAST(N'2026-12-17T15:00:00.000' AS DateTime), 1, CAST(N'2026-12-19' AS Date), 1, CAST(N'2026-12-16T15:02:24.853' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[SeferPlan] OFF
GO
SET IDENTITY_INSERT [dbo].[PersonelHarcama] ON
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (1, 4, N'Otogar Giriş Ücreti', CAST(45.00 AS Decimal(10, 2)), N'Kocaeli otogarı', 0, 2, CAST(N'2025-12-24T16:32:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (2, 4, N'Benzin Alımı', CAST(750.00 AS Decimal(10, 2)), N'150LT', 0, 2, CAST(N'2025-12-02T17:34:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (4, 4, N'Su Alımı', CAST(18.00 AS Decimal(10, 2)), N'İçme Suyu 3 koli', 0, 2, CAST(N'2025-11-17T13:14:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (6, 4, N'Kişisel Çay Kahve', CAST(25.00 AS Decimal(10, 2)), N'Dışarıdan Kahve', 1, 2, CAST(N'2025-12-04T20:10:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (7, 4, N'Otobüs Temizliği Malzemesi', CAST(25.00 AS Decimal(10, 2)), N'Otobüs ihtiyaçları', 0, 2, CAST(N'2025-12-15T13:48:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (8, 4, N'Otogar Giriş Ücreti', CAST(40.00 AS Decimal(10, 2)), N'Ankara Otogarı', 0, 2, CAST(N'2025-11-10T11:00:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (9, 4, N'Kişisel Yemek (Mola)', CAST(95.00 AS Decimal(10, 2)), N'Sapanca Dinlenme Tesisi', 0, 2, CAST(N'2025-11-16T05:38:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (10, 4, N'Otobüs Yağ Değişimi', CAST(300.00 AS Decimal(10, 2)), N'2 Haftalık Yağ Değişimi', 0, 2, CAST(N'2025-11-24T20:31:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (11, 11, N'Esenler Otogar Girişi', CAST(150.00 AS Decimal(10, 2)), N'Otogar Giriş Ücreti', 0, 56, CAST(N'2025-12-10T00:52:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (12, 4, N'Kişisel Şarj Kablosu', CAST(45.00 AS Decimal(10, 2)), N'Sarjım bozuldu', 1, 2, CAST(N'2025-12-21T05:15:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (13, 4, N'Otogar Giriş Ücreti', CAST(55.00 AS Decimal(10, 2)), N'Gaziantep Otogar Girişi', 0, 2, CAST(N'2025-12-22T22:34:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (14, 4, N'İçecek Alımı (Meyve suyu)', CAST(30.00 AS Decimal(10, 2)), N'İkramlık meyve suyu tedariği', 0, 2, CAST(N'2025-12-17T20:57:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (15, 4, N'Otogar Dinlenme Ücreti', CAST(150.00 AS Decimal(10, 2)), N'Otogarda Park Ücreti', 0, 2, CAST(N'2025-11-12T09:53:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (16, 12, N'KocaKaya Dinlenme Tesislerir', CAST(15.00 AS Decimal(10, 2)), N'Lavabo ', 1, 54, CAST(N'2025-12-16T04:04:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (17, 2, N'Esenler Otogar Girişi', CAST(150.00 AS Decimal(10, 2)), N'Otogar Girişi', 0, 2, CAST(N'2025-11-02T00:50:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (18, 11, N'Otogar Giriş Ücreti', CAST(45.00 AS Decimal(10, 2)), N'Esenler Otogar Giriş Ücreti', 0, 56, CAST(N'2025-11-02T21:03:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (19, 11, N'Otogar Giriş Ücreti', CAST(45.00 AS Decimal(10, 2)), N'Esenler', 0, 56, CAST(N'2025-12-25T12:51:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (21, 18, N'Otogar Giriş Ücreti', CAST(35.00 AS Decimal(10, 2)), N'Ankara Aşti Otogar Giriş Ücreti', 0, 56, CAST(N'2025-12-11T15:37:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (22, 18, N'Otobüs İçeçek', CAST(100.00 AS Decimal(10, 2)), N'5x9  1 Litre Cola, 5x9  1 Litre Fanta ', 0, 56, CAST(N'2025-11-17T20:05:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (23, 17, N'Otogar Giriş Ücreti', CAST(45.00 AS Decimal(10, 2)), N'Esenler Otogar Giriş Ücreti', 0, 7, CAST(N'2025-11-07T22:56:55.657' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (24, 19, N'Karaçam  Dinlenme Tesisleri', CAST(40.00 AS Decimal(10, 2)), N'Yemek Molası', 0, 19, CAST(N'2025-12-06T00:00:00.000' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (25, 17, N'Yiyecek Atıştırmalıklar', CAST(150.00 AS Decimal(10, 2)), N'10 Koli Kek', 0, 61, CAST(N'2025-12-27T00:00:00.000' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (26, 20, N'Sarj Aleti', CAST(45.00 AS Decimal(10, 2)), N'Kisisel', 1, NULL, CAST(N'2025-12-25T00:00:00.000' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (27, 20, N'Benzin', CAST(1900.00 AS Decimal(10, 2)), N'80 Litre Benzin   Shell istasyonu', 0, 61, CAST(N'2025-12-26T00:00:00.000' AS DateTime))
GO
INSERT [dbo].[PersonelHarcama] ([HarcamaID], [FirmaPersonelID], [HarcamaTuru], [Tutar], [Aciklama], [HarcamaTipi], [OtobusID], [Tarih]) VALUES (28, 21, N'Hediyelik Eşya', CAST(25.00 AS Decimal(10, 2)), N'Kişisel Eşya', 1, NULL, CAST(N'2025-12-26T00:00:00.000' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[PersonelHarcama] OFF
GO
SET IDENTITY_INSERT [dbo].[Fatura] ON
GO
INSERT [dbo].[Fatura] ([FaturaID], [OdemeID], [FaturaNo], [FaturaTarihi], [ToplamTutar]) VALUES (3, 23, N'FTR-20250728-0001', CAST(N'2025-07-28T09:31:00.000' AS DateTime), CAST(300.00 AS Decimal(10, 2)))
GO
INSERT [dbo].[Fatura] ([FaturaID], [OdemeID], [FaturaNo], [FaturaTarihi], [ToplamTutar]) VALUES (4, 24, N'FTR-20250728-0002', CAST(N'2025-07-28T10:05:00.000' AS DateTime), CAST(120.00 AS Decimal(10, 2)))
GO
INSERT [dbo].[Fatura] ([FaturaID], [OdemeID], [FaturaNo], [FaturaTarihi], [ToplamTutar]) VALUES (5, 25, N'FTR-20250728-0003', CAST(N'2025-07-28T10:20:00.000' AS DateTime), CAST(250.00 AS Decimal(10, 2)))
GO
INSERT [dbo].[Fatura] ([FaturaID], [OdemeID], [FaturaNo], [FaturaTarihi], [ToplamTutar]) VALUES (6, 26, N'FTR-20250728-0004', CAST(N'2025-07-28T10:35:00.000' AS DateTime), CAST(130.00 AS Decimal(10, 2)))
GO
INSERT [dbo].[Fatura] ([FaturaID], [OdemeID], [FaturaNo], [FaturaTarihi], [ToplamTutar]) VALUES (7, 27, N'FTR-20250728-0005', CAST(N'2025-07-28T10:50:00.000' AS DateTime), CAST(220.00 AS Decimal(10, 2)))
GO
INSERT [dbo].[Fatura] ([FaturaID], [OdemeID], [FaturaNo], [FaturaTarihi], [ToplamTutar]) VALUES (8, 28, N'FTR-20250728-0006', CAST(N'2025-07-28T11:00:00.000' AS DateTime), CAST(180.00 AS Decimal(10, 2)))
GO
INSERT [dbo].[Fatura] ([FaturaID], [OdemeID], [FaturaNo], [FaturaTarihi], [ToplamTutar]) VALUES (9, 29, N'FTR-20250728-0007', CAST(N'2025-07-28T11:15:00.000' AS DateTime), CAST(210.00 AS Decimal(10, 2)))
GO
INSERT [dbo].[Fatura] ([FaturaID], [OdemeID], [FaturaNo], [FaturaTarihi], [ToplamTutar]) VALUES (10, 30, N'FTR-20250728-0008', CAST(N'2025-07-28T11:30:00.000' AS DateTime), CAST(140.00 AS Decimal(10, 2)))
GO
INSERT [dbo].[Fatura] ([FaturaID], [OdemeID], [FaturaNo], [FaturaTarihi], [ToplamTutar]) VALUES (11, 31, N'FTR-20250728-0009', CAST(N'2025-07-28T11:45:00.000' AS DateTime), CAST(270.00 AS Decimal(10, 2)))
GO
INSERT [dbo].[Fatura] ([FaturaID], [OdemeID], [FaturaNo], [FaturaTarihi], [ToplamTutar]) VALUES (12, 32, N'FTR-20250728-0010', CAST(N'2025-07-28T12:00:00.000' AS DateTime), CAST(160.00 AS Decimal(10, 2)))
GO
SET IDENTITY_INSERT [dbo].[Fatura] OFF
GO
SET IDENTITY_INSERT [dbo].[Sefer] ON
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (1, 1, 4, 34, 21, CAST(N'18:00:00' AS Time), CAST(N'2025-08-01' AS Date), 14, 1, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (2, 1, 4, 34, 21, CAST(N'18:00:00' AS Time), CAST(N'2025-08-03' AS Date), 14, 1, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (3, 1, 4, 34, 21, CAST(N'18:00:00' AS Time), CAST(N'2025-08-05' AS Date), 14, 1, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (4, 1, 4, 34, 21, CAST(N'18:00:00' AS Time), CAST(N'2025-08-07' AS Date), 14, 1, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (5, 1, 4, 34, 21, CAST(N'18:00:00' AS Time), CAST(N'2025-08-09' AS Date), 14, 1, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (6, 1, 8, 21, 34, CAST(N'18:00:00' AS Time), CAST(N'2025-08-02' AS Date), 14, 1, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (7, 1, 8, 21, 34, CAST(N'18:00:00' AS Time), CAST(N'2025-08-04' AS Date), 14, 1, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (8, 1, 8, 21, 34, CAST(N'18:00:00' AS Time), CAST(N'2025-08-06' AS Date), 14, 1, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (9, 1, 8, 21, 34, CAST(N'18:00:00' AS Time), CAST(N'2025-08-08' AS Date), 14, 1, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (10, 1, 8, 21, 34, CAST(N'18:00:00' AS Time), CAST(N'2025-08-10' AS Date), 14, 1, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (14, 18, 9, 21, 55, CAST(N'17:00:00' AS Time), CAST(N'2025-08-05' AS Date), 2, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (15, 18, 9, 55, 21, CAST(N'17:00:00' AS Time), CAST(N'2025-08-07' AS Date), 2, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (16, 18, 9, 21, 55, CAST(N'17:00:00' AS Time), CAST(N'2025-08-09' AS Date), 2, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (17, 18, 9, 55, 21, CAST(N'17:00:00' AS Time), CAST(N'2025-08-11' AS Date), 2, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (18, 18, 9, 21, 55, CAST(N'17:00:00' AS Time), CAST(N'2025-08-13' AS Date), 2, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (19, 18, 9, 55, 21, CAST(N'17:00:00' AS Time), CAST(N'2025-08-15' AS Date), 2, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (20, 18, 9, 21, 55, CAST(N'17:00:00' AS Time), CAST(N'2025-08-17' AS Date), 2, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (21, 18, 9, 55, 21, CAST(N'17:00:00' AS Time), CAST(N'2025-08-19' AS Date), 2, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (22, 7, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-05' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (23, 7, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-06' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (24, 7, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-07' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (25, 7, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-08' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (26, 7, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-09' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (27, 7, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-10' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (28, 7, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-11' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (29, 7, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-12' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (30, 7, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-13' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (31, 7, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-14' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (32, 7, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-15' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (33, 7, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-16' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (34, 7, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-17' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (35, 7, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-18' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (36, 7, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-19' AS Date), 1, 2, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (37, 4, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-07' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (38, 4, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-09' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (39, 4, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-11' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (40, 4, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-13' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (41, 4, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-15' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (42, 4, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-17' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (43, 4, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-19' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (44, 4, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-21' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (45, 4, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-23' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (46, 4, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-25' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (47, 4, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-27' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (48, 4, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-08-29' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (49, 4, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-08-31' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (50, 4, 9, 21, 55, CAST(N'13:00:00' AS Time), CAST(N'2025-09-02' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (51, 4, 9, 55, 21, CAST(N'13:00:00' AS Time), CAST(N'2025-09-04' AS Date), 2, 4, 1, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (52, 12, 9, 55, 21, CAST(N'12:00:00' AS Time), CAST(N'2025-08-09' AS Date), 2, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (53, 12, 9, 21, 55, CAST(N'12:00:00' AS Time), CAST(N'2025-08-11' AS Date), 2, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (54, 12, 9, 55, 21, CAST(N'12:00:00' AS Time), CAST(N'2025-08-13' AS Date), 2, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (55, 12, 9, 21, 55, CAST(N'12:00:00' AS Time), CAST(N'2025-08-15' AS Date), 2, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (56, 12, 9, 55, 21, CAST(N'12:00:00' AS Time), CAST(N'2025-08-17' AS Date), 2, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (57, 12, 9, 21, 55, CAST(N'12:00:00' AS Time), CAST(N'2025-08-19' AS Date), 2, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (58, 12, 9, 55, 21, CAST(N'12:00:00' AS Time), CAST(N'2025-08-21' AS Date), 2, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (59, 12, 9, 21, 55, CAST(N'12:00:00' AS Time), CAST(N'2025-08-23' AS Date), 2, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (60, 3, 9, 21, 55, CAST(N'19:00:00' AS Time), CAST(N'2025-08-11' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (61, 3, 9, 55, 21, CAST(N'19:00:00' AS Time), CAST(N'2025-08-12' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (62, 3, 9, 21, 55, CAST(N'19:00:00' AS Time), CAST(N'2025-08-13' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (63, 3, 9, 55, 21, CAST(N'19:00:00' AS Time), CAST(N'2025-08-14' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (64, 3, 9, 21, 55, CAST(N'19:00:00' AS Time), CAST(N'2025-08-15' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (65, 3, 9, 55, 21, CAST(N'19:00:00' AS Time), CAST(N'2025-08-16' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (66, 3, 9, 21, 55, CAST(N'19:00:00' AS Time), CAST(N'2025-08-17' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (67, 3, 9, 55, 21, CAST(N'19:00:00' AS Time), CAST(N'2025-08-18' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (68, 3, 9, 21, 55, CAST(N'19:00:00' AS Time), CAST(N'2025-08-19' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (69, 3, 9, 55, 21, CAST(N'19:00:00' AS Time), CAST(N'2025-08-20' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (70, 3, 9, 21, 55, CAST(N'19:00:00' AS Time), CAST(N'2025-08-21' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (71, 3, 9, 55, 21, CAST(N'19:00:00' AS Time), CAST(N'2025-08-22' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (72, 3, 9, 21, 55, CAST(N'19:00:00' AS Time), CAST(N'2025-08-23' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (73, 3, 9, 55, 21, CAST(N'19:00:00' AS Time), CAST(N'2025-08-24' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (74, 3, 9, 21, 55, CAST(N'19:00:00' AS Time), CAST(N'2025-08-25' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (75, 3, 9, 55, 21, CAST(N'19:00:00' AS Time), CAST(N'2025-08-26' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (76, 3, 9, 21, 55, CAST(N'19:00:00' AS Time), CAST(N'2025-08-27' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (77, 3, 9, 55, 21, CAST(N'19:00:00' AS Time), CAST(N'2025-08-28' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (78, 3, 9, 21, 55, CAST(N'19:00:00' AS Time), CAST(N'2025-08-29' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (79, 3, 9, 55, 21, CAST(N'19:00:00' AS Time), CAST(N'2025-08-30' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (80, 3, 9, 21, 55, CAST(N'19:00:00' AS Time), CAST(N'2025-08-31' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (81, 3, 9, 55, 21, CAST(N'19:00:00' AS Time), CAST(N'2025-09-01' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (82, 19, 9, 55, 21, CAST(N'17:00:00' AS Time), CAST(N'2025-08-20' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (83, 19, 9, 21, 55, CAST(N'17:00:00' AS Time), CAST(N'2025-08-22' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (84, 19, 9, 55, 21, CAST(N'17:00:00' AS Time), CAST(N'2025-08-24' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (85, 19, 9, 21, 55, CAST(N'17:00:00' AS Time), CAST(N'2025-08-26' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (86, 19, 9, 55, 21, CAST(N'17:00:00' AS Time), CAST(N'2025-08-28' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (87, 19, 9, 21, 55, CAST(N'17:00:00' AS Time), CAST(N'2025-08-30' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (88, 19, 9, 55, 21, CAST(N'17:00:00' AS Time), CAST(N'2025-09-01' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (89, 19, 9, 21, 55, CAST(N'17:00:00' AS Time), CAST(N'2025-09-03' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (90, 19, 9, 55, 21, CAST(N'17:00:00' AS Time), CAST(N'2025-09-05' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (91, 19, 9, 21, 55, CAST(N'17:00:00' AS Time), CAST(N'2025-09-07' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (92, 19, 9, 55, 21, CAST(N'17:00:00' AS Time), CAST(N'2025-09-09' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (93, 19, 9, 21, 55, CAST(N'17:00:00' AS Time), CAST(N'2025-09-11' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (95, 19, 9, 21, 55, CAST(N'17:00:00' AS Time), CAST(N'2025-09-15' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (96, 19, 9, 55, 21, CAST(N'17:00:00' AS Time), CAST(N'2025-09-17' AS Date), 2, 4, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (97, 12, 9, 21, 55, CAST(N'23:00:00' AS Time), CAST(N'2025-09-07' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (98, 12, 9, 55, 21, CAST(N'23:00:00' AS Time), CAST(N'2025-09-09' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (99, 12, 9, 21, 55, CAST(N'23:00:00' AS Time), CAST(N'2025-09-11' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (100, 12, 9, 55, 21, CAST(N'23:00:00' AS Time), CAST(N'2025-09-13' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (101, 12, 9, 21, 55, CAST(N'23:00:00' AS Time), CAST(N'2025-09-15' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (102, 12, 9, 55, 21, CAST(N'23:00:00' AS Time), CAST(N'2025-09-17' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (103, 12, 9, 21, 55, CAST(N'23:00:00' AS Time), CAST(N'2025-09-19' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (104, 12, 9, 55, 21, CAST(N'23:00:00' AS Time), CAST(N'2025-09-21' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (105, 12, 9, 21, 55, CAST(N'23:00:00' AS Time), CAST(N'2025-09-23' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (106, 12, 9, 55, 21, CAST(N'23:00:00' AS Time), CAST(N'2025-09-25' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (107, 12, 9, 21, 55, CAST(N'23:00:00' AS Time), CAST(N'2025-09-27' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (108, 14, 9, 55, 21, CAST(N'18:00:00' AS Time), CAST(N'2025-12-23' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (109, 14, 9, 21, 55, CAST(N'18:00:00' AS Time), CAST(N'2025-12-25' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (110, 14, 9, 55, 21, CAST(N'18:00:00' AS Time), CAST(N'2025-12-27' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (111, 14, 9, 21, 55, CAST(N'18:00:00' AS Time), CAST(N'2025-12-29' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (112, 14, 9, 55, 21, CAST(N'18:00:00' AS Time), CAST(N'2025-12-31' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (113, 14, 9, 21, 55, CAST(N'18:00:00' AS Time), CAST(N'2026-01-02' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (114, 14, 9, 55, 21, CAST(N'18:00:00' AS Time), CAST(N'2026-01-04' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (115, 14, 9, 21, 55, CAST(N'18:00:00' AS Time), CAST(N'2026-01-06' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (116, 14, 9, 55, 21, CAST(N'18:00:00' AS Time), CAST(N'2026-01-08' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (117, 14, 9, 21, 55, CAST(N'18:00:00' AS Time), CAST(N'2026-01-10' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (118, 14, 9, 55, 21, CAST(N'18:00:00' AS Time), CAST(N'2026-01-12' AS Date), 2, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (119, 7, 10, 21, 44, CAST(N'20:00:00' AS Time), CAST(N'2025-12-27' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (120, 7, 10, 44, 21, CAST(N'20:00:00' AS Time), CAST(N'2025-12-28' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (121, 7, 10, 21, 44, CAST(N'20:00:00' AS Time), CAST(N'2025-12-29' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (122, 7, 10, 44, 21, CAST(N'20:00:00' AS Time), CAST(N'2025-12-30' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (123, 7, 10, 21, 44, CAST(N'20:00:00' AS Time), CAST(N'2025-12-31' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (124, 7, 10, 44, 21, CAST(N'20:00:00' AS Time), CAST(N'2026-01-01' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (125, 7, 10, 21, 44, CAST(N'20:00:00' AS Time), CAST(N'2026-01-02' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (126, 7, 10, 44, 21, CAST(N'20:00:00' AS Time), CAST(N'2026-01-03' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (127, 7, 10, 21, 44, CAST(N'20:00:00' AS Time), CAST(N'2026-01-04' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (128, 7, 10, 44, 21, CAST(N'20:00:00' AS Time), CAST(N'2026-01-05' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (129, 7, 10, 21, 44, CAST(N'20:00:00' AS Time), CAST(N'2026-01-06' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (130, 7, 10, 44, 21, CAST(N'20:00:00' AS Time), CAST(N'2026-01-07' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (131, 7, 10, 21, 44, CAST(N'20:00:00' AS Time), CAST(N'2026-01-08' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (132, 7, 10, 44, 21, CAST(N'20:00:00' AS Time), CAST(N'2026-01-09' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (133, 7, 10, 21, 44, CAST(N'20:00:00' AS Time), CAST(N'2026-01-10' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (134, 7, 10, 44, 21, CAST(N'20:00:00' AS Time), CAST(N'2026-01-11' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (135, 7, 10, 21, 44, CAST(N'20:00:00' AS Time), CAST(N'2026-01-12' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (136, 7, 10, 44, 21, CAST(N'20:00:00' AS Time), CAST(N'2026-01-13' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (137, 7, 10, 21, 44, CAST(N'20:00:00' AS Time), CAST(N'2026-01-14' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (138, 7, 10, 44, 21, CAST(N'20:00:00' AS Time), CAST(N'2026-01-15' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (139, 7, 10, 21, 44, CAST(N'20:00:00' AS Time), CAST(N'2026-01-16' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (140, 7, 10, 44, 21, CAST(N'20:00:00' AS Time), CAST(N'2026-01-17' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (141, 16, 12, 46, 72, CAST(N'17:00:00' AS Time), CAST(N'2025-12-25' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (142, 16, 14, 72, 46, CAST(N'17:00:00' AS Time), CAST(N'2025-12-26' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (143, 16, 12, 46, 72, CAST(N'17:00:00' AS Time), CAST(N'2025-12-27' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (144, 16, 14, 72, 46, CAST(N'17:00:00' AS Time), CAST(N'2025-12-28' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (145, 16, 12, 46, 72, CAST(N'17:00:00' AS Time), CAST(N'2025-12-29' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (146, 16, 14, 72, 46, CAST(N'17:00:00' AS Time), CAST(N'2025-12-30' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (147, 16, 12, 46, 72, CAST(N'17:00:00' AS Time), CAST(N'2025-12-31' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (148, 16, 14, 72, 46, CAST(N'17:00:00' AS Time), CAST(N'2026-01-01' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (149, 16, 12, 46, 72, CAST(N'17:00:00' AS Time), CAST(N'2026-01-02' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (150, 16, 14, 72, 46, CAST(N'17:00:00' AS Time), CAST(N'2026-01-03' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (151, 16, 12, 46, 72, CAST(N'17:00:00' AS Time), CAST(N'2026-01-04' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (152, 16, 14, 72, 46, CAST(N'17:00:00' AS Time), CAST(N'2026-01-05' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (153, 16, 12, 46, 72, CAST(N'17:00:00' AS Time), CAST(N'2026-01-06' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (154, 16, 14, 72, 46, CAST(N'17:00:00' AS Time), CAST(N'2026-01-07' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (155, 16, 12, 46, 72, CAST(N'17:00:00' AS Time), CAST(N'2026-01-08' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (156, 19, 15, 34, 48, CAST(N'14:00:00' AS Time), CAST(N'2025-12-25' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (157, 19, 17, 48, 34, CAST(N'14:00:00' AS Time), CAST(N'2025-12-26' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (158, 19, 15, 34, 48, CAST(N'14:00:00' AS Time), CAST(N'2025-12-27' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (159, 19, 17, 48, 34, CAST(N'14:00:00' AS Time), CAST(N'2025-12-28' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (160, 19, 15, 34, 48, CAST(N'14:00:00' AS Time), CAST(N'2025-12-29' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (161, 19, 17, 48, 34, CAST(N'14:00:00' AS Time), CAST(N'2025-12-30' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (162, 19, 15, 34, 48, CAST(N'14:00:00' AS Time), CAST(N'2025-12-31' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (163, 19, 17, 48, 34, CAST(N'14:00:00' AS Time), CAST(N'2026-01-01' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (164, 19, 15, 34, 48, CAST(N'14:00:00' AS Time), CAST(N'2026-01-02' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (165, 19, 17, 48, 34, CAST(N'14:00:00' AS Time), CAST(N'2026-01-03' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (166, 19, 15, 34, 48, CAST(N'14:00:00' AS Time), CAST(N'2026-01-04' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (167, 19, 17, 48, 34, CAST(N'14:00:00' AS Time), CAST(N'2026-01-05' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (168, 19, 15, 34, 48, CAST(N'14:00:00' AS Time), CAST(N'2026-01-06' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (169, 19, 17, 48, 34, CAST(N'14:00:00' AS Time), CAST(N'2026-01-07' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (170, 19, 15, 34, 48, CAST(N'14:00:00' AS Time), CAST(N'2026-01-08' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (171, 63, 18, 34, 61, CAST(N'10:00:00' AS Time), CAST(N'2025-12-27' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (172, 63, 20, 61, 34, CAST(N'10:00:00' AS Time), CAST(N'2025-12-28' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (173, 63, 18, 34, 61, CAST(N'10:00:00' AS Time), CAST(N'2025-12-29' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (174, 63, 20, 61, 34, CAST(N'10:00:00' AS Time), CAST(N'2025-12-30' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (175, 63, 18, 34, 61, CAST(N'10:00:00' AS Time), CAST(N'2025-12-31' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (176, 63, 20, 61, 34, CAST(N'10:00:00' AS Time), CAST(N'2026-01-01' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (177, 63, 18, 34, 61, CAST(N'10:00:00' AS Time), CAST(N'2026-01-02' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (178, 63, 20, 61, 34, CAST(N'10:00:00' AS Time), CAST(N'2026-01-03' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (179, 63, 18, 34, 61, CAST(N'10:00:00' AS Time), CAST(N'2026-01-04' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (180, 63, 20, 61, 34, CAST(N'10:00:00' AS Time), CAST(N'2026-01-05' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (181, 63, 18, 34, 61, CAST(N'10:00:00' AS Time), CAST(N'2026-01-06' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (182, 63, 20, 61, 34, CAST(N'10:00:00' AS Time), CAST(N'2026-01-07' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (183, 63, 18, 34, 61, CAST(N'10:00:00' AS Time), CAST(N'2026-01-08' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (184, 63, 20, 61, 34, CAST(N'10:00:00' AS Time), CAST(N'2026-01-09' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (185, 63, 18, 34, 61, CAST(N'10:00:00' AS Time), CAST(N'2026-01-10' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (186, 63, 20, 61, 34, CAST(N'10:00:00' AS Time), CAST(N'2026-01-11' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (187, 63, 18, 34, 61, CAST(N'10:00:00' AS Time), CAST(N'2026-01-12' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (188, 63, 20, 61, 34, CAST(N'10:00:00' AS Time), CAST(N'2026-01-13' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (189, 63, 18, 34, 61, CAST(N'10:00:00' AS Time), CAST(N'2026-01-14' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (190, 63, 20, 61, 34, CAST(N'10:00:00' AS Time), CAST(N'2026-01-15' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (191, 63, 18, 34, 61, CAST(N'10:00:00' AS Time), CAST(N'2026-01-16' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (192, 63, 20, 61, 34, CAST(N'10:00:00' AS Time), CAST(N'2026-01-17' AS Date), 1, 3, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (193, 61, 25, 72, 27, CAST(N'14:00:00' AS Time), CAST(N'2025-12-27' AS Date), 1, 1, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (194, 61, 26, 27, 72, CAST(N'14:00:00' AS Time), CAST(N'2025-12-28' AS Date), 1, 1, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (195, 61, 25, 72, 27, CAST(N'14:00:00' AS Time), CAST(N'2025-12-29' AS Date), 1, 1, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (196, 61, 26, 27, 72, CAST(N'14:00:00' AS Time), CAST(N'2025-12-30' AS Date), 1, 1, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (197, 61, 25, 72, 27, CAST(N'14:00:00' AS Time), CAST(N'2025-12-31' AS Date), 1, 1, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (198, 61, 26, 27, 72, CAST(N'14:00:00' AS Time), CAST(N'2026-01-01' AS Date), 1, 1, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (199, 61, 25, 72, 27, CAST(N'14:00:00' AS Time), CAST(N'2026-01-02' AS Date), 1, 1, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (200, 61, 26, 27, 72, CAST(N'14:00:00' AS Time), CAST(N'2026-01-03' AS Date), 1, 1, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (201, 58, 18, 34, 61, CAST(N'11:00:00' AS Time), CAST(N'2025-12-28' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (202, 58, 20, 61, 34, CAST(N'11:00:00' AS Time), CAST(N'2025-12-29' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (203, 58, 18, 34, 61, CAST(N'11:00:00' AS Time), CAST(N'2025-12-30' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (204, 58, 20, 61, 34, CAST(N'11:00:00' AS Time), CAST(N'2025-12-31' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (205, 58, 18, 34, 61, CAST(N'11:00:00' AS Time), CAST(N'2026-01-01' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (206, 58, 20, 61, 34, CAST(N'11:00:00' AS Time), CAST(N'2026-01-02' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (207, 58, 18, 34, 61, CAST(N'11:00:00' AS Time), CAST(N'2026-01-03' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (208, 58, 20, 61, 34, CAST(N'11:00:00' AS Time), CAST(N'2026-01-04' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (209, 58, 18, 34, 61, CAST(N'11:00:00' AS Time), CAST(N'2026-01-05' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (210, 58, 20, 61, 34, CAST(N'11:00:00' AS Time), CAST(N'2026-01-06' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (211, 58, 18, 34, 61, CAST(N'11:00:00' AS Time), CAST(N'2026-01-07' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (212, 58, 20, 61, 34, CAST(N'11:00:00' AS Time), CAST(N'2026-01-08' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (213, 58, 18, 34, 61, CAST(N'11:00:00' AS Time), CAST(N'2026-01-09' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (214, 58, 20, 61, 34, CAST(N'11:00:00' AS Time), CAST(N'2026-01-10' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (215, 58, 18, 34, 61, CAST(N'11:00:00' AS Time), CAST(N'2026-01-11' AS Date), 1, 2, 0, NULL, 3, NULL, 0, NULL, NULL)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (216, 62, 27, 34, 21, CAST(N'17:00:00' AS Time), CAST(N'2026-12-21' AS Date), 1, 7, 1, 19, 1, CAST(N'2026-12-22T14:00:00.000' AS DateTime), 0, NULL, 1)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (217, 19, 28, 21, 34, CAST(N'17:00:00' AS Time), CAST(N'2026-12-23' AS Date), 1, 7, 1, 20, 2, CAST(N'2026-12-24T14:00:00.000' AS DateTime), 0, N'Otobüs arızası (test)', 1)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (218, 7, 27, 34, 21, CAST(N'17:00:00' AS Time), CAST(N'2026-12-25' AS Date), 1, 7, 1, 20, 1, CAST(N'2026-12-26T14:00:00.000' AS DateTime), 0, NULL, 1)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (219, 7, 28, 21, 34, CAST(N'17:00:00' AS Time), CAST(N'2026-12-27' AS Date), 1, 7, 1, 19, 1, CAST(N'2026-12-28T14:00:00.000' AS DateTime), 0, NULL, 1)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (220, 62, 27, 34, 21, CAST(N'08:00:00' AS Time), CAST(N'2026-12-16' AS Date), 0, 2, 1, 20, 1, CAST(N'2026-12-17T07:30:00.000' AS DateTime), 150, NULL, 2)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (221, 62, 28, 21, 34, CAST(N'08:00:00' AS Time), CAST(N'2026-12-17' AS Date), 0, 2, 1, 20, 1, CAST(N'2026-12-18T05:00:00.000' AS DateTime), 0, NULL, 2)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (223, 61, 29, 23, 27, CAST(N'19:00:00' AS Time), CAST(N'2026-12-17' AS Date), 1, 7, 1, 25, 1, CAST(N'2026-12-18T02:00:00.000' AS DateTime), 0, NULL, 3)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (224, 61, 30, 27, 23, CAST(N'19:00:00' AS Time), CAST(N'2026-12-19' AS Date), 1, 7, 1, 25, 1, CAST(N'2026-12-20T02:00:00.000' AS DateTime), 0, NULL, 3)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (225, 61, 29, 23, 27, CAST(N'19:00:00' AS Time), CAST(N'2026-12-21' AS Date), 1, 7, 1, 25, 1, CAST(N'2026-12-22T02:00:00.000' AS DateTime), 0, NULL, 3)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (226, 61, 30, 27, 23, CAST(N'19:00:00' AS Time), CAST(N'2026-12-23' AS Date), 1, 7, 1, 25, 1, CAST(N'2026-12-24T02:00:00.000' AS DateTime), 0, NULL, 3)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (227, 19, 29, 23, 27, CAST(N'09:00:00' AS Time), CAST(N'2026-12-17' AS Date), 0, 2, 1, 20, 1, CAST(N'2026-12-17T16:00:00.000' AS DateTime), 0, NULL, 4)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (228, 19, 30, 27, 23, CAST(N'09:00:00' AS Time), CAST(N'2026-12-18' AS Date), 0, 2, 1, 20, 1, CAST(N'2026-12-18T16:00:00.000' AS DateTime), 0, NULL, 4)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (229, 1, 31, 23, 27, CAST(N'10:30:00' AS Time), CAST(N'2026-12-17' AS Date), 0, 2, 1, 4, 1, CAST(N'2026-12-17T17:00:00.000' AS DateTime), 0, NULL, 5)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (230, 1, 32, 27, 23, CAST(N'10:30:00' AS Time), CAST(N'2026-12-18' AS Date), 0, 2, 1, 4, 1, CAST(N'2026-12-18T17:00:00.000' AS DateTime), 0, NULL, 5)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (231, 12, 33, 23, 27, CAST(N'13:00:00' AS Time), CAST(N'2026-12-17' AS Date), 0, 2, 1, 30, 1, CAST(N'2026-12-17T20:30:00.000' AS DateTime), 0, NULL, 6)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (232, 12, 34, 27, 23, CAST(N'13:00:00' AS Time), CAST(N'2026-12-18' AS Date), 0, 2, 1, 30, 1, CAST(N'2026-12-18T20:30:00.000' AS DateTime), 0, NULL, 6)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (233, 48, 35, 23, 27, CAST(N'22:00:00' AS Time), CAST(N'2026-12-17' AS Date), 0, 2, 1, NULL, 1, CAST(N'2026-12-18T04:00:00.000' AS DateTime), 0, NULL, 7)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (234, 48, 36, 27, 23, CAST(N'22:00:00' AS Time), CAST(N'2026-12-18' AS Date), 0, 2, 1, NULL, 1, CAST(N'2026-12-19T04:00:00.000' AS DateTime), 0, NULL, 7)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (235, 16, 31, 23, 27, CAST(N'08:00:00' AS Time), CAST(N'2026-12-16' AS Date), 0, 1, 1, 6, 3, CAST(N'2026-12-16T14:30:00.000' AS DateTime), 0, NULL, 8)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (236, 3, 33, 23, 27, CAST(N'20:00:00' AS Time), CAST(N'2026-12-16' AS Date), 0, 1, 1, 30, 1, CAST(N'2026-12-17T03:30:00.000' AS DateTime), 0, NULL, 9)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (237, 6, 37, 21, 34, CAST(N'17:00:00' AS Time), CAST(N'2026-12-17' AS Date), 1, 3, 1, NULL, 1, CAST(N'2026-12-18T12:30:00.000' AS DateTime), 0, NULL, 10)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (238, 6, 38, 34, 21, CAST(N'17:00:00' AS Time), CAST(N'2026-12-19' AS Date), 1, 3, 1, NULL, 1, CAST(N'2026-12-20T12:30:00.000' AS DateTime), 0, NULL, 10)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (239, 52, 39, 21, 34, CAST(N'19:30:00' AS Time), CAST(N'2026-12-17' AS Date), 1, 3, 1, NULL, 1, CAST(N'2026-12-18T15:30:00.000' AS DateTime), 0, NULL, 11)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (240, 52, 40, 34, 21, CAST(N'19:30:00' AS Time), CAST(N'2026-12-19' AS Date), 1, 3, 1, NULL, 1, CAST(N'2026-12-20T15:30:00.000' AS DateTime), 0, NULL, 11)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (241, 68, 41, 21, 34, CAST(N'15:00:00' AS Time), CAST(N'2026-12-17' AS Date), 1, 3, 1, 31, 1, CAST(N'2026-12-18T12:30:00.000' AS DateTime), 0, NULL, 12)
GO
INSERT [dbo].[Sefer] ([SeferID], [OtobusID], [GuzergahID], [KalkisYeriID], [VarisYeriID], [KalkisZamani], [BaslangicTarihi], [PeriyotGun], [PeriyotSuresi], [SeferOlusturulduMu], [SurucuID], [Durum], [VarisZamani], [GecikmeDakika], [IptalNedeni], [SeferPlanID]) VALUES (242, 68, 42, 34, 21, CAST(N'15:00:00' AS Time), CAST(N'2026-12-19' AS Date), 1, 3, 1, 31, 1, CAST(N'2026-12-20T12:30:00.000' AS DateTime), 0, NULL, 12)
GO
SET IDENTITY_INSERT [dbo].[Sefer] OFF
GO
SET IDENTITY_INSERT [dbo].[FaturaDetay] ON
GO
INSERT [dbo].[FaturaDetay] ([FaturaDetayID], [FaturaID], [BiletID]) VALUES (4, 3, 1)
GO
INSERT [dbo].[FaturaDetay] ([FaturaDetayID], [FaturaID], [BiletID]) VALUES (5, 4, 2)
GO
INSERT [dbo].[FaturaDetay] ([FaturaDetayID], [FaturaID], [BiletID]) VALUES (6, 5, 3)
GO
INSERT [dbo].[FaturaDetay] ([FaturaDetayID], [FaturaID], [BiletID]) VALUES (7, 6, 4)
GO
INSERT [dbo].[FaturaDetay] ([FaturaDetayID], [FaturaID], [BiletID]) VALUES (8, 7, 5)
GO
INSERT [dbo].[FaturaDetay] ([FaturaDetayID], [FaturaID], [BiletID]) VALUES (9, 8, 6)
GO
INSERT [dbo].[FaturaDetay] ([FaturaDetayID], [FaturaID], [BiletID]) VALUES (10, 9, 7)
GO
INSERT [dbo].[FaturaDetay] ([FaturaDetayID], [FaturaID], [BiletID]) VALUES (11, 10, 8)
GO
INSERT [dbo].[FaturaDetay] ([FaturaDetayID], [FaturaID], [BiletID]) VALUES (12, 11, 9)
GO
INSERT [dbo].[FaturaDetay] ([FaturaDetayID], [FaturaID], [BiletID]) VALUES (13, 11, 10)
GO
SET IDENTITY_INSERT [dbo].[FaturaDetay] OFF
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[IndirimKuponu] ADD  CONSTRAINT [UX_IndirimKuponu_FirmaKod] UNIQUE NONCLUSTERED 
(
	[FirmaID] ASC,
	[Kod] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
CREATE UNIQUE NONCLUSTERED INDEX [IX_SifreSifirlama_Token] ON [dbo].[SifreSifirlama]
(
	[TokenHash] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_Bilet_AlanKullanici] ON [dbo].[Bilet]
(
	[AlanKullaniciID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Otobus_SurucuID] ON [dbo].[Otobus]
(
	[SurucuID] ASC
)
WHERE ([SurucuID] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[Fatura] ADD UNIQUE NONCLUSTERED 
(
	[FaturaNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Fatura] ADD UNIQUE NONCLUSTERED 
(
	[OdemeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Kullanici] ADD  CONSTRAINT [DF_Kullanici_Sil]  DEFAULT ((1)) FOR [Sil]
GO
ALTER TABLE [dbo].[Guzergah] ADD  CONSTRAINT [DF_Guzergah_MesafeKm]  DEFAULT ((0)) FOR [MesafeKm]
GO
ALTER TABLE [dbo].[Guzergah] ADD  CONSTRAINT [DF_Guzergah_SureSaat]  DEFAULT ((0)) FOR [SureSaat]
GO
ALTER TABLE [dbo].[Guzergah] ADD  CONSTRAINT [DF_Guzergah_AktifMi]  DEFAULT ((1)) FOR [AktifMi]
GO
ALTER TABLE [dbo].[IndirimKuponu] ADD  CONSTRAINT [DF_IndirimKuponu_Kullanim]  DEFAULT ((0)) FOR [KullanimSayisi]
GO
ALTER TABLE [dbo].[IndirimKuponu] ADD  CONSTRAINT [DF_IndirimKuponu_Aktif]  DEFAULT ((1)) FOR [AktifMi]
GO
ALTER TABLE [dbo].[IndirimKuponu] ADD  CONSTRAINT [DF_IndirimKuponu_Olusturma]  DEFAULT (getdate()) FOR [OlusturmaTarihi]
GO
ALTER TABLE [dbo].[SifreSifirlama] ADD  DEFAULT (getdate()) FOR [OlusturmaTarihi]
GO
ALTER TABLE [dbo].[SifreSifirlama] ADD  DEFAULT ((0)) FOR [KullanildiMi]
GO
ALTER TABLE [dbo].[SadakatKurali] ADD  CONSTRAINT [DF_SadakatKurali_Aktif]  DEFAULT ((1)) FOR [AktifMi]
GO
ALTER TABLE [dbo].[SadakatKurali] ADD  CONSTRAINT [DF_SadakatKurali_Olusturma]  DEFAULT (getdate()) FOR [OlusturmaTarihi]
GO
ALTER TABLE [dbo].[Bilet] ADD  CONSTRAINT [DF__Bilet__BiletDuru__68487DD7]  DEFAULT ('Aktif') FOR [BiletDurumu]
GO
ALTER TABLE [dbo].[Bilet] ADD  CONSTRAINT [DF__Bilet__AlisTarih__693CA210]  DEFAULT (getdate()) FOR [AlisTarihi]
GO
ALTER TABLE [dbo].[Bilet] ADD  CONSTRAINT [DF_Bilet_BindiMi]  DEFAULT ((0)) FOR [BindiMi]
GO
ALTER TABLE [dbo].[SeferPlan] ADD  CONSTRAINT [DF_SeferPlan_Durum]  DEFAULT ((1)) FOR [Durum]
GO
ALTER TABLE [dbo].[SeferPlan] ADD  CONSTRAINT [DF_SeferPlan_Olusturma]  DEFAULT (getdate()) FOR [OlusturmaTarihi]
GO
ALTER TABLE [dbo].[PersonelHarcama] ADD  CONSTRAINT [DF_PersonelHarcama_Tarih]  DEFAULT (getdate()) FOR [Tarih]
GO
ALTER TABLE [dbo].[Fatura] ADD  DEFAULT (getdate()) FOR [FaturaTarihi]
GO
ALTER TABLE [dbo].[Sefer] ADD  CONSTRAINT [DF_Sefer_Durum]  DEFAULT ((1)) FOR [Durum]
GO
ALTER TABLE [dbo].[Sefer] ADD  CONSTRAINT [DF_Sefer_Gecikme]  DEFAULT ((0)) FOR [GecikmeDakika]
GO
ALTER TABLE [dbo].[Guzergah]  WITH CHECK ADD  CONSTRAINT [FK_Guzergah_Firma] FOREIGN KEY([FirmaID])
REFERENCES [dbo].[Firma] ([FirmaID])
GO
ALTER TABLE [dbo].[Guzergah] CHECK CONSTRAINT [FK_Guzergah_Firma]
GO
ALTER TABLE [dbo].[FirmaPersonel]  WITH CHECK ADD  CONSTRAINT [FK_FirmaPersonel_Firma] FOREIGN KEY([FirmaID])
REFERENCES [dbo].[Firma] ([FirmaID])
GO
ALTER TABLE [dbo].[FirmaPersonel] CHECK CONSTRAINT [FK_FirmaPersonel_Firma]
GO
ALTER TABLE [dbo].[FirmaPersonel]  WITH CHECK ADD  CONSTRAINT [FK_FirmaPersonel_Kullanici] FOREIGN KEY([KullaniciID])
REFERENCES [dbo].[Kullanici] ([KullaniciID])
GO
ALTER TABLE [dbo].[FirmaPersonel] CHECK CONSTRAINT [FK_FirmaPersonel_Kullanici]
GO
ALTER TABLE [dbo].[IndirimKuponu]  WITH CHECK ADD FOREIGN KEY([FirmaID])
REFERENCES [dbo].[Firma] ([FirmaID])
GO
ALTER TABLE [dbo].[Admin]  WITH CHECK ADD FOREIGN KEY([KullaniciID])
REFERENCES [dbo].[Kullanici] ([KullaniciID])
GO
ALTER TABLE [dbo].[SehirFiyat]  WITH CHECK ADD  CONSTRAINT [FK_SehirFiyat_BaslangicSehir] FOREIGN KEY([BaslangicSehirID])
REFERENCES [dbo].[Sehirler] ([SehirID])
GO
ALTER TABLE [dbo].[SehirFiyat] CHECK CONSTRAINT [FK_SehirFiyat_BaslangicSehir]
GO
ALTER TABLE [dbo].[SehirFiyat]  WITH CHECK ADD  CONSTRAINT [FK_SehirFiyat_Firma] FOREIGN KEY([FirmaID])
REFERENCES [dbo].[Firma] ([FirmaID])
GO
ALTER TABLE [dbo].[SehirFiyat] CHECK CONSTRAINT [FK_SehirFiyat_Firma]
GO
ALTER TABLE [dbo].[SehirFiyat]  WITH CHECK ADD  CONSTRAINT [FK_SehirFiyat_VarisSehir] FOREIGN KEY([VarisSehirID])
REFERENCES [dbo].[Sehirler] ([SehirID])
GO
ALTER TABLE [dbo].[SehirFiyat] CHECK CONSTRAINT [FK_SehirFiyat_VarisSehir]
GO
ALTER TABLE [dbo].[SifreSifirlama]  WITH CHECK ADD  CONSTRAINT [FK_SifreSifirlama_Kullanici] FOREIGN KEY([KullaniciID])
REFERENCES [dbo].[Kullanici] ([KullaniciID])
GO
ALTER TABLE [dbo].[SifreSifirlama] CHECK CONSTRAINT [FK_SifreSifirlama_Kullanici]
GO
ALTER TABLE [dbo].[SadakatKurali]  WITH CHECK ADD FOREIGN KEY([FirmaID])
REFERENCES [dbo].[Firma] ([FirmaID])
GO
ALTER TABLE [dbo].[Bilet]  WITH CHECK ADD FOREIGN KEY([KuponID])
REFERENCES [dbo].[IndirimKuponu] ([KuponID])
GO
ALTER TABLE [dbo].[Bilet]  WITH CHECK ADD  CONSTRAINT [FK_Bilet_AlanKullanici] FOREIGN KEY([AlanKullaniciID])
REFERENCES [dbo].[Kullanici] ([KullaniciID])
GO
ALTER TABLE [dbo].[Bilet] CHECK CONSTRAINT [FK_Bilet_AlanKullanici]
GO
ALTER TABLE [dbo].[GuzergahSehirleri]  WITH CHECK ADD FOREIGN KEY([GuzergahID])
REFERENCES [dbo].[Guzergah] ([GuzergahID])
GO
ALTER TABLE [dbo].[GuzergahSehirleri]  WITH CHECK ADD FOREIGN KEY([SehirID])
REFERENCES [dbo].[Sehirler] ([SehirID])
GO
ALTER TABLE [dbo].[Otobus]  WITH CHECK ADD  CONSTRAINT [FK_Otobus_Firma] FOREIGN KEY([FirmaID])
REFERENCES [dbo].[Firma] ([FirmaID])
GO
ALTER TABLE [dbo].[Otobus] CHECK CONSTRAINT [FK_Otobus_Firma]
GO
ALTER TABLE [dbo].[Otobus]  WITH CHECK ADD  CONSTRAINT [FK_Otobus_FirmaPersonel_Surucu] FOREIGN KEY([SurucuID])
REFERENCES [dbo].[FirmaPersonel] ([PersonelID])
GO
ALTER TABLE [dbo].[Otobus] CHECK CONSTRAINT [FK_Otobus_FirmaPersonel_Surucu]
GO
ALTER TABLE [dbo].[Otobus]  WITH CHECK ADD  CONSTRAINT [FK_Otobus_Model] FOREIGN KEY([ModelID])
REFERENCES [dbo].[OtobusModel] ([ModelID])
GO
ALTER TABLE [dbo].[Otobus] CHECK CONSTRAINT [FK_Otobus_Model]
GO
ALTER TABLE [dbo].[Odeme]  WITH CHECK ADD  CONSTRAINT [FK_Odeme_Bilet] FOREIGN KEY([BiletID])
REFERENCES [dbo].[Bilet] ([BiletID])
GO
ALTER TABLE [dbo].[Odeme] CHECK CONSTRAINT [FK_Odeme_Bilet]
GO
ALTER TABLE [dbo].[SeferPlan]  WITH CHECK ADD  CONSTRAINT [FK_SeferPlan_DonusGuzergah] FOREIGN KEY([DonusGuzergahID])
REFERENCES [dbo].[Guzergah] ([GuzergahID])
GO
ALTER TABLE [dbo].[SeferPlan] CHECK CONSTRAINT [FK_SeferPlan_DonusGuzergah]
GO
ALTER TABLE [dbo].[SeferPlan]  WITH CHECK ADD  CONSTRAINT [FK_SeferPlan_Firma] FOREIGN KEY([FirmaID])
REFERENCES [dbo].[Firma] ([FirmaID])
GO
ALTER TABLE [dbo].[SeferPlan] CHECK CONSTRAINT [FK_SeferPlan_Firma]
GO
ALTER TABLE [dbo].[SeferPlan]  WITH CHECK ADD  CONSTRAINT [FK_SeferPlan_Guzergah] FOREIGN KEY([GuzergahID])
REFERENCES [dbo].[Guzergah] ([GuzergahID])
GO
ALTER TABLE [dbo].[SeferPlan] CHECK CONSTRAINT [FK_SeferPlan_Guzergah]
GO
ALTER TABLE [dbo].[SeferPlan]  WITH CHECK ADD  CONSTRAINT [FK_SeferPlan_Otobus] FOREIGN KEY([OtobusID])
REFERENCES [dbo].[Otobus] ([OtobusID])
GO
ALTER TABLE [dbo].[SeferPlan] CHECK CONSTRAINT [FK_SeferPlan_Otobus]
GO
ALTER TABLE [dbo].[SeferPlan]  WITH CHECK ADD  CONSTRAINT [FK_SeferPlan_Surucu] FOREIGN KEY([SurucuID])
REFERENCES [dbo].[FirmaPersonel] ([PersonelID])
GO
ALTER TABLE [dbo].[SeferPlan] CHECK CONSTRAINT [FK_SeferPlan_Surucu]
GO
ALTER TABLE [dbo].[PersonelHarcama]  WITH CHECK ADD  CONSTRAINT [FK_PersonelHarcama_FirmaPersonel] FOREIGN KEY([FirmaPersonelID])
REFERENCES [dbo].[FirmaPersonel] ([PersonelID])
GO
ALTER TABLE [dbo].[PersonelHarcama] CHECK CONSTRAINT [FK_PersonelHarcama_FirmaPersonel]
GO
ALTER TABLE [dbo].[PersonelHarcama]  WITH CHECK ADD  CONSTRAINT [FK_PersonelHarcama_Otobus] FOREIGN KEY([OtobusID])
REFERENCES [dbo].[Otobus] ([OtobusID])
GO
ALTER TABLE [dbo].[PersonelHarcama] CHECK CONSTRAINT [FK_PersonelHarcama_Otobus]
GO
ALTER TABLE [dbo].[Fatura]  WITH CHECK ADD  CONSTRAINT [FK_Fatura_Odeme] FOREIGN KEY([OdemeID])
REFERENCES [dbo].[Odeme] ([OdemeID])
GO
ALTER TABLE [dbo].[Fatura] CHECK CONSTRAINT [FK_Fatura_Odeme]
GO
ALTER TABLE [dbo].[Sefer]  WITH CHECK ADD FOREIGN KEY([GuzergahID])
REFERENCES [dbo].[Guzergah] ([GuzergahID])
GO
ALTER TABLE [dbo].[Sefer]  WITH CHECK ADD FOREIGN KEY([KalkisYeriID])
REFERENCES [dbo].[Sehirler] ([SehirID])
GO
ALTER TABLE [dbo].[Sefer]  WITH CHECK ADD FOREIGN KEY([OtobusID])
REFERENCES [dbo].[Otobus] ([OtobusID])
GO
ALTER TABLE [dbo].[Sefer]  WITH CHECK ADD FOREIGN KEY([VarisYeriID])
REFERENCES [dbo].[Sehirler] ([SehirID])
GO
ALTER TABLE [dbo].[Sefer]  WITH CHECK ADD  CONSTRAINT [FK_Sefer_FirmaPersonel_Surucu] FOREIGN KEY([SurucuID])
REFERENCES [dbo].[FirmaPersonel] ([PersonelID])
GO
ALTER TABLE [dbo].[Sefer] CHECK CONSTRAINT [FK_Sefer_FirmaPersonel_Surucu]
GO
ALTER TABLE [dbo].[Sefer]  WITH CHECK ADD  CONSTRAINT [FK_Sefer_SeferPlan] FOREIGN KEY([SeferPlanID])
REFERENCES [dbo].[SeferPlan] ([SeferPlanID])
GO
ALTER TABLE [dbo].[Sefer] CHECK CONSTRAINT [FK_Sefer_SeferPlan]
GO
ALTER TABLE [dbo].[FaturaDetay]  WITH CHECK ADD  CONSTRAINT [FK_FaturaDetay_Bilet] FOREIGN KEY([BiletID])
REFERENCES [dbo].[Bilet] ([BiletID])
GO
ALTER TABLE [dbo].[FaturaDetay] CHECK CONSTRAINT [FK_FaturaDetay_Bilet]
GO
ALTER TABLE [dbo].[FaturaDetay]  WITH CHECK ADD  CONSTRAINT [FK_FaturaDetay_Fatura] FOREIGN KEY([FaturaID])
REFERENCES [dbo].[Fatura] ([FaturaID])
GO
ALTER TABLE [dbo].[FaturaDetay] CHECK CONSTRAINT [FK_FaturaDetay_Fatura]
GO
ALTER TABLE [dbo].[IndirimKuponu]  WITH CHECK ADD  CONSTRAINT [CK_IndirimKuponu_Tip] CHECK  ((([IndirimTipi]=(2) OR [IndirimTipi]=(1)) AND [IndirimDegeri]>(0)))
GO
ALTER TABLE [dbo].[IndirimKuponu] CHECK CONSTRAINT [CK_IndirimKuponu_Tip]
GO
ALTER TABLE [dbo].[SadakatKurali]  WITH CHECK ADD  CONSTRAINT [CK_SadakatKurali] CHECK  (([GerekenSefer]>(0) AND [GunSayisi]>(0) AND ([IndirimTipi]=(2) OR [IndirimTipi]=(1)) AND [IndirimDegeri]>(0)))
GO
ALTER TABLE [dbo].[SadakatKurali] CHECK CONSTRAINT [CK_SadakatKurali]
GO
ALTER TABLE [dbo].[SeferPlan]  WITH CHECK ADD  CONSTRAINT [CK_SeferPlan_Dinlenme] CHECK  (([DinlenmeGun]>=(0)))
GO
ALTER TABLE [dbo].[SeferPlan] CHECK CONSTRAINT [CK_SeferPlan_Dinlenme]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE BiletBilgileriDetayliListeleme
AS
BEGIN
    SELECT 
        -- Bilet Bilgileri
        b.BiletID,
        b.PNR,
        b.KoltukNo,
        b.BiletFiyati,
        b.BiletDurumu,
        b.AlisTarihi,
        
        -- Yolcu Bilgileri
        y.YolcuID,
        y.Ad,
        y.Soyad,
        y.TCNo,
        y.Telefon,
        
        -- Sefer Bilgileri
        s.SeferID,
        s.BaslangicTarihi,
        s.KalkisZamani,
        
        
        -- Otobüs Bilgileri
        o.OtobusID,
        o.Plaka,
        om.ModelAdi,
        
        -- Güzergah Bilgileri
        g.GuzergahID,
        g.GuzergahAdi,
        
        -- Şehir Bilgileri
        bs.Sehir AS BaslangicSehir,
        vs.Sehir AS VarisSehir
        
    FROM Bilet b
    INNER JOIN Yolcu y ON b.YolcuID = y.YolcuID
    INNER JOIN Sefer s ON b.SeferID = s.SeferID
    INNER JOIN Otobus o ON s.OtobusID = o.OtobusID
    INNER JOIN OtobusModel om ON o.ModelID= om.ModelID
    INNER JOIN Guzergah g ON s.GuzergahID = g.GuzergahID
    INNER JOIN Sehirler bs ON b.BaslangicSehirID = bs.SehirID
    INNER JOIN Sehirler vs ON b.VarisSehirID = vs.SehirID
    ORDER BY b.AlisTarihi DESC
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--CREATE PROCEDURE BiletBilgileriDetayliListeleme2
--AS
--BEGIN
--    SELECT 
--        -- Bilet Bilgileri
--        b.BiletID,
--        b.PNR,
--        b.KoltukNo,
--        b.BiletFiyati,
--        b.BiletDurumu,
--        b.AlisTarihi,
        
--        -- Yolcu Bilgileri
--        y.YolcuID,
--        y.Ad,
--        y.Soyad,
--        y.TCNo AS TC,
--        y.Telefon,
        
--        -- Sefer Bilgileri
--        s.SeferID,
--        s.BaslangicTarihi,
--        s.KalkisZamani,
        
--        -- Otobüs Bilgileri
--        o.OtobusID,
--        o.Plaka,
--        om.ModelAdi,
        
--        -- Güzergah Bilgileri
--        g.GuzergahID,
--        g.GuzergahAdi,
        
--        -- Şehir Bilgileri
--        b.BaslangicSehirID,
--        b.VarisSehirID,
--        bs.Sehir AS BaslangicSehir,
--        vs.Sehir AS VarisSehir
        
--    FROM Bilet b
--    INNER JOIN Yolcu y ON b.YolcuID = y.YolcuID
--    INNER JOIN Sefer s ON b.SeferID = s.SeferID
--    INNER JOIN Otobus o ON s.OtobusID = o.OtobusID
--    INNER JOIN OtobusModel om ON o.ModelID = om.ModelID
--    INNER JOIN Guzergah g ON s.GuzergahID = g.GuzergahID
--    INNER JOIN Sehirler bs ON b.BaslangicSehirID = bs.SehirID
--    INNER JOIN Sehirler vs ON b.VarisSehirID = vs.SehirID
--    ORDER BY b.AlisTarihi DESC
--END


--CREATE PROCEDURE SehirFiyatiHesapla
--    @BaslangicSehirID int,
--    @VarisSehirID int,
--    @GuzergahID int
--AS
--BEGIN
--    DECLARE @ToplamFiyat decimal(10,2) = 0
--    DECLARE @MevcutSehirID int = @BaslangicSehirID
--    DECLARE @SonrakiSehirID int
    
--    -- Güzergah üzerindeki şehirleri sırayla al
--    WHILE @MevcutSehirID != @VarisSehirID
--    BEGIN
--        -- Mevcut şehirden sonraki şehri bul
--        SELECT TOP 1 @SonrakiSehirID = gs2.SehirID
--        FROM GuzergahSehirleri gs1
--        INNER JOIN GuzergahSehirleri gs2 ON gs1.GuzergahID = gs2.GuzergahID
--        WHERE gs1.GuzergahID = @GuzergahID 
--        AND gs1.SehirID = @MevcutSehirID
--        AND gs2.SiraNo = gs1.SiraNo + 1
        
--        -- Eğer sonraki şehir yoksa veya varış şehri geçildiyse döngüyü kır
--        IF @SonrakiSehirID IS NULL OR @SonrakiSehirID > @VarisSehirID
--            BREAK
            
--        -- Bu iki şehir arasındaki fiyatı al ve topla
--        SELECT @ToplamFiyat = @ToplamFiyat + ISNULL(sf.Fiyat, 0)
--        FROM SehirFiyat sf
--        WHERE sf.BaslangicSehirID = @MevcutSehirID 
--        AND sf.VarisSehirID = @SonrakiSehirID
--        AND GETDATE() BETWEEN sf.BaslangicTarihi AND sf.BitisTarihi
        
--        -- Mevcut şehri güncelle
--        SET @MevcutSehirID = @SonrakiSehirID
--    END
    
--    SELECT @ToplamFiyat AS ToplamFiyat
--END

-- BiletBilgileriDetayliListeleme2 procedure'ünü güncelle
CREATE PROCEDURE [dbo].[BiletBilgileriDetayliListeleme2]
AS
BEGIN
    SELECT 
        b.BiletID,
        b.PNR,
        b.KoltukNo,
        b.BiletFiyati,  -- Eski fiyat kısmını geri getir
        b.BiletDurumu,
        b.AlisTarihi,
        y.YolcuID,
        y.Ad,
        y.Soyad,
        y.TCNo AS TC,
        y.Telefon,
        s.SeferID,
        s.BaslangicTarihi,
        s.KalkisZamani,
        o.OtobusID,
        o.Plaka,
        om.ModelAdi,
        g.GuzergahID,
        g.GuzergahAdi,
        b.BaslangicSehirID,
        b.VarisSehirID,
        bs.Sehir AS BaslangicSehir,
        vs.Sehir AS VarisSehir
    FROM Bilet b
    INNER JOIN Yolcu y ON b.YolcuID = y.YolcuID
    INNER JOIN Sefer s ON b.SeferID = s.SeferID
    INNER JOIN Otobus o ON s.OtobusID = o.OtobusID
    INNER JOIN OtobusModel om ON o.ModelID = om.ModelID
    INNER JOIN Guzergah g ON s.GuzergahID = g.GuzergahID
    INNER JOIN Sehirler bs ON b.BaslangicSehirID = bs.SehirID
    INNER JOIN Sehirler vs ON b.VarisSehirID = vs.SehirID
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create procedure FirmaBilgiOzeti
as
begin
    SET NOCOUNT ON;

    SELECT 
        f.FirmaID,
        f.FirmaAdi,
        f.BankaHesapNo,
        ISNULL(o.OtobusSayisi, 0) as ToplamOtobusSayisi,
        ISNULL(p.PersonelSayisi, 0) as ToplamPersonelSayisi
    FROM Firma f
    LEFT JOIN (
        select FirmaID, count(*) as OtobusSayisi
        from Otobus
        group by FirmaID
    ) o ON f.FirmaID = o.FirmaID
    LEFT JOIN (
        select FirmaID, count (*) as PersonelSayisi
        from FirmaPersonel
        group  by FirmaID
    ) p ON f.FirmaID = p.FirmaID
end
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE FirmaGuncelle
    @FirmaID INT,
    @FirmaAdi VARCHAR(100),
    @BankaHesapNo CHAR(26)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Firma
    SET 
        FirmaAdi = @FirmaAdi,
        BankaHesapNo = @BankaHesapNo
    WHERE FirmaID = @FirmaID;
END;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Guzergah referans alır sehir olmasada güzergah gelebilir
-- Tam tersi durum olmuyor inner join yaparsam sadece  şehir olanlar gelir olmayan gelmez
CREATE PROCEDURE GuzergahBilgi
AS
BEGIN
    SELECT 
        G.GuzergahID,
        G.GuzergahAdi,
        COUNT(GS.SehirID) AS ToplamSehirSayisi
    FROM Guzergah G
    LEFT JOIN GuzergahSehirleri GS ON G.GuzergahID = GS.GuzergahID
    GROUP BY G.GuzergahID, G.GuzergahAdi
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Guzergah referans alır sehir olmasada güzergah gelebilir
-- Tam tersi durum olmuyor inner join yaparsam sadece  şehir olanlar gelir olmayan gelmez
--CREATE PROCEDURE GuzergahBilgi
--AS
--BEGIN
--    SELECT 
--        G.GuzergahID,
--        G.GuzergahAdi,
--        COUNT(GS.SehirID) AS ToplamSehirSayisi
--    FROM Guzergah G
--    LEFT JOIN GuzergahSehirleri GS ON G.GuzergahID = GS.GuzergahID
--    GROUP BY G.GuzergahID, G.GuzergahAdi
--END

-- Güzergah Sehirlerini listeliyoruz sırayla
CREATE PROCEDURE GuzergahSehirSirasi
    @GuzergahID INT
AS
BEGIN
    SELECT 
        GS.SiraNo,
        S.Sehir
    FROM GuzergahSehirleri GS
    INNER JOIN Sehirler S ON GS.SehirID = S.SehirID
    WHERE GS.GuzergahID = @GuzergahID
    ORDER BY GS.SiraNo
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE OtobusBilgileriGetir
 
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        o.OtobusID,
        f.FirmaAdi,
        m.ModelAdi,
        o.Plaka,
        o.OtobusDurumu,
        CASE o.OtobusDurumu
            WHEN 1 THEN 'Aktif'
            WHEN 2 THEN 'Dinlemede'
            WHEN 3 THEN 'Arızalı'
            ELSE 'Bilinmiyor'
        END AS DurumAciklama
    FROM Otobus o
    INNER JOIN Firma f ON o.FirmaID = f.FirmaID
    INNER JOIN OtobusModel m ON o.ModelID = m.ModelID
    
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[PersonelGoruntule]
    @FirmaID INT
AS
BEGIN
    SELECT 
        f.FirmaAdi,
        k.KullaniciID,
        f.FirmaID,
        k.Ad + ' ' + k.Soyad AS AdSoyad,
        k.Telefon,
        fp.YetkiTipi,
        CASE fp.YetkiTipi
            WHEN 1 THEN 'Üst Yönetici'
            WHEN 2 THEN 'Alt Yönetici'
            WHEN 3 THEN 'Şoför'
            ELSE 'Bilinmiyor'
        END AS YetkiTipiAciklama,
        fp.Maas,
        fp.AktifMi
    FROM FirmaPersonel fp
    JOIN Firma f ON fp.FirmaID = f.FirmaID
    JOIN Kullanici k ON fp.KullaniciID = k.KullaniciID
    WHERE fp.FirmaID = @FirmaID
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[PersonelGoruntule2]
    @KullaniciID INT
AS
BEGIN
    DECLARE @FirmaID INT;

    -- Kullanıcının bağlı olduğu firma alınır
    SELECT @FirmaID = FirmaID
    FROM FirmaPersonel
    WHERE KullaniciID = @KullaniciID;

    -- FirmaID'ye göre personel listesi döndürülür
    SELECT 
        f.FirmaAdi,
        k.KullaniciID,
        f.FirmaID,
        k.Ad + ' ' + k.Soyad AS AdSoyad,
        k.Telefon,
        fp.YetkiTipi,
        CASE fp.YetkiTipi
            WHEN 1 THEN 'Üst Yönetici'
            WHEN 2 THEN 'Alt Yönetici'
            WHEN 3 THEN 'Şoför'
            ELSE 'Bilinmiyor'
        END AS YetkiTipiAciklama,
        fp.Maas,
        fp.AktifMi
    FROM FirmaPersonel fp
    JOIN Firma f ON fp.FirmaID = f.FirmaID
    JOIN Kullanici k ON fp.KullaniciID = k.KullaniciID
    WHERE fp.FirmaID = @FirmaID;
END;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--create procedure HarcamaListeBilgileri
--AS
--BEGIN
--    SELECT 
--        h.HarcamaID,
--        fp.PersonelID,
--        (k.Ad + ' ' + k.Soyad) AS PersonelAdi,
--        f.FirmaAdi,
--        h.HarcamaTuru,
--        h.Tutar,
--        h.Aciklama,
--        CASE 
--            WHEN H.HarcamaTipi = 1 THEN 'Otobüs'
--            ELSE 'Kişisel'
--        END AS HarcamaTipiText
--    FROM 
--        PersonelHarcama h
--        INNER JOIN FirmaPersonel fp ON fp.FirmaID = h.FirmaPersonelID
--        INNER JOIN Firma F ON FP.FirmaID = F.FirmaID
--		Inner Join Kullanici k on K.KullaniciID=fp.KullaniciID
--    ORDER BY 
--        h.HarcamaID DESC
--END

CREATE PROCEDURE PersonelHarcamalariListele
as
begin
    select
        h.HarcamaID,
        f.FirmaAdi,
        k.KullaniciID AS PersonelID,
        (k.Ad + ' ' + k.Soyad) AS PersonelAdi,
        h.HarcamaTuru,
        h.Tutar,
        h.Aciklama,
        CASE 
            WHEN h.HarcamaTipi = 1 THEN 'Otobüs'
            ELSE 'Kişisel'
        END AS HarcamaTipiText
    FROM 
 
       PersonelHarcama h
        INNER JOIN FirmaPersonel fp ON h.FirmaPersonelID = fp.PersonelID
        INNER JOIN Firma f ON fp.FirmaID = f.FirmaID
        INNER JOIN Kullanici k ON fp.KullaniciID = k.KullaniciID
    ORDER BY 
        h.HarcamaID DESC
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE SeferListesiGoruntule
as
begin
    select
        s.SeferID,
        o.Plaka,
        g.GuzergahAdi,
        s.BaslangicTarihi,
        s.KalkisZamani,
        m.KoltukSayisi,
        o.OtobusDurumu ,
        CASE o.OtobusDurumu
            WHEN 1 THEN 'Aktif'
            WHEN 2 THEN 'Dinlenmede'
            WHEN 3 THEN 'Arızalı'
            ELSE 'Bilinmiyor'
        END AS OtobusDurumuMetin
    FROM Sefer s
    INNER JOIN Otobus o ON s.OtobusID = o.OtobusID
    INNER JOIN OtobusModel m ON o.ModelID = m.ModelID
    INNER JOIN Guzergah g ON s.GuzergahID = g.GuzergahID
    
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Guzergah referans alır sehir olmasada güzergah gelebilir
-- Tam tersi durum olmuyor inner join yaparsam sadece  şehir olanlar gelir olmayan gelmez
--CREATE PROCEDURE GuzergahBilgi
--AS
--BEGIN
--    SELECT 
--        G.GuzergahID,
--        G.GuzergahAdi,
--        COUNT(GS.SehirID) AS ToplamSehirSayisi
--    FROM Guzergah G
--    LEFT JOIN GuzergahSehirleri GS ON G.GuzergahID = GS.GuzergahID
--    GROUP BY G.GuzergahID, G.GuzergahAdi
--END


-- Güzergah Sehirlerini listeliyoruz sırayla
--CREATE PROCEDURE GuzergahSehirSirasi
--    @GuzergahID INT
--AS
--BEGIN
--    SELECT 
--        GS.SiraNo,
--        S.Sehir
--    FROM GuzergahSehirleri GS
--    INNER JOIN Sehirler S ON GS.SehirID = S.SehirID
--    WHERE GS.GuzergahID = @GuzergahID
--    ORDER BY GS.SiraNo
--END

--SehirFiyat İslemleri


-- SehirFiyatlarını Listeliyor  Güncelleme yapcan en son olanı seçcen top kullanarak

--create procedure SehirFiyat_Listele
--as
--begin
--    SELECT 
--        sf.SehirFiyatID,
--        sf.Fiyat,
--        sf.BaslangicTarihi,
--        sf.BitisTarihi,
--        s1.Sehir AS BaslangicSehirAdi,
--        s2.Sehir AS VarisSehirAdi
--    FROM SehirFiyat sf
--    INNER JOIN Sehirler s1 ON sf.BaslangicSehirID = s1.SehirID
--    INNER JOIN Sehirler s2 ON sf.VarisSehirID = s2.SehirID
--end

-- SehirFiyat Ekleme


CREATE PROCEDURE SehirFiyat_Ekle
    @BaslangicSehirID INT,
    @VarisSehirID INT,
    @Fiyat DECIMAL(10,2),
    @BaslangicTarihi DATE,
    @BitisTarihi DATE
AS
BEGIN
    INSERT INTO SehirFiyat 
        (BaslangicSehirID, VarisSehirID, Fiyat, BaslangicTarihi, BitisTarihi)
    VALUES 
        (@BaslangicSehirID, @VarisSehirID, @Fiyat, @BaslangicTarihi, @BitisTarihi)
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Guzergah referans alır sehir olmasada güzergah gelebilir
-- Tam tersi durum olmuyor inner join yaparsam sadece  şehir olanlar gelir olmayan gelmez
--CREATE PROCEDURE GuzergahBilgi
--AS
--BEGIN
--    SELECT 
--        G.GuzergahID,
--        G.GuzergahAdi,
--        COUNT(GS.SehirID) AS ToplamSehirSayisi
--    FROM Guzergah G
--    LEFT JOIN GuzergahSehirleri GS ON G.GuzergahID = GS.GuzergahID
--    GROUP BY G.GuzergahID, G.GuzergahAdi
--END


-- Güzergah Sehirlerini listeliyoruz sırayla
--CREATE PROCEDURE GuzergahSehirSirasi
--    @GuzergahID INT
--AS
--BEGIN
--    SELECT 
--        GS.SiraNo,
--        S.Sehir
--    FROM GuzergahSehirleri GS
--    INNER JOIN Sehirler S ON GS.SehirID = S.SehirID
--    WHERE GS.GuzergahID = @GuzergahID
--    ORDER BY GS.SiraNo
--END

--SehirFiyat İslemleri



create procedure SehirFiyat_Listele
as
begin
    SELECT 
        sf.SehirFiyatID,
        sf.Fiyat,
        sf.BaslangicTarihi,
        sf.BitisTarihi,
        s1.Sehir AS BaslangicSehirAdi,
        s2.Sehir AS VarisSehirAdi
    FROM SehirFiyat sf
    INNER JOIN Sehirler s1 ON sf.BaslangicSehirID = s1.SehirID
    INNER JOIN Sehirler s2 ON sf.VarisSehirID = s2.SehirID
end
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--CREATE PROCEDURE BiletBilgileriDetayliListeleme2
--AS
--BEGIN
--    SELECT 
--        -- Bilet Bilgileri
--        b.BiletID,
--        b.PNR,
--        b.KoltukNo,
--        b.BiletFiyati,
--        b.BiletDurumu,
--        b.AlisTarihi,
        
--        -- Yolcu Bilgileri
--        y.YolcuID,
--        y.Ad,
--        y.Soyad,
--        y.TCNo AS TC,
--        y.Telefon,
        
--        -- Sefer Bilgileri
--        s.SeferID,
--        s.BaslangicTarihi,
--        s.KalkisZamani,
        
--        -- Otobüs Bilgileri
--        o.OtobusID,
--        o.Plaka,
--        om.ModelAdi,
        
--        -- Güzergah Bilgileri
--        g.GuzergahID,
--        g.GuzergahAdi,
        
--        -- Şehir Bilgileri
--        b.BaslangicSehirID,
--        b.VarisSehirID,
--        bs.Sehir AS BaslangicSehir,
--        vs.Sehir AS VarisSehir
        
--    FROM Bilet b
--    INNER JOIN Yolcu y ON b.YolcuID = y.YolcuID
--    INNER JOIN Sefer s ON b.SeferID = s.SeferID
--    INNER JOIN Otobus o ON s.OtobusID = o.OtobusID
--    INNER JOIN OtobusModel om ON o.ModelID = om.ModelID
--    INNER JOIN Guzergah g ON s.GuzergahID = g.GuzergahID
--    INNER JOIN Sehirler bs ON b.BaslangicSehirID = bs.SehirID
--    INNER JOIN Sehirler vs ON b.VarisSehirID = vs.SehirID
--    ORDER BY b.AlisTarihi DESC
--END


CREATE PROCEDURE SehirFiyatiHesapla
    @BaslangicSehirID int,
    @VarisSehirID int,
    @GuzergahID int
AS
BEGIN
    DECLARE @ToplamFiyat decimal(10,2) = 0
    DECLARE @MevcutSehirID int = @BaslangicSehirID
    DECLARE @SonrakiSehirID int
    
    -- Güzergah üzerindeki şehirleri sırayla al
    WHILE @MevcutSehirID != @VarisSehirID
    BEGIN
        -- Mevcut şehirden sonraki şehri bul
        SELECT TOP 1 @SonrakiSehirID = gs2.SehirID
        FROM GuzergahSehirleri gs1
        INNER JOIN GuzergahSehirleri gs2 ON gs1.GuzergahID = gs2.GuzergahID
        WHERE gs1.GuzergahID = @GuzergahID 
        AND gs1.SehirID = @MevcutSehirID
        AND gs2.SiraNo = gs1.SiraNo + 1
        
        -- Eğer sonraki şehir yoksa veya varış şehri geçildiyse döngüyü kır
        IF @SonrakiSehirID IS NULL OR @SonrakiSehirID > @VarisSehirID
            BREAK
            
        -- Bu iki şehir arasındaki fiyatı al ve topla
        SELECT @ToplamFiyat = @ToplamFiyat + ISNULL(sf.Fiyat, 0)
        FROM SehirFiyat sf
        WHERE sf.BaslangicSehirID = @MevcutSehirID 
        AND sf.VarisSehirID = @SonrakiSehirID
        AND GETDATE() BETWEEN sf.BaslangicTarihi AND sf.BitisTarihi
        
        -- Mevcut şehri güncelle
        SET @MevcutSehirID = @SonrakiSehirID
    END
    
    SELECT @ToplamFiyat AS ToplamFiyat
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--create procedure TicketList
--as
--begin
--    /* 1) Bilet bazında ayrıntılı liste  */
--    select
--        b.PNR,                         -- Biletin PNR kodu
--        b.BiletFiyati,                 -- Bilet fiyatı
--        g.GuzergahAdi,                 -- Güzergah adı
--        ks.Sehir  AS KalkisSehir,   -- Nereden biniyor
--        vs.Sehir  AS VarisSehir,    -- Nerede iniyor
--        s.BaslangicTarihi,                 -- Sefer tarihi-saati
--        y.Ad + ' ' + y.Soyad AS Yolcu, -- Yolcu adı-soyadı
--        y.Telefon , -- Yolcu Telefon Bilgisi
--		b.KoltukNo,
--		BiletDurumu                                     
--    FROM  Bilet  b
--    INNER JOIN Sefer      s  ON s.SeferID    = b.SeferID
--    INNER JOIN Guzergah   g  ON g.GuzergahID = s.GuzergahID
--    INNER JOIN Yolcu      y  ON y.YolcuID    = b.YolcuID
--    INNER JOIN Sehirler   ks ON ks.SehirID   = s.KalkisYeriID   -- kalkış
--    INNER JOIN Sehirler   vs ON vs.SehirID   = s.VarisYeriID    -- varış
--	inner join Odeme    o  On    b.BiletID=o.BiletID
--end

CREATE PROCEDURE  TicketDetailList
AS
BEGIN
    SELECT 
        f.FirmaAdi,
        o.Plaka,
        od.OdemeTipi,                             -- Ödeme tipi: Kart / Nakit
        k.Ad + ' ' + k.Soyad AS OdemeYapanAdSoyad,-- Ödeme yapan kişi adı
        od.OdemeYapanTip                          -- Ödeyen tipi: Kullanici / Personel vs.
    FROM Sefer s 
    INNER JOIN Otobus    o  ON s.OtobusID   = o.OtobusID
    INNER JOIN Firma     f  ON f.FirmaID    = o.FirmaID         -- DÜZELTİLDİ
    INNER JOIN Bilet     b  ON b.SeferID    = s.SeferID
    INNER JOIN Odeme     od ON od.BiletID   = b.BiletID
    LEFT  JOIN Kullanici k  ON k.KullaniciID = od.OdemeYapanID  -- Bazı ödeyenler personel olabilir
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

create procedure TicketList
as
begin
    /* 1) Bilet bazında ayrıntılı liste  */
    select
        b.PNR,                         -- Biletin PNR kodu
        b.BiletFiyati,                 -- Bilet fiyatı
        g.GuzergahAdi,                 -- Güzergah adı
        ks.Sehir  AS KalkisSehir,   -- Nereden biniyor
        vs.Sehir  AS VarisSehir,    -- Nerede iniyor
        s.BaslangicTarihi,                 -- Sefer tarihi-saati
        y.Ad + ' ' + y.Soyad AS Yolcu, -- Yolcu adı-soyadı
        y.Telefon , -- Yolcu Telefon Bilgisi
		b.KoltukNo,
		BiletDurumu                                     
    FROM  Bilet  b
    INNER JOIN Sefer      s  ON s.SeferID    = b.SeferID
    INNER JOIN Guzergah   g  ON g.GuzergahID = s.GuzergahID
    INNER JOIN Yolcu      y  ON y.YolcuID    = b.YolcuID
    INNER JOIN Sehirler   ks ON ks.SehirID   = s.KalkisYeriID   -- kalkış
    INNER JOIN Sehirler   vs ON vs.SehirID   = s.VarisYeriID    -- varış
	inner join Odeme    o  On    b.BiletID=o.BiletID
end

--CREATE PROCEDURE BiletDetayListele
--AS
--BEGIN
--    SELECT 
--        f.FirmaAdi,
--        o.Plaka,
--        od.OdemeTipi,                             -- Ödeme tipi: Kart / Nakit
--        k.Ad + ' ' + k.Soyad AS OdemeYapanAdSoyad,-- Ödeme yapan kişi adı
--        od.OdemeYapanTip                          -- Ödeyen tipi: Kullanici / Personel vs.
--    FROM Sefer s 
--    INNER JOIN Otobus    o  ON s.OtobusID   = o.OtobusID
--    INNER JOIN Firma     f  ON f.FirmaID    = o.FirmaID         -- DÜZELTİLDİ
--    INNER JOIN Bilet     b  ON b.SeferID    = s.SeferID
--    INNER JOIN Odeme     od ON od.BiletID   = b.BiletID
--    LEFT  JOIN Kullanici k  ON k.KullaniciID = od.OdemeYapanID  -- Bazı ödeyenler personel olabilir
--END
--GO
GO
SET NOEXEC OFF
GO
