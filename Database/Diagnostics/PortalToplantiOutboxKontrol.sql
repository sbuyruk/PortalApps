-- 20261223 geçişinden sonra, TSKGV_Connection veritabanında. Salt okunur.
-- Gövde, plan, alıcı, konu ve kullanıcı bilgileri sonuçlara taşınmaz.
SET NOCOUNT ON;
SELECT DB_NAME() AS Veritabani, SYSUTCDATETIME() AS SimdiUtc;

SELECT SourceApp,MessageKind,Status,COUNT_BIG(*) AS Adet,MIN(CreatedUtc) AS EnEskiKayitUtc
FROM dbo.PortalToplantiOutbox_Table
GROUP BY SourceApp,MessageKind,Status
ORDER BY SourceApp,MessageKind,Status;

SELECT Id,OperationId,SourceApp,MessageKind,MeetingId,Topic,BatchId,DependsOnOutboxId,
       Status,AttemptCount,StopRequested,CreatedUtc,UpdatedUtc,NextAttemptUtc,LeaseUntilUtc,SentUtc,LastError
FROM dbo.PortalToplantiOutbox_Table
WHERE Status NOT IN ('Sent','Cancelled')
ORDER BY Id;

-- Normal durumda boş olmalı. Aktif işlemler için kontrolden önce turun bitmesini bekleyin.
SELECT Q.Id,Q.OperationId,Q.Status,X.Sorun
FROM dbo.PortalToplantiOutbox_Table Q
LEFT JOIN dbo.PortalToplantiDelivery_Table D ON D.OutboxId=Q.Id AND D.Recipient=Q.Recipient
LEFT JOIN dbo.PortalToplantiOutbox_Table P ON P.Id=Q.DependsOnOutboxId AND P.Id<Q.Id
    AND P.SourceApp=Q.SourceApp AND P.MessageKind=Q.MessageKind AND P.BatchId=Q.BatchId AND P.Recipient=Q.Recipient
LEFT JOIN dbo.PortalToplantiDelivery_Table PD ON PD.OutboxId=P.Id AND PD.Recipient=P.Recipient
CROSS APPLY (SELECT CASE
    WHEN NOT ((Q.SourceApp COLLATE Latin1_General_100_BIN2='PortalApps' AND DATALENGTH(Q.SourceApp)=10
               AND Q.MessageKind COLLATE Latin1_General_100_BIN2='Meeting' AND DATALENGTH(Q.MessageKind)=7)
           OR (Q.SourceApp COLLATE Latin1_General_100_BIN2='JENGA' AND DATALENGTH(Q.SourceApp)=5
               AND Q.MessageKind COLLATE Latin1_General_100_BIN2='HtmlEmail' AND DATALENGTH(Q.MessageKind)=9))
        THEN N'Beklenmeyen kaynak veya tür'
    WHEN Q.Status='Processing' AND (Q.LeaseId IS NULL OR Q.LeaseUntilUtc IS NULL OR Q.LeaseUntilUtc<=SYSUTCDATETIME())
        THEN N'Eksik veya süresi dolmuş işleme hakkı'
    WHEN Q.Status<>'Processing' AND (Q.LeaseId IS NOT NULL OR Q.LeaseUntilUtc IS NOT NULL)
        THEN N'İşlem dışında kilit var'
    WHEN Q.AttemptCount>8 THEN N'Deneme sınırı aşılmış'
    WHEN Q.Status='Sent' AND (Q.SentUtc IS NULL OR Q.LastError IS NOT NULL) THEN N'Gönderim sonucu tutarsız'
    WHEN Q.MessageKind='Meeting' AND Q.MeetingId IS NULL THEN N'Toplantı kimliği yok'
    WHEN Q.MessageKind='HtmlEmail' THEN CASE
        WHEN Q.MeetingId IS NOT NULL OR Q.DeliveryPlan IS NOT NULL OR Q.Recipient IS NULL OR Q.Subject IS NULL
            THEN N'HTML kayıt biçimi hatalı'
        WHEN Q.Status='Sent' AND (D.OutboxId IS NULL OR Q.SentUtc<>D.SentUtc) THEN N'Teslim kaydı eksik veya tarih farklı'
        WHEN Q.Status<>'Sent' AND D.OutboxId IS NOT NULL THEN N'Teslim sonucu uzlaştırılmalı'
        WHEN EXISTS (SELECT 1 FROM dbo.PortalToplantiDelivery_Table T WHERE T.OutboxId=Q.Id AND T.Recipient<>Q.Recipient)
            THEN N'Farklı alıcıya teslim var'
        WHEN Q.Status IN ('Sent','Cancelled') AND DATALENGTH(Q.Payload)<>0 THEN N'Gövde temizlenmemiş'
        WHEN Q.Status NOT IN ('Sent','Cancelled') AND DATALENGTH(Q.Payload)=0 THEN N'Gövde eksik'
        WHEN Q.Status='Waiting' AND (P.Id IS NULL OR Q.StopRequested=1 OR P.Status IN ('Sent','Failed','Cancelled'))
            THEN N'Üst kayıt veya bekleme durumu incelenmeli'
        WHEN Q.DependsOnOutboxId IS NOT NULL AND Q.Status NOT IN ('Waiting','Cancelled')
            AND (P.Id IS NULL OR P.Status<>'Sent' OR PD.OutboxId IS NULL) THEN N'Üst teslim onaylanmamış'
        WHEN Q.Status='Pending' AND Q.StopRequested=1 THEN N'Durdurma talebi bekliyor'
        END
    END AS Sorun) X
WHERE X.Sorun IS NOT NULL
ORDER BY Q.Id;

-- Manuel tekrar örneği yalnızca toplantılar için. Yeni davetlerin sırasını önce inceleyin.
-- JENGA tekrarları kendi yönetim ekranından yapılır. Teslim kayıtları korunur.
-- DECLARE @Id int = /* İncelenen toplantı bildirimi */;
-- UPDATE dbo.PortalToplantiOutbox_Table SET Status='Pending',AttemptCount=0,
--   NextAttemptUtc=SYSUTCDATETIME(),UpdatedUtc=SYSUTCDATETIME(),LastError=NULL,LeaseId=NULL,LeaseUntilUtc=NULL
-- WHERE Id=@Id AND SourceApp='PortalApps' AND MessageKind='Meeting' AND Status='Failed' AND StopRequested=0;
