IF DB_ID(N'ETicaretSiparisTakip') IS NULL
BEGIN
    CREATE DATABASE ETicaretSiparisTakip;
END
GO

USE ETicaretSiparisTakip;
GO

IF OBJECT_ID(N'dbo.kategori', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.kategori
    (
        kategoriID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        kategoriadi varchar(100) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.musteri', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.musteri
    (
        musteriID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Ad varchar(50) NOT NULL,
        soyad varchar(50) NOT NULL,
        eposta varchar(100) NOT NULL,
        telefon varchar(20) NULL,
        adres varchar(500) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.urun', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.urun
    (
        urunID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        kategoriID int NOT NULL,
        fiyat decimal(10,2) NOT NULL,
        urunadi varchar(255) NOT NULL,
        stokmiktari int NOT NULL,
        CONSTRAINT FK_urun_kategori FOREIGN KEY (kategoriID) REFERENCES dbo.kategori(kategoriID)
    );
END
GO

IF OBJECT_ID(N'dbo.siparis', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.siparis
    (
        siparisID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        musteriID int NOT NULL,
        siparistarihi datetime NULL CONSTRAINT DF_siparis_siparistarihi DEFAULT (GETDATE()),
        toplamtutar decimal(10,2) NOT NULL CONSTRAINT DF_siparis_toplamtutar DEFAULT (0),
        siparisdurumu varchar(50) NULL CONSTRAINT DF_siparis_siparisdurumu DEFAULT ('Alindi'),
        kargodurumu varchar(50) NULL CONSTRAINT DF_siparis_kargodurumu DEFAULT ('HAZIRLANIYOR'),
        CONSTRAINT FK_siparis_musteri FOREIGN KEY (musteriID) REFERENCES dbo.musteri(musteriID)
    );
END
GO

IF OBJECT_ID(N'dbo.siparis_detay', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.siparis_detay
    (
        siparisdetayID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        siparisID int NOT NULL,
        urunID int NOT NULL,
        adet int NOT NULL,
        birimfiyat decimal(10,2) NOT NULL,
        CONSTRAINT FK_siparis_detay_siparis FOREIGN KEY (siparisID) REFERENCES dbo.siparis(siparisID),
        CONSTRAINT FK_siparis_detay_urun FOREIGN KEY (urunID) REFERENCES dbo.urun(urunID)
    );
END
GO

IF OBJECT_ID(N'dbo.odeme', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.odeme
    (
        odemeID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        siparisID int NOT NULL,
        odemetarihi datetime NULL CONSTRAINT DF_odeme_odemetarihi DEFAULT (GETDATE()),
        OdemeTutari decimal(10,2) NOT NULL,
        CONSTRAINT FK_odeme_siparis FOREIGN KEY (siparisID) REFERENCES dbo.siparis(siparisID)
    );
END
GO

CREATE OR ALTER VIEW dbo.vw_KategoriListesi
AS
    SELECT kategoriID, kategoriadi
    FROM dbo.kategori;
GO

CREATE OR ALTER VIEW dbo.vw_MusteriListesi
AS
    SELECT
        musteriID,
        Ad,
        soyad,
        Ad + ' ' + soyad AS MusteriAdi,
        eposta,
        telefon,
        adres
    FROM dbo.musteri;
GO

CREATE OR ALTER VIEW dbo.vw_UrunListesi
AS
    SELECT
        u.urunID,
        u.kategoriID,
        u.urunadi,
        u.fiyat,
        u.stokmiktari,
        k.kategoriadi
    FROM dbo.urun AS u
    LEFT JOIN dbo.kategori AS k ON k.kategoriID = u.kategoriID;
GO

CREATE OR ALTER VIEW dbo.vw_SiparisListesi
AS
    SELECT
        s.siparisID,
        s.musteriID,
        m.Ad + ' ' + m.soyad AS MusteriAdi,
        s.siparistarihi,
        s.toplamtutar,
        s.siparisdurumu,
        s.kargodurumu
    FROM dbo.siparis AS s
    INNER JOIN dbo.musteri AS m ON m.musteriID = s.musteriID;
GO

CREATE OR ALTER VIEW dbo.vw_OdemeListesi
AS
    SELECT odemeID, siparisID, odemetarihi, OdemeTutari
    FROM dbo.odeme;
GO

CREATE OR ALTER VIEW dbo.vw_SiparisRaporu
AS
    SELECT
        s.siparisID,
        m.Ad + ' ' + m.soyad AS MusteriAdi,
        s.siparistarihi,
        s.siparisdurumu,
        s.kargodurumu,
        s.toplamtutar,
        COALESCE(SUM(sd.adet), 0) AS ToplamUrunAdedi
    FROM dbo.siparis AS s
    INNER JOIN dbo.musteri AS m ON m.musteriID = s.musteriID
    LEFT JOIN dbo.siparis_detay AS sd ON sd.siparisID = s.siparisID
    GROUP BY s.siparisID, m.Ad, m.soyad, s.siparistarihi, s.siparisdurumu, s.kargodurumu, s.toplamtutar;
GO

CREATE OR ALTER VIEW dbo.vw_StokRaporu
AS
    SELECT
        u.urunID,
        u.urunadi,
        k.kategoriadi,
        u.fiyat,
        u.stokmiktari
    FROM dbo.urun AS u
    LEFT JOIN dbo.kategori AS k ON k.kategoriID = u.kategoriID;
GO

CREATE OR ALTER VIEW dbo.vw_OdemeRaporu
AS
    SELECT
        o.odemeID,
        o.siparisID,
        m.Ad + ' ' + m.soyad AS MusteriAdi,
        o.odemetarihi,
        o.OdemeTutari,
        s.toplamtutar AS SiparisToplamTutari
    FROM dbo.odeme AS o
    INNER JOIN dbo.siparis AS s ON s.siparisID = o.siparisID
    INNER JOIN dbo.musteri AS m ON m.musteriID = s.musteriID;
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriListesiGetir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT kategoriID, kategoriadi
    FROM dbo.vw_KategoriListesi
    ORDER BY kategoriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriEkle
    @KategoriAdi varchar(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @KategoriAdiTrim varchar(100) = NULLIF(LTRIM(RTRIM(@KategoriAdi)), '');

    IF @KategoriAdiTrim IS NULL
        THROW 50001, 'Kategori adi bos olamaz.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1
            FROM dbo.kategori WITH (UPDLOCK, HOLDLOCK)
            WHERE kategoriadi = @KategoriAdiTrim
        )
            THROW 50002, 'Bu kategori zaten mevcut.', 1;

        INSERT INTO dbo.kategori (kategoriadi)
        VALUES (@KategoriAdiTrim);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriGuncelle
    @KategoriID int,
    @KategoriAdi varchar(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @KategoriAdiTrim varchar(100) = NULLIF(LTRIM(RTRIM(@KategoriAdi)), '');

    IF @KategoriID IS NULL OR @KategoriID <= 0
        THROW 50003, 'Gecerli bir kategori secilmedi.', 1;

    IF @KategoriAdiTrim IS NULL
        THROW 50004, 'Kategori adi bos olamaz.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.kategori WITH (UPDLOCK, HOLDLOCK)
            WHERE kategoriID = @KategoriID
        )
            THROW 50005, 'Kategori bulunamadi.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.kategori WITH (UPDLOCK, HOLDLOCK)
            WHERE kategoriadi = @KategoriAdiTrim
              AND kategoriID <> @KategoriID
        )
            THROW 50006, 'Bu kategori adi baska bir kayitta kullaniliyor.', 1;

        UPDATE dbo.kategori
        SET kategoriadi = @KategoriAdiTrim
        WHERE kategoriID = @KategoriID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriSil
    @KategoriID int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @KategoriID IS NULL OR @KategoriID <= 0
        THROW 50007, 'Gecerli bir kategori secilmedi.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1
            FROM dbo.urun WITH (UPDLOCK, HOLDLOCK)
            WHERE kategoriID = @KategoriID
        )
            THROW 50008, 'Bu kategoriye bagli urunler oldugu icin silinemez.', 1;

        DELETE FROM dbo.kategori
        WHERE kategoriID = @KategoriID;

        IF @@ROWCOUNT = 0
            THROW 50009, 'Kategori bulunamadi.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriListesiGetir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT musteriID, Ad, soyad, MusteriAdi, eposta, telefon, adres
    FROM dbo.vw_MusteriListesi
    ORDER BY musteriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriEkle
    @Ad varchar(50),
    @Soyad varchar(50),
    @Eposta varchar(100),
    @Telefon varchar(20) = NULL,
    @Adres varchar(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @AdTrim varchar(50) = NULLIF(LTRIM(RTRIM(@Ad)), '');
    DECLARE @SoyadTrim varchar(50) = NULLIF(LTRIM(RTRIM(@Soyad)), '');
    DECLARE @EpostaTrim varchar(100) = NULLIF(LTRIM(RTRIM(@Eposta)), '');
    DECLARE @TelefonTrim varchar(20) = NULLIF(LTRIM(RTRIM(@Telefon)), '');
    DECLARE @AdresTrim varchar(500) = NULLIF(LTRIM(RTRIM(@Adres)), '');

    IF @AdTrim IS NULL OR @SoyadTrim IS NULL OR @EpostaTrim IS NULL
        THROW 50010, 'Ad, soyad ve eposta bos olamaz.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1
            FROM dbo.musteri WITH (UPDLOCK, HOLDLOCK)
            WHERE eposta = @EpostaTrim
        )
            THROW 50011, 'Bu eposta adresi zaten kullaniliyor.', 1;

        INSERT INTO dbo.musteri (Ad, soyad, eposta, telefon, adres)
        VALUES (@AdTrim, @SoyadTrim, @EpostaTrim, @TelefonTrim, @AdresTrim);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriGuncelle
    @MusteriID int,
    @Ad varchar(50),
    @Soyad varchar(50),
    @Eposta varchar(100),
    @Telefon varchar(20) = NULL,
    @Adres varchar(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @AdTrim varchar(50) = NULLIF(LTRIM(RTRIM(@Ad)), '');
    DECLARE @SoyadTrim varchar(50) = NULLIF(LTRIM(RTRIM(@Soyad)), '');
    DECLARE @EpostaTrim varchar(100) = NULLIF(LTRIM(RTRIM(@Eposta)), '');
    DECLARE @TelefonTrim varchar(20) = NULLIF(LTRIM(RTRIM(@Telefon)), '');
    DECLARE @AdresTrim varchar(500) = NULLIF(LTRIM(RTRIM(@Adres)), '');

    IF @MusteriID IS NULL OR @MusteriID <= 0
        THROW 50012, 'Gecerli bir musteri secilmedi.', 1;

    IF @AdTrim IS NULL OR @SoyadTrim IS NULL OR @EpostaTrim IS NULL
        THROW 50013, 'Ad, soyad ve eposta bos olamaz.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.musteri WITH (UPDLOCK, HOLDLOCK)
            WHERE musteriID = @MusteriID
        )
            THROW 50014, 'Musteri bulunamadi.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.musteri WITH (UPDLOCK, HOLDLOCK)
            WHERE eposta = @EpostaTrim
              AND musteriID <> @MusteriID
        )
            THROW 50015, 'Bu eposta adresi baska bir musteri tarafindan kullaniliyor.', 1;

        UPDATE dbo.musteri
        SET
            Ad = @AdTrim,
            soyad = @SoyadTrim,
            eposta = @EpostaTrim,
            telefon = @TelefonTrim,
            adres = @AdresTrim
        WHERE musteriID = @MusteriID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriSil
    @MusteriID int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @MusteriID IS NULL OR @MusteriID <= 0
        THROW 50016, 'Gecerli bir musteri secilmedi.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1
            FROM dbo.siparis WITH (UPDLOCK, HOLDLOCK)
            WHERE musteriID = @MusteriID
        )
            THROW 50017, 'Siparisi bulunan musteri silinemez.', 1;

        DELETE FROM dbo.musteri
        WHERE musteriID = @MusteriID;

        IF @@ROWCOUNT = 0
            THROW 50018, 'Musteri bulunamadi.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunListesiGetir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT urunID, kategoriID, urunadi, fiyat, stokmiktari, kategoriadi
    FROM dbo.vw_UrunListesi
    ORDER BY urunID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunEkle
    @UrunAdi varchar(255),
    @Fiyat nvarchar(50),
    @KategoriID int,
    @StokMiktari nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @UrunAdiTrim varchar(255) = NULLIF(LTRIM(RTRIM(@UrunAdi)), '');
    DECLARE @FiyatDecimal decimal(10,2) = TRY_CONVERT(decimal(10,2), REPLACE(@Fiyat, ',', '.'));
    DECLARE @StokInt int = TRY_CONVERT(int, @StokMiktari);

    IF @UrunAdiTrim IS NULL
        THROW 50019, 'Urun adi bos olamaz.', 1;

    IF @FiyatDecimal IS NULL OR @FiyatDecimal <= 0
        THROW 50020, 'Fiyat pozitif bir sayi olmali.', 1;

    IF @StokInt IS NULL OR @StokInt < 0
        THROW 50021, 'Stok miktari negatif olamaz.', 1;

    IF @KategoriID IS NULL OR @KategoriID <= 0
        THROW 50022, 'Gecerli bir kategori secilmedi.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.kategori WITH (UPDLOCK, HOLDLOCK)
            WHERE kategoriID = @KategoriID
        )
            THROW 50023, 'Kategori bulunamadi.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.urun WITH (UPDLOCK, HOLDLOCK)
            WHERE urunadi = @UrunAdiTrim
              AND kategoriID = @KategoriID
        )
            THROW 50024, 'Bu kategoride ayni ada sahip urun zaten var.', 1;

        INSERT INTO dbo.urun (kategoriID, fiyat, urunadi, stokmiktari)
        VALUES (@KategoriID, @FiyatDecimal, @UrunAdiTrim, @StokInt);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunGuncelle
    @UrunID int,
    @UrunAdi varchar(255),
    @Fiyat nvarchar(50),
    @KategoriID int,
    @StokMiktari nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @UrunAdiTrim varchar(255) = NULLIF(LTRIM(RTRIM(@UrunAdi)), '');
    DECLARE @FiyatDecimal decimal(10,2) = TRY_CONVERT(decimal(10,2), REPLACE(@Fiyat, ',', '.'));
    DECLARE @StokInt int = TRY_CONVERT(int, @StokMiktari);

    IF @UrunID IS NULL OR @UrunID <= 0
        THROW 50025, 'Gecerli bir urun secilmedi.', 1;

    IF @UrunAdiTrim IS NULL
        THROW 50026, 'Urun adi bos olamaz.', 1;

    IF @FiyatDecimal IS NULL OR @FiyatDecimal <= 0
        THROW 50027, 'Fiyat pozitif bir sayi olmali.', 1;

    IF @StokInt IS NULL OR @StokInt < 0
        THROW 50028, 'Stok miktari negatif olamaz.', 1;

    IF @KategoriID IS NULL OR @KategoriID <= 0
        THROW 50029, 'Gecerli bir kategori secilmedi.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.urun WITH (UPDLOCK, HOLDLOCK)
            WHERE urunID = @UrunID
        )
            THROW 50030, 'Urun bulunamadi.', 1;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.kategori WITH (UPDLOCK, HOLDLOCK)
            WHERE kategoriID = @KategoriID
        )
            THROW 50031, 'Kategori bulunamadi.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.urun WITH (UPDLOCK, HOLDLOCK)
            WHERE urunadi = @UrunAdiTrim
              AND kategoriID = @KategoriID
              AND urunID <> @UrunID
        )
            THROW 50032, 'Bu kategoride ayni ada sahip urun zaten var.', 1;

        UPDATE dbo.urun
        SET
            urunadi = @UrunAdiTrim,
            fiyat = @FiyatDecimal,
            kategoriID = @KategoriID,
            stokmiktari = @StokInt
        WHERE urunID = @UrunID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunSil
    @UrunID int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @UrunID IS NULL OR @UrunID <= 0
        THROW 50033, 'Gecerli bir urun secilmedi.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1
            FROM dbo.siparis_detay WITH (UPDLOCK, HOLDLOCK)
            WHERE urunID = @UrunID
        )
            THROW 50034, 'Sipariste kullanilan urun silinemez.', 1;

        DELETE FROM dbo.urun
        WHERE urunID = @UrunID;

        IF @@ROWCOUNT = 0
            THROW 50035, 'Urun bulunamadi.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisListesiGetir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT siparisID, musteriID, MusteriAdi, siparistarihi, toplamtutar, siparisdurumu, kargodurumu
    FROM dbo.vw_SiparisListesi
    ORDER BY siparisID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisOlustur
    @MusteriID int,
    @SiparisDurumu varchar(50) = NULL,
    @KargoDurumu varchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @MusteriID IS NULL OR @MusteriID <= 0
        THROW 50036, 'Gecerli bir musteri secilmedi.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.musteri WITH (UPDLOCK, HOLDLOCK)
            WHERE musteriID = @MusteriID
        )
            THROW 50037, 'Musteri bulunamadi.', 1;

        INSERT INTO dbo.siparis (musteriID, toplamtutar, siparisdurumu, kargodurumu)
        VALUES (
            @MusteriID,
            0,
            COALESCE(NULLIF(LTRIM(RTRIM(@SiparisDurumu)), ''), 'Alindi'),
            COALESCE(NULLIF(LTRIM(RTRIM(@KargoDurumu)), ''), 'HAZIRLANIYOR')
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetayEkle
    @SiparisID int,
    @UrunID int,
    @Adet nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @AdetInt int = TRY_CONVERT(int, @Adet);
    DECLARE @BirimFiyat decimal(10,2);
    DECLARE @StokMiktari int;

    IF @SiparisID IS NULL OR @SiparisID <= 0
        THROW 50038, 'Gecerli bir siparis secilmedi.', 1;

    IF @UrunID IS NULL OR @UrunID <= 0
        THROW 50039, 'Gecerli bir urun secilmedi.', 1;

    IF @AdetInt IS NULL OR @AdetInt <= 0
        THROW 50040, 'Adet pozitif bir sayi olmali.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.siparis WITH (UPDLOCK, HOLDLOCK)
            WHERE siparisID = @SiparisID
        )
            THROW 50041, 'Siparis bulunamadi.', 1;

        SELECT
            @BirimFiyat = fiyat,
            @StokMiktari = stokmiktari
        FROM dbo.urun WITH (UPDLOCK, HOLDLOCK)
        WHERE urunID = @UrunID;

        IF @BirimFiyat IS NULL
            THROW 50042, 'Urun bulunamadi.', 1;

        IF @StokMiktari < @AdetInt
            THROW 50043, 'Yeterli stok yok.', 1;

        INSERT INTO dbo.siparis_detay (siparisID, urunID, adet, birimfiyat)
        VALUES (@SiparisID, @UrunID, @AdetInt, @BirimFiyat);

        UPDATE dbo.urun
        SET stokmiktari = stokmiktari - @AdetInt
        WHERE urunID = @UrunID;

        UPDATE dbo.siparis
        SET toplamtutar = (
            SELECT COALESCE(SUM(adet * birimfiyat), 0)
            FROM dbo.siparis_detay
            WHERE siparisID = @SiparisID
        )
        WHERE siparisID = @SiparisID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisDurumuGuncelle
    @SiparisID int,
    @SiparisDurumu varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @SiparisDurumuTrim varchar(50) = NULLIF(LTRIM(RTRIM(@SiparisDurumu)), '');

    IF @SiparisID IS NULL OR @SiparisID <= 0
        THROW 50044, 'Gecerli bir siparis secilmedi.', 1;

    IF @SiparisDurumuTrim IS NULL
        THROW 50045, 'Siparis durumu bos olamaz.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.siparis WITH (UPDLOCK, HOLDLOCK)
        SET siparisdurumu = @SiparisDurumuTrim
        WHERE siparisID = @SiparisID;

        IF @@ROWCOUNT = 0
            THROW 50046, 'Siparis bulunamadi.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KargoDurumuGuncelle
    @SiparisID int,
    @KargoDurumu varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @KargoDurumuTrim varchar(50) = NULLIF(LTRIM(RTRIM(@KargoDurumu)), '');

    IF @SiparisID IS NULL OR @SiparisID <= 0
        THROW 50047, 'Gecerli bir siparis secilmedi.', 1;

    IF @KargoDurumuTrim IS NULL
        THROW 50048, 'Kargo durumu bos olamaz.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.siparis WITH (UPDLOCK, HOLDLOCK)
        SET kargodurumu = @KargoDurumuTrim
        WHERE siparisID = @SiparisID;

        IF @@ROWCOUNT = 0
            THROW 50049, 'Siparis bulunamadi.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_OdemeListesiGetir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT odemeID, siparisID, odemetarihi, OdemeTutari
    FROM dbo.vw_OdemeListesi
    ORDER BY odemeID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_OdemeEkle
    @SiparisID int,
    @OdemeTarihi datetime = NULL,
    @OdemeTutari nvarchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @OdemeDecimal decimal(10,2) = TRY_CONVERT(decimal(10,2), REPLACE(@OdemeTutari, ',', '.'));

    IF @SiparisID IS NULL OR @SiparisID <= 0
        THROW 50050, 'Gecerli bir siparis secilmedi.', 1;

    IF @OdemeDecimal IS NULL OR @OdemeDecimal <= 0
        THROW 50051, 'Odeme tutari pozitif bir sayi olmali.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.siparis WITH (UPDLOCK, HOLDLOCK)
            WHERE siparisID = @SiparisID
        )
            THROW 50052, 'Siparis bulunamadi.', 1;

        INSERT INTO dbo.odeme (siparisID, odemetarihi, OdemeTutari)
        VALUES (@SiparisID, COALESCE(@OdemeTarihi, GETDATE()), @OdemeDecimal);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_OdemeGuncelle
    @OdemeID int,
    @SiparisID int,
    @OdemeTutari nvarchar(50),
    @OdemeTarihi datetime
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @OdemeDecimal decimal(10,2) = TRY_CONVERT(decimal(10,2), REPLACE(@OdemeTutari, ',', '.'));

    IF @OdemeID IS NULL OR @OdemeID <= 0
        THROW 50053, 'Gecerli bir odeme secilmedi.', 1;

    IF @SiparisID IS NULL OR @SiparisID <= 0
        THROW 50054, 'Gecerli bir siparis secilmedi.', 1;

    IF @OdemeDecimal IS NULL OR @OdemeDecimal <= 0
        THROW 50055, 'Odeme tutari pozitif bir sayi olmali.', 1;

    IF @OdemeTarihi IS NULL
        THROW 50056, 'Odeme tarihi bos olamaz.', 1;

    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.siparis WITH (UPDLOCK, HOLDLOCK)
            WHERE siparisID = @SiparisID
        )
            THROW 50057, 'Siparis bulunamadi.', 1;

        UPDATE dbo.odeme WITH (UPDLOCK, HOLDLOCK)
        SET
            siparisID = @SiparisID,
            odemetarihi = @OdemeTarihi,
            OdemeTutari = @OdemeDecimal
        WHERE odemeID = @OdemeID;

        IF @@ROWCOUNT = 0
            THROW 50058, 'Odeme bulunamadi.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisRaporuGetir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT siparisID, MusteriAdi, siparistarihi, siparisdurumu, kargodurumu, toplamtutar, ToplamUrunAdedi
    FROM dbo.vw_SiparisRaporu
    ORDER BY siparisID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_StokRaporuGetir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT urunID, urunadi, kategoriadi, fiyat, stokmiktari
    FROM dbo.vw_StokRaporu
    ORDER BY stokmiktari, urunadi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_OdemeRaporuGetir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT odemeID, siparisID, MusteriAdi, odemetarihi, OdemeTutari, SiparisToplamTutari
    FROM dbo.vw_OdemeRaporu
    ORDER BY odemeID DESC;
END
GO
