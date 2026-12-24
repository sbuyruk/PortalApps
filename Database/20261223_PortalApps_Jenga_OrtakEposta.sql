/*
    PortalApps ve JENGA | Ortak e-posta kuyruğu | 23.12.2026
    Mevcut toplantı, fazla mesai ve yetkilendirme tablolarını kullanan ortak veritabanı içindir.
    Dosya tüm değişiklikleri tek işlemde uygular. SQL hatasında işlem geri alınır.
    Kaynak betikleri ayrıca çalıştırmanız gerekmez. SQLCMD modu gerekmez.

    1. Eski göndericileri durdurun, süren işlemlerin bitmesini bekleyin ve yedek alın.
    2. SSMS'te ortak veritabanını seçip dosyanın tamamını tek seferde çalıştırın.
       Sonuçlarda geçişin tamamlandığını doğrulayın. Sorun sütunundaki bulguları
       yayından önce inceleyin. Bu liste bilgilendirme amaçlıdır ve işlemi durdurmaz.
    3. Portal_WebParts.wsp paketini dağıtın. SPTimerV4 hizmetini yeniden başlatın.
       PortalApps Toplantı Bildirimleri özelliğini tek web uygulamasında etkinleştirin.
       ULS'de QueueVersion=20261223 değerini doğrulayın. Testte dışarıya posta iletmeyen
       bir SMTP yakalayıcı ile toplantı ve HTML gönderimini kontrol edin.
    4. Yeni göndericiyi doğruladıktan sonra JENGA'yı yayımlayın ve /admin/email-queue
       ekranını kontrol edin. HTML kayıtları varken eski göndericiyi tekrar açmayın.
*/

IF @@TRANCOUNT <> 0 OR (@@OPTIONS & 2) = 2
BEGIN
    RAISERROR(N'Bu dosyayı açık işlem bulunmayan, otomatik kaydetme modundaki yeni bir SSMS penceresinde çalıştırın.', 16, 1);
    RETURN;
END;

SET XACT_ABORT ON;
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

SELECT @@SERVERNAME AS Sunucu, DB_NAME() AS Veritabani;

IF OBJECT_ID(N'dbo.OvertimePeriod_Table',N'U') IS NULL
    OR OBJECT_ID(N'dbo.OvertimeEntry_Table',N'U') IS NULL
    OR OBJECT_ID(N'dbo.Auth_MenuItem_Table',N'U') IS NULL
    OR OBJECT_ID(N'dbo.Auth_Role_Table',N'U') IS NULL
    OR OBJECT_ID(N'dbo.Auth_RoleMenu_Table',N'U') IS NULL
    THROW 50101, N'JENGA fazla mesai veya yetkilendirme tabloları eksik. Ortak veritabanını kontrol edin.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. PortalApps / 20261223_PortalOrtakEposta.sql
    PRINT N'1/5  PortalApps ortak kuyruk geçişi';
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

    -- 2. PortalApps / PortalToplantiOutboxKontrol.sql
    -- Yeni sütunlar eklendikten sonra derlenmesi için ayrı sorgu olarak yürütülür.
    PRINT N'2/5  PortalApps kuyruk durumu ve tutarlılık kontrolü';
    EXEC sys.sp_executesql N'
        SELECT DB_NAME() AS Veritabani, SYSUTCDATETIME() AS SimdiUtc;

        SELECT SourceApp,MessageKind,Status,COUNT_BIG(*) AS Adet,MIN(CreatedUtc) AS EnEskiKayitUtc
        FROM dbo.PortalToplantiOutbox_Table
        GROUP BY SourceApp,MessageKind,Status
        ORDER BY SourceApp,MessageKind,Status;

        SELECT Id,OperationId,SourceApp,MessageKind,MeetingId,Topic,BatchId,DependsOnOutboxId,
               Status,AttemptCount,StopRequested,CreatedUtc,UpdatedUtc,NextAttemptUtc,LeaseUntilUtc,SentUtc,LastError
        FROM dbo.PortalToplantiOutbox_Table
        WHERE Status NOT IN (''Sent'',''Cancelled'')
        ORDER BY Id;

        -- Normal durumda boş olmalı. Aktif işlemler için kontrolden önce turun bitmesini bekleyin.
        SELECT Q.Id,Q.OperationId,Q.Status,X.Sorun
        FROM dbo.PortalToplantiOutbox_Table Q
        LEFT JOIN dbo.PortalToplantiDelivery_Table D ON D.OutboxId=Q.Id AND D.Recipient=Q.Recipient
        LEFT JOIN dbo.PortalToplantiOutbox_Table P ON P.Id=Q.DependsOnOutboxId AND P.Id<Q.Id
            AND P.SourceApp=Q.SourceApp AND P.MessageKind=Q.MessageKind AND P.BatchId=Q.BatchId AND P.Recipient=Q.Recipient
        LEFT JOIN dbo.PortalToplantiDelivery_Table PD ON PD.OutboxId=P.Id AND PD.Recipient=P.Recipient
        CROSS APPLY (SELECT CASE
            WHEN NOT ((Q.SourceApp COLLATE Latin1_General_100_BIN2=''PortalApps'' AND DATALENGTH(Q.SourceApp)=10
                       AND Q.MessageKind COLLATE Latin1_General_100_BIN2=''Meeting'' AND DATALENGTH(Q.MessageKind)=7)
                   OR (Q.SourceApp COLLATE Latin1_General_100_BIN2=''JENGA'' AND DATALENGTH(Q.SourceApp)=5
                       AND Q.MessageKind COLLATE Latin1_General_100_BIN2=''HtmlEmail'' AND DATALENGTH(Q.MessageKind)=9))
                THEN N''Beklenmeyen kaynak veya tür''
            WHEN Q.Status=''Processing'' AND (Q.LeaseId IS NULL OR Q.LeaseUntilUtc IS NULL OR Q.LeaseUntilUtc<=SYSUTCDATETIME())
                THEN N''Eksik veya süresi dolmuş işleme hakkı''
            WHEN Q.Status<>''Processing'' AND (Q.LeaseId IS NOT NULL OR Q.LeaseUntilUtc IS NOT NULL)
                THEN N''İşlem dışında kilit var''
            WHEN Q.AttemptCount>8 THEN N''Deneme sınırı aşılmış''
            WHEN Q.Status=''Sent'' AND (Q.SentUtc IS NULL OR Q.LastError IS NOT NULL) THEN N''Gönderim sonucu tutarsız''
            WHEN Q.MessageKind=''Meeting'' AND Q.MeetingId IS NULL THEN N''Toplantı kimliği yok''
            WHEN Q.MessageKind=''HtmlEmail'' THEN CASE
                WHEN Q.MeetingId IS NOT NULL OR Q.DeliveryPlan IS NOT NULL OR Q.Recipient IS NULL OR Q.Subject IS NULL
                    THEN N''HTML kayıt biçimi hatalı''
                WHEN Q.Status=''Sent'' AND (D.OutboxId IS NULL OR Q.SentUtc<>D.SentUtc) THEN N''Teslim kaydı eksik veya tarih farklı''
                WHEN Q.Status<>''Sent'' AND D.OutboxId IS NOT NULL THEN N''Teslim sonucu uzlaştırılmalı''
                WHEN EXISTS (SELECT 1 FROM dbo.PortalToplantiDelivery_Table T WHERE T.OutboxId=Q.Id AND T.Recipient<>Q.Recipient)
                    THEN N''Farklı alıcıya teslim var''
                WHEN Q.Status IN (''Sent'',''Cancelled'') AND DATALENGTH(Q.Payload)<>0 THEN N''Gövde temizlenmemiş''
                WHEN Q.Status NOT IN (''Sent'',''Cancelled'') AND DATALENGTH(Q.Payload)=0 THEN N''Gövde eksik''
                WHEN Q.Status=''Waiting'' AND (P.Id IS NULL OR Q.StopRequested=1 OR P.Status IN (''Sent'',''Failed'',''Cancelled''))
                    THEN N''Üst kayıt veya bekleme durumu incelenmeli''
                WHEN Q.DependsOnOutboxId IS NOT NULL AND Q.Status NOT IN (''Waiting'',''Cancelled'')
                    AND (P.Id IS NULL OR P.Status<>''Sent'' OR PD.OutboxId IS NULL) THEN N''Üst teslim onaylanmamış''
                WHEN Q.Status=''Pending'' AND Q.StopRequested=1 THEN N''Durdurma talebi bekliyor''
                END
            END AS Sorun) X
        WHERE X.Sorun IS NOT NULL
        ORDER BY Q.Id;';

    -- 3. JENGA / 2026-12-23-EmailQueue.sql
    PRINT N'3/5  JENGA ortak kuyruk şema kontrolü';
    DECLARE @Outbox int = OBJECT_ID(N'dbo.PortalToplantiOutbox_Table', N'U');
    DECLARE @Delivery int = OBJECT_ID(N'dbo.PortalToplantiDelivery_Table', N'U');
    IF @Outbox IS NULL OR @Delivery IS NULL
        THROW 50001, N'PortalApps ortak tabloları bulunamadı. Veritabanını ve PortalApps geçişini kontrol edin.', 1;

    -- Uzunluk karakter cinsindendir. -1 sınırsız metni belirtir.
    SELECT OBJECT_NAME(v.Tablo) AS Tablo, v.Alan, v.Tip, v.Uzunluk, v.BosOlabilir
    FROM (VALUES
        (@Outbox,'Id','int',NULL,0),
        (@Outbox,'MeetingId','int',NULL,1),
        (@Outbox,'Payload','nvarchar',-1,0),
        (@Outbox,'DeliveryPlan','nvarchar',-1,1),
        (@Outbox,'CreatedUtc','datetime2',NULL,0),
        (@Outbox,'NextAttemptUtc','datetime2',NULL,0),
        (@Outbox,'Status','varchar',16,0),
        (@Outbox,'AttemptCount','int',NULL,0),
        (@Outbox,'LeaseId','uniqueidentifier',NULL,1),
        (@Outbox,'LeaseUntilUtc','datetime2',NULL,1),
        (@Outbox,'SentUtc','datetime2',NULL,1),
        (@Outbox,'LastError','nvarchar',2000,1),
        (@Outbox,'UserLogin','nvarchar',256,0),
        (@Outbox,'WebPart','nvarchar',256,0),
        (@Outbox,'PagePath','nvarchar',1024,0),
        (@Outbox,'OperationId','uniqueidentifier',NULL,0),
        (@Outbox,'SourceApp','varchar',32,0),
        (@Outbox,'MessageKind','varchar',32,0),
        (@Outbox,'Topic','nvarchar',80,1),
        (@Outbox,'BatchId','int',NULL,1),
        (@Outbox,'Recipient','nvarchar',320,1),
        (@Outbox,'RecipientName','nvarchar',512,1),
        (@Outbox,'Subject','nvarchar',500,1),
        (@Outbox,'UpdatedUtc','datetime2',NULL,0),
        (@Outbox,'StopRequested','bit',NULL,0),
        (@Outbox,'DependsOnOutboxId','int',NULL,1),
        (@Delivery,'OutboxId','int',NULL,0),
        (@Delivery,'Recipient','nvarchar',320,0),
        (@Delivery,'SentUtc','datetime2',NULL,0)
    ) AS v(Tablo,Alan,Tip,Uzunluk,BosOlabilir)
    LEFT JOIN sys.columns c ON c.object_id = v.Tablo AND c.name = v.Alan
    WHERE c.column_id IS NULL OR TYPE_NAME(c.user_type_id) <> v.Tip OR c.is_nullable <> v.BosOlabilir
        OR (v.Tip = 'datetime2' AND c.scale <> 3)
        OR (v.Uzunluk IS NOT NULL AND c.max_length <> CASE WHEN v.Tip='nvarchar' AND v.Uzunluk>0 THEN 2*v.Uzunluk ELSE v.Uzunluk END)
        OR (v.Alan = 'Recipient' AND c.collation_name <> 'Latin1_General_100_CI_AS');
    IF @@ROWCOUNT > 0
        THROW 50002, N'PortalApps ortak posta şeması uyumsuz. Bu sürümü henüz yayımlamayın.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = @Outbox AND name = 'UX_PortalToplantiOutbox_HtmlEmail'
        AND is_unique = 1 AND has_filter = 1 AND is_disabled = 0)
        THROW 50003, N'Ortak kuyruk mükerrer alıcı denetimi eksik.', 1;
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = @Outbox AND is_disabled = 0
        AND definition LIKE '%Waiting%' AND definition LIKE '%Cancelled%' AND definition LIKE '%Processing%')
        THROW 50004, N'Ortak kuyruk durum kısıtı uyumsuz.', 1;

    -- JENGA / 2026-11-30-Overtime-EmailNotification.sql
    -- Eski kurulumlarda eksikse eklenir. Mevcut tercihlerin üzerine yazılmaz.
    IF COL_LENGTH(N'dbo.OvertimeEntry_Table', N'NotifyByEmail') IS NULL
        ALTER TABLE dbo.OvertimeEntry_Table ADD NotifyByEmail bit NOT NULL
            CONSTRAINT DF_OvertimeEntry_NotifyByEmail DEFAULT (1) WITH VALUES;

    -- 4. JENGA / 2026-12-23-Overtime-CollectionCancellation.sql
    PRINT N'4/5  Fazla mesai dönem iptali';
    ALTER TABLE dbo.OvertimePeriod_Table DROP CONSTRAINT IF EXISTS CK_OvertimePeriod_Status;
    ALTER TABLE dbo.OvertimePeriod_Table WITH CHECK ADD CONSTRAINT CK_OvertimePeriod_Status CHECK (Status BETWEEN 0 AND 3);

    -- 5. JENGA / 2026-12-23-EmailQueue-Menu.sql
    PRINT N'5/5  E-posta Kuyruğu menüsü ve rol bağlantısı';
    DECLARE @ParentId int, @MenuId int, @RoleId int;
    SELECT TOP (1) @ParentId = ParentId FROM dbo.Auth_MenuItem_Table
    WHERE Url IN (N'/admin/online', N'/admin/navigation-summary', N'/admin/switch-user')
      AND ParentId IS NOT NULL ORDER BY Id;
    IF @ParentId IS NULL
        SELECT TOP (1) @ParentId = Id FROM dbo.Auth_MenuItem_Table WHERE Title = N'Yetkilendirme' ORDER BY Id;
    IF @ParentId IS NULL
        THROW 50001, N'Yetkilendirme menüsü bulunamadı. Hedef veritabanını kontrol edin.', 1;

    SELECT TOP (1) @MenuId = Id FROM dbo.Auth_MenuItem_Table WITH (UPDLOCK,HOLDLOCK)
    WHERE Url = N'/admin/email-queue' ORDER BY Id;
    IF @MenuId IS NULL
    BEGIN
        INSERT dbo.Auth_MenuItem_Table(Title, ParentId, Url, DisplayOrder, IsVisible, Aciklama)
        VALUES(N'E-posta Kuyruğu', @ParentId, N'/admin/email-queue', 9, 1, N'E-posta gönderimlerini izle ve başarısız gönderimleri tekrarla');
        SET @MenuId = SCOPE_IDENTITY();
    END;

    SELECT TOP (1) @RoleId = Id FROM dbo.Auth_Role_Table WHERE Name = N'Sistem Yöneticisi' ORDER BY Id;
    IF @RoleId IS NULL
        PRINT N'Sistem Yöneticisi rolü bulunamadı. Menü erişimini Rol Yönetimi ekranından tanımlayın.';
    ELSE IF NOT EXISTS (SELECT 1 FROM dbo.Auth_RoleMenu_Table WHERE RoleId = @RoleId AND MenuId = @MenuId)
        INSERT dbo.Auth_RoleMenu_Table(RoleId, MenuId, Aciklama)
        VALUES(@RoleId, @MenuId, N'Sistem Yöneticisi -> E-posta Kuyruğu');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT N'PortalApps ve JENGA ortak e-posta geçişi tamamlandı. Kontrol sonuçlarını inceleyin. Önce PortalApps paketini yayımlayıp yeni göndericiyi doğrulayın, ardından JENGA’yı yayımlayın.' AS Sonuc,
       @MenuId AS MenuId,
       CASE WHEN @RoleId IS NULL THEN N'Sistem Yöneticisi rolü bulunamadı. Menü erişimini Rol Yönetimi ekranından tanımlayın.'
            ELSE N'Sistem Yöneticisi rolüyle menü bağlantısı mevcut.' END AS MenuErisimi;
