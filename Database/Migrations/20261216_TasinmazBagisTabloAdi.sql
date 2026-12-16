-- Hedef PortalApps veritabanında, güncel TBYS ve NBYS sürümüyle aynı yayında çalıştırın.
-- Ön kontrol: Database/Diagnostics/TasinmazBagisTabloAdiBagimliliklari.sql
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @KaynakId int = OBJECT_ID(N'dbo.Bagis_Table', N'U');
    DECLARE @HedefId int = OBJECT_ID(N'dbo.TasinmazBagis_Table');

    IF @KaynakId IS NULL AND OBJECT_ID(N'dbo.Bagis_Table') IS NULL
        AND OBJECT_ID(N'dbo.TasinmazBagis_Table', N'U') IS NOT NULL
    BEGIN
        COMMIT TRANSACTION;
        PRINT N'Taşınmaz bağış tablosu güncel adıyla zaten mevcut.';
        RETURN;
    END;

    IF @KaynakId IS NULL
        THROW 50001, N'dbo.Bagis_Table tablosu bulunamadı. Hedef veritabanını kontrol ediniz.', 1;
    IF @HedefId IS NOT NULL
        THROW 50002, N'dbo.TasinmazBagis_Table adı kullanımda. Ad değişikliği uygulanamadı.', 1;

    EXEC sys.sp_rename @objname = N'dbo.Bagis_Table', @newname = N'TasinmazBagis_Table', @objtype = N'OBJECT';

    IF ISNULL(OBJECT_ID(N'dbo.TasinmazBagis_Table', N'U'), -1) <> @KaynakId
        THROW 50003, N'Taşınmaz bağış tablosunun yeni adı doğrulanamadı.', 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
