-- TBYS sürümünü yayımlamadan önce PortalApps veritabanında çalıştırın.
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Tasinmaz_Table', N'U') IS NULL
        THROW 50001, N'Taşınmaz tablosu bulunamadı. Hedef veritabanını kontrol ediniz.', 1;

    IF OBJECT_ID(N'dbo.TasinmazKaynakHedef_Table', N'U') IS NULL
    BEGIN
        CREATE TABLE [dbo].[TasinmazKaynakHedef_Table]
        (
            [Id] [int] IDENTITY(1,1) NOT NULL,
            [KaynakTasinmazId] [int] NOT NULL REFERENCES dbo.Tasinmaz_Table(Id),
            [HedefTasinmazId] [int] NOT NULL REFERENCES dbo.Tasinmaz_Table(Id),
            [HedefSiraNo] [int] NOT NULL,
            [CikarmaSebebi] [nvarchar](255) NOT NULL,
            [Olusturan] [nvarchar](50) NULL,
            [OlusturmaTarihi] [datetime] NULL,
            [Degistiren] [nvarchar](50) NULL,
            [DegistirmeTarihi] [datetime] NULL,
            [Aciklama] [nvarchar](max) NULL,
            CONSTRAINT [PK_TasinmazKaynakHedef_Table] PRIMARY KEY CLUSTERED ([Id] ASC)
                WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF,
                      ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
            CONSTRAINT UQ_TasinmazKaynakHedef_Cift UNIQUE (KaynakTasinmazId, HedefTasinmazId),
            CONSTRAINT UQ_TasinmazKaynakHedef_Sira UNIQUE (KaynakTasinmazId, HedefSiraNo),
            CONSTRAINT CK_TasinmazKaynakHedef_Farkli CHECK (KaynakTasinmazId <> HedefTasinmazId),
            CONSTRAINT CK_TasinmazKaynakHedef_Sira CHECK (HedefSiraNo > 0 AND (CikarmaSebebi <> N'Tevhit' OR HedefSiraNo = 1))
        ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

        CREATE INDEX IX_TasinmazKaynakHedef_Hedef ON dbo.TasinmazKaynakHedef_Table(HedefTasinmazId, KaynakTasinmazId);
    END
    ELSE
    BEGIN
        -- İlk sürümle kaydedilmiş ilişkilerde bilinmeyen geçmiş bilgiler NULL kalır.
        IF COL_LENGTH(N'dbo.TasinmazKaynakHedef_Table', N'Olusturan') IS NULL
            ALTER TABLE dbo.TasinmazKaynakHedef_Table ADD [Olusturan] [nvarchar](50) NULL;
        IF COL_LENGTH(N'dbo.TasinmazKaynakHedef_Table', N'OlusturmaTarihi') IS NULL
            ALTER TABLE dbo.TasinmazKaynakHedef_Table ADD [OlusturmaTarihi] [datetime] NULL;
        IF COL_LENGTH(N'dbo.TasinmazKaynakHedef_Table', N'Degistiren') IS NULL
            ALTER TABLE dbo.TasinmazKaynakHedef_Table ADD [Degistiren] [nvarchar](50) NULL;
        IF COL_LENGTH(N'dbo.TasinmazKaynakHedef_Table', N'DegistirmeTarihi') IS NULL
            ALTER TABLE dbo.TasinmazKaynakHedef_Table ADD [DegistirmeTarihi] [datetime] NULL;
        IF COL_LENGTH(N'dbo.TasinmazKaynakHedef_Table', N'Aciklama') IS NULL
            ALTER TABLE dbo.TasinmazKaynakHedef_Table ADD [Aciklama] [nvarchar](max) NULL;

        IF EXISTS (SELECT 1 FROM sys.key_constraints
                   WHERE parent_object_id = OBJECT_ID(N'dbo.TasinmazKaynakHedef_Table')
                     AND name = N'PK_TasinmazKaynakHedef' AND type = 'PK')
            EXEC sys.sp_rename @objname = N'dbo.PK_TasinmazKaynakHedef',
                               @newname = N'PK_TasinmazKaynakHedef_Table', @objtype = N'OBJECT';
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
