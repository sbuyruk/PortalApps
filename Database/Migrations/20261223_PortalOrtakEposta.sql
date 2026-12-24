-- Önce tüm göndericileri durdurun ve yedek alın. Ön koşul: 20261026_PortalToplantiOutbox.sql.
SET XACT_ABORT ON;
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @q int = OBJECT_ID(N'dbo.PortalToplantiOutbox_Table', N'U'),
            @d int = OBJECT_ID(N'dbo.PortalToplantiDelivery_Table', N'U');
    IF @q IS NULL OR @d IS NULL
        THROW 50001, N'Kuyruk veya teslim tablosu eksik. Veritabanını ve 20261026 geçişini kontrol edin.', 1;

    -- Uzunluklar bayt cinsinden. Yeni alanlar ya hep birlikte bulunmalı ya da hiç bulunmamalı.
    DECLARE @columns TABLE (obj int, col sysname, typ sysname, bytes int, nullable bit, added bit);
    INSERT @columns VALUES
        (@q,'Id','int',4,0,0), (@q,'MeetingId','int',4,NULL,0),
        (@q,'Payload','nvarchar',-1,0,0), (@q,'DeliveryPlan','nvarchar',-1,1,0),
        (@q,'CreatedUtc','datetime2',7,0,0), (@q,'NextAttemptUtc','datetime2',7,0,0),
        (@q,'Status','varchar',16,0,0), (@q,'AttemptCount','int',4,0,0),
        (@q,'LeaseId','uniqueidentifier',16,1,0), (@q,'LeaseUntilUtc','datetime2',7,1,0),
        (@q,'SentUtc','datetime2',7,1,0), (@q,'LastError','nvarchar',4000,1,0),
        (@q,'UserLogin','nvarchar',512,0,0), (@q,'WebPart','nvarchar',512,0,0),
        (@q,'PagePath','nvarchar',2048,0,0), (@q,'OperationId','uniqueidentifier',16,0,0),
        (@d,'OutboxId','int',4,0,0), (@d,'Recipient','nvarchar',640,0,0), (@d,'SentUtc','datetime2',7,0,0),
        (@q,'SourceApp','varchar',32,0,1), (@q,'MessageKind','varchar',32,0,1),
        (@q,'Topic','nvarchar',160,1,1), (@q,'BatchId','int',4,1,1),
        (@q,'Recipient','nvarchar',640,1,1), (@q,'RecipientName','nvarchar',1024,1,1),
        (@q,'Subject','nvarchar',1000,1,1), (@q,'UpdatedUtc','datetime2',7,0,1),
        (@q,'StopRequested','bit',1,0,1), (@q,'DependsOnOutboxId','int',4,1,1);

    DECLARE @upgrade bit = CASE WHEN EXISTS
        (SELECT 1 FROM @columns v JOIN sys.columns c ON c.object_id=v.obj AND c.name=v.col WHERE v.added=1)
        THEN 0 ELSE 1 END;
    DECLARE @problem nvarchar(2048);
    SELECT TOP (1) @problem = N'Eksik veya uyumsuz sütun: ' + OBJECT_NAME(v.obj) + N'.' + v.col
    FROM @columns v LEFT JOIN sys.columns c ON c.object_id=v.obj AND c.name=v.col
    WHERE (v.added=0 OR @upgrade=0) AND
        (c.column_id IS NULL OR TYPE_NAME(c.user_type_id)<>v.typ OR c.max_length<>v.bytes
         OR c.is_nullable<>v.nullable OR c.is_computed=1
         OR (v.col='Id' AND c.is_identity=0)
         OR (v.col='MeetingId' AND c.is_nullable<>1-@upgrade)
         OR (v.typ='datetime2' AND c.scale<>3)
         OR (v.col='Recipient' AND c.collation_name<>'Latin1_General_100_CI_AS'));
    IF @problem IS NOT NULL THROW 50002, @problem, 1;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes i WHERE object_id=@q AND is_primary_key=1 AND is_disabled=0
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,1)='Id'
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,2) IS NULL)
       OR NOT EXISTS (SELECT 1 FROM sys.indexes i WHERE object_id=@d AND is_primary_key=1 AND is_disabled=0
        AND INDEX_COL('dbo.PortalToplantiDelivery_Table',index_id,1)='OutboxId'
        AND INDEX_COL('dbo.PortalToplantiDelivery_Table',index_id,2)='Recipient'
        AND INDEX_COL('dbo.PortalToplantiDelivery_Table',index_id,3) IS NULL)
        THROW 50003, N'Kuyruk veya teslim birincil anahtarı uyumsuz.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys f JOIN sys.foreign_key_columns k ON k.constraint_object_id=f.object_id
        WHERE f.parent_object_id=@d AND f.referenced_object_id=@q AND f.is_disabled=0 AND f.is_not_trusted=0
        AND f.delete_referential_action=0 AND COL_NAME(@d,k.parent_column_id)='OutboxId'
        AND COL_NAME(@q,k.referenced_column_id)='Id')
        THROW 50004, N'Teslim kaydının kuyruk bağlantısı eksik veya uyumsuz.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=@q
        AND name='CK_PortalToplantiOutbox_Attempts' AND is_disabled=0 AND is_not_trusted=0
        AND REPLACE(REPLACE(REPLACE(definition,'(',''),')',''),' ','')='[AttemptCount]>=0')
        THROW 50005, N'Deneme sayısı kısıtı eksik veya uyumsuz.', 1;

    -- SQL Server IN ifadesini OR dizisi olarak saklayabilir. Başka bir durum kısıtı bırakmayın.
    DECLARE @status nvarchar(max);
    SELECT @status=definition FROM sys.check_constraints WHERE parent_object_id=@q
        AND name='CK_PortalToplantiOutbox_Status' AND is_disabled=0 AND is_not_trusted=0;
    SET @status=REPLACE(REPLACE(REPLACE(@status,'(',''),')',''),' ','');
    SET @status=REPLACE(@status,'[Status]=','');
    SET @status=REPLACE(@status,'OR',',');
    DECLARE @values nvarchar(max)=REPLACE(@status,'[Status]IN','');
    IF @values IS NULL OR @values NOT LIKE '%''Pending''%' OR @values NOT LIKE '%''Processing''%'
        OR @values NOT LIKE '%''Sent''%' OR @values NOT LIKE '%''Failed''%'
        OR (@upgrade=0 AND (@values NOT LIKE '%''Waiting''%' OR @values NOT LIKE '%''Cancelled''%'))
        OR LEN(@values)<>LEN('''Pending'',''Processing'',''Sent'',''Failed''')
            + CASE WHEN @upgrade=0 THEN LEN(',''Cancelled'',''Waiting''') ELSE 0 END
        OR EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=@q
            AND name<>'CK_PortalToplantiOutbox_Status' AND definition LIKE '%Status%')
        THROW 50006, N'Durum kısıtı eksik, uyumsuz veya birden fazla.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes i WHERE object_id=@q AND name='IX_PortalToplantiOutbox_Due'
        AND type=2 AND is_unique=0 AND is_disabled=0 AND has_filter=0
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,1)='Status'
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,2)='NextAttemptUtc'
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,3)='Id'
        AND (SELECT COUNT(*) FROM sys.index_columns WHERE object_id=@q AND index_id=i.index_id)=5
        AND (SELECT COUNT(*) FROM sys.index_columns WHERE object_id=@q AND index_id=i.index_id
            AND is_included_column=1 AND COL_NAME(@q,column_id) IN ('LeaseUntilUtc','MeetingId'))=2)
      OR NOT EXISTS (SELECT 1 FROM sys.indexes i WHERE object_id=@q AND name='IX_PortalToplantiOutbox_Meeting'
        AND type=2 AND is_unique=0 AND is_disabled=0 AND has_filter=0
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,1)='MeetingId'
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,2)='Id'
        AND (SELECT COUNT(*) FROM sys.index_columns WHERE object_id=@q AND index_id=i.index_id)=3
        AND EXISTS (SELECT 1 FROM sys.index_columns WHERE object_id=@q AND index_id=i.index_id
            AND is_included_column=1 AND COL_NAME(@q,column_id)='Status'))
        THROW 50007, N'Toplantı veya bekleme indeksi 20261026 sürümüyle uyumlu değil.', 1;

    IF @upgrade=1
    BEGIN
        -- Yalnızca ilk geçişteki iki standart indeksi yeniden oluştur.
        EXEC sys.sp_executesql N'
            DROP INDEX IX_PortalToplantiOutbox_Due ON dbo.PortalToplantiOutbox_Table;
            DROP INDEX IX_PortalToplantiOutbox_Meeting ON dbo.PortalToplantiOutbox_Table;
            ALTER TABLE dbo.PortalToplantiOutbox_Table ALTER COLUMN MeetingId int NULL;
            CREATE INDEX IX_PortalToplantiOutbox_Due ON dbo.PortalToplantiOutbox_Table(Status,NextAttemptUtc,Id)
                INCLUDE (LeaseUntilUtc,MeetingId);
            CREATE INDEX IX_PortalToplantiOutbox_Meeting ON dbo.PortalToplantiOutbox_Table(MeetingId,Id) INCLUDE (Status);

            ALTER TABLE dbo.PortalToplantiOutbox_Table ADD
                SourceApp varchar(32) NOT NULL CONSTRAINT DF_PortalToplantiOutbox_SourceApp DEFAULT ''PortalApps'',
                MessageKind varchar(32) NOT NULL CONSTRAINT DF_PortalToplantiOutbox_MessageKind DEFAULT ''Meeting'',
                Topic nvarchar(80) NULL,
                BatchId int NULL,
                Recipient nvarchar(320) COLLATE Latin1_General_100_CI_AS NULL,
                RecipientName nvarchar(512) NULL,
                Subject nvarchar(500) NULL,
                UpdatedUtc datetime2(3) NULL,
                StopRequested bit NOT NULL CONSTRAINT DF_PortalToplantiOutbox_StopRequested DEFAULT 0,
                DependsOnOutboxId int NULL;';

        EXEC sys.sp_executesql N'
            UPDATE dbo.PortalToplantiOutbox_Table SET UpdatedUtc=COALESCE(SentUtc,CreatedUtc) WHERE UpdatedUtc IS NULL;
            ALTER TABLE dbo.PortalToplantiOutbox_Table ALTER COLUMN UpdatedUtc datetime2(3) NOT NULL;
            ALTER TABLE dbo.PortalToplantiOutbox_Table ADD CONSTRAINT DF_PortalToplantiOutbox_UpdatedUtc
                DEFAULT SYSUTCDATETIME() FOR UpdatedUtc;
            ALTER TABLE dbo.PortalToplantiOutbox_Table DROP CONSTRAINT CK_PortalToplantiOutbox_Status;
            ALTER TABLE dbo.PortalToplantiOutbox_Table WITH CHECK ADD CONSTRAINT CK_PortalToplantiOutbox_Status
                CHECK (Status IN (''Pending'',''Processing'',''Sent'',''Failed'',''Cancelled'',''Waiting''));
            ALTER TABLE dbo.PortalToplantiOutbox_Table WITH CHECK ADD CONSTRAINT FK_PortalToplantiOutbox_DependsOn
                FOREIGN KEY (DependsOnOutboxId) REFERENCES dbo.PortalToplantiOutbox_Table(Id) ON DELETE NO ACTION;
            CREATE INDEX IX_PortalToplantiOutbox_DependsOn ON dbo.PortalToplantiOutbox_Table(DependsOnOutboxId,Status)
                WHERE DependsOnOutboxId IS NOT NULL;
            CREATE UNIQUE INDEX UX_PortalToplantiOutbox_HtmlEmail ON dbo.PortalToplantiOutbox_Table
                (SourceApp,MessageKind,Topic,BatchId,Recipient)
                WHERE BatchId IS NOT NULL AND MessageKind = ''HtmlEmail'';';
    END;

    IF (SELECT COUNT(*) FROM sys.default_constraints dc JOIN sys.columns c
        ON c.object_id=dc.parent_object_id AND c.column_id=dc.parent_column_id
        CROSS APPLY (SELECT REPLACE(REPLACE(dc.definition,'(',''),')','') AS expr) x
        WHERE c.object_id=@q AND
        ((c.name='SourceApp' AND x.expr COLLATE Latin1_General_100_BIN2='''PortalApps''')
          OR (c.name='MessageKind' AND x.expr COLLATE Latin1_General_100_BIN2='''Meeting''')
          OR (c.name='UpdatedUtc' AND x.expr COLLATE Latin1_General_100_CI_AS='SYSUTCDATETIME')
          OR (c.name='StopRequested' AND x.expr='0')))<>4
        THROW 50008, N'Ortak kuyruk varsayılanları uyumsuz.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys f JOIN sys.foreign_key_columns k ON k.constraint_object_id=f.object_id
        WHERE f.parent_object_id=@q AND f.referenced_object_id=@q AND f.is_disabled=0 AND f.is_not_trusted=0
        AND f.delete_referential_action=0 AND COL_NAME(@q,k.parent_column_id)='DependsOnOutboxId'
        AND COL_NAME(@q,k.referenced_column_id)='Id')
      OR NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=@q AND name='IX_PortalToplantiOutbox_DependsOn'
        AND is_disabled=0 AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,1)='DependsOnOutboxId'
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,2)='Status')
        THROW 50009, N'Üst kayıt bağlantısı veya indeksi uyumsuz.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes ux WHERE object_id=@q AND name='UX_PortalToplantiOutbox_HtmlEmail'
        AND is_disabled=0 AND is_unique=1 AND has_filter=1 AND ignore_dup_key=0
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,1)='SourceApp'
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,2)='MessageKind'
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,3)='Topic'
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,4)='BatchId'
        AND INDEX_COL('dbo.PortalToplantiOutbox_Table',index_id,5)='Recipient'
        AND NOT EXISTS (SELECT 1 FROM sys.index_columns k WHERE k.object_id=@q
            AND k.index_id=ux.index_id AND k.key_ordinal>5)
        AND REPLACE(REPLACE(REPLACE(filter_definition,'(',''),')',''),' ','') COLLATE Latin1_General_100_BIN2
            IN ('[BatchId]ISNOTNULLAND[MessageKind]=''HtmlEmail''','[MessageKind]=''HtmlEmail''AND[BatchId]ISNOTNULL'))
        THROW 50010, N'HTML e-posta benzersizlik indeksi veya filtresi uyumsuz.', 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
