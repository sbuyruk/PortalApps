-- TBYS sürümünü yayımlamadan önce PortalApps veritabanında çalıştırın.
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Tasinmaz_Table', N'U') IS NULL
        THROW 50001, N'Taşınmaz tablosu bulunamadı. Hedef veritabanını kontrol ediniz.', 1;

    IF OBJECT_ID(N'dbo.TasinmazKaynakHedef_Table', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.TasinmazKaynakHedef_Table
        (
            Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TasinmazKaynakHedef PRIMARY KEY,
            KaynakTasinmazId int NOT NULL REFERENCES dbo.Tasinmaz_Table(Id),
            HedefTasinmazId int NOT NULL REFERENCES dbo.Tasinmaz_Table(Id),
            HedefSiraNo int NOT NULL,
            CikarmaSebebi nvarchar(255) NOT NULL,
            CONSTRAINT UQ_TasinmazKaynakHedef_Cift UNIQUE (KaynakTasinmazId, HedefTasinmazId),
            CONSTRAINT UQ_TasinmazKaynakHedef_Sira UNIQUE (KaynakTasinmazId, HedefSiraNo),
            CONSTRAINT CK_TasinmazKaynakHedef_Farkli CHECK (KaynakTasinmazId <> HedefTasinmazId),
            CONSTRAINT CK_TasinmazKaynakHedef_Sira CHECK (HedefSiraNo > 0 AND (CikarmaSebebi <> N'Tevhit' OR HedefSiraNo = 1))
        );

        CREATE INDEX IX_TasinmazKaynakHedef_Hedef ON dbo.TasinmazKaynakHedef_Table(HedefTasinmazId, KaynakTasinmazId);
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
