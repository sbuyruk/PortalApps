using DAO.Ortak;
using System;
using System.Collections.Generic;
using System.Data;
using Utility.Logging;

namespace DAO.Repositories.Portal
{
    public sealed class PortalToplantiOutboxItem
    {
        public int Id { get; internal set; }
        public string SourceApp { get; internal set; }
        public string MessageKind { get; internal set; }
        public int? MeetingId { get; internal set; }
        public string Recipient { get; internal set; }
        public string Subject { get; internal set; }
        public bool AttemptsExhausted { get; internal set; }
        public string Payload { get; internal set; }
        public string DeliveryPlan { get; internal set; }
        public DateTime CreatedUtc { get; internal set; }
        public Guid Lease { get; internal set; }
        public PortalLogContext Context { get; internal set; }
    }

    public sealed class PortalToplantiOutboxRepository
    {
        private readonly string connectionString;
        public PortalToplantiOutboxRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString)) throw new ArgumentException("Bağlantı bilgisi gereklidir.", "connectionString");
            this.connectionString = connectionString;
        }

        // Enqueue participates in the meeting transaction; it never opens another connection.
        public static void Enqueue(int meetingId, string payload, PortalLogContext context, SqlTransactionContext transaction)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            var query = new SqlQuery(@"INSERT INTO dbo.PortalToplantiOutbox_Table
                (MeetingId,Payload,CreatedUtc,NextAttemptUtc,Status,AttemptCount,UserLogin,WebPart,PagePath,OperationId)
                VALUES (@MeetingId,@Payload,SYSUTCDATETIME(),SYSUTCDATETIME(),'Pending',0,@User,@WebPart,@Page,@Operation)");
            query.AddParameter("@MeetingId", meetingId); query.AddParameter("@Payload", payload);
            query.AddParameter("@User", context.UserLogin); query.AddParameter("@WebPart", context.WebPart);
            query.AddParameter("@Page", context.PagePath); query.AddParameter("@Operation", context.OperationId);
            if (new PortalSqlExecutor(context, "PortalToplantiOutboxRepository").Insert(query, transaction) <= 0)
                throw new InvalidOperationException("Toplantı bildirimi kuyruğa alınamadı.");
        }

        public PortalToplantiOutboxItem Claim()
        {
            using (var transaction = new SqlTransactionContext(connectionString))
            {
                // READPAST applies only to candidates. Never skip a locked meeting predecessor.
                var query = new SqlQuery(@";WITH candidate AS
                    (SELECT TOP (1) Q.* FROM dbo.PortalToplantiOutbox_Table Q WITH (UPDLOCK,READPAST,READCOMMITTEDLOCK)
                     WHERE ((Q.Status='Pending' AND Q.NextAttemptUtc<=SYSUTCDATETIME())
                        OR (Q.Status='Processing' AND Q.LeaseUntilUtc<=SYSUTCDATETIME()))
                     AND ((Q.SourceApp COLLATE Latin1_General_100_BIN2='JENGA' AND DATALENGTH(Q.SourceApp)=5
                           AND Q.MessageKind COLLATE Latin1_General_100_BIN2='HtmlEmail' AND DATALENGTH(Q.MessageKind)=9)
                       OR (Q.SourceApp COLLATE Latin1_General_100_BIN2='PortalApps' AND DATALENGTH(Q.SourceApp)=10
                         AND Q.MessageKind COLLATE Latin1_General_100_BIN2='Meeting' AND DATALENGTH(Q.MessageKind)=7
                         AND Q.MeetingId IS NOT NULL
                         AND NOT EXISTS (SELECT 1 FROM dbo.PortalToplantiOutbox_Table P
                             WHERE P.MessageKind COLLATE Latin1_General_100_BIN2='Meeting' AND DATALENGTH(P.MessageKind)=7
                               AND P.SourceApp COLLATE Latin1_General_100_BIN2='PortalApps' AND DATALENGTH(P.SourceApp)=10
                               AND P.MeetingId=Q.MeetingId AND P.Id<Q.Id AND P.Status IN ('Pending','Processing'))))
                     ORDER BY CASE WHEN Q.Status='Processing' THEN Q.LeaseUntilUtc ELSE Q.NextAttemptUtc END,Q.Id)
                    UPDATE candidate SET Status='Processing',LeaseId=@Lease,UpdatedUtc=SYSUTCDATETIME(),
                        LeaseUntilUtc=DATEADD(minute,5,SYSUTCDATETIME()),
                        AttemptCount=CASE WHEN MessageKind='Meeting' AND AttemptCount<8
                            THEN AttemptCount+1 ELSE AttemptCount END
                    OUTPUT inserted.*,deleted.AttemptCount AS PreviousAttempts;");
                Guid lease = Guid.NewGuid();
                query.AddParameter("@Lease", lease);
                DataTable rows = transaction.Select(query);
                PortalToplantiOutboxItem item = null;
                if (rows != null)
                {
                    DataRow row = rows.Rows[0];
                    item = new PortalToplantiOutboxItem
                    {
                        Id = (int)row["Id"], Payload = (string)row["Payload"], Lease = lease,
                        SourceApp = (string)row["SourceApp"], MessageKind = (string)row["MessageKind"],
                        MeetingId = row.IsNull("MeetingId") ? (int?)null : (int)row["MeetingId"], DeliveryPlan = row["DeliveryPlan"] as string,
                        Subject = row["Subject"] as string, Recipient = row["Recipient"] as string,
                        AttemptsExhausted = (int)row["PreviousAttempts"] >= 8,
                        CreatedUtc = DateTime.SpecifyKind((DateTime)row["CreatedUtc"], DateTimeKind.Utc),
                        Context = new PortalLogContext("Portal", (string)row["WebPart"], (string)row["UserLogin"],
                            (string)row["PagePath"], (Guid)row["OperationId"])
                    };
                }
                transaction.Complete();
                return item;
            }
        }

        // A dependent message is never authorized by the parent's status alone.
        private const string DependencyJoin = @"
            LEFT JOIN dbo.PortalToplantiOutbox_Table P ON P.Id=Q.DependsOnOutboxId AND P.Id<Q.Id
                AND P.SourceApp COLLATE Latin1_General_100_BIN2=Q.SourceApp AND DATALENGTH(P.SourceApp)=DATALENGTH(Q.SourceApp)
                AND P.MessageKind COLLATE Latin1_General_100_BIN2=Q.MessageKind AND DATALENGTH(P.MessageKind)=DATALENGTH(Q.MessageKind)
                AND P.Recipient=Q.Recipient AND P.BatchId=Q.BatchId
            LEFT JOIN dbo.PortalToplantiDelivery_Table D ON D.OutboxId=P.Id AND D.Recipient=P.Recipient";

        public void ReconcileWaiting(int limit)
        {
            using (var transaction = new SqlTransactionContext(connectionString))
            {
                ReconcileWaiting(transaction, null, limit);
                transaction.Complete();
            }
        }

        private static void ReconcileWaiting(SqlTransactionContext transaction, int? parentId, int limit)
        {
            // Also repair late Waiting inserts on the next tick. Never manufacture a cancellation.
            var query = new SqlQuery(@"
                UPDATE TOP (@Limit) Q SET Status=A.NewStatus, UpdatedUtc=SYSUTCDATETIME(),
                    NextAttemptUtc=CASE WHEN A.NewStatus='Pending' THEN SYSUTCDATETIME() ELSE Q.NextAttemptUtc END,
                    Payload=CASE WHEN A.NewStatus='Cancelled' THEN N'' ELSE Q.Payload END,
                    LeaseId=NULL,LeaseUntilUtc=NULL,LastError=NULL
                FROM dbo.PortalToplantiOutbox_Table Q WITH (UPDLOCK)" + DependencyJoin + @"
                CROSS APPLY (SELECT CASE
                    WHEN Q.StopRequested=1 OR P.Id IS NULL OR P.Status IN ('Failed','Cancelled') THEN 'Cancelled'
                    WHEN P.Status='Sent' AND D.OutboxId IS NOT NULL THEN 'Pending' END AS NewStatus) A
                WHERE Q.Status='Waiting' AND Q.SourceApp COLLATE Latin1_General_100_BIN2='JENGA' AND DATALENGTH(Q.SourceApp)=5
                  AND Q.MessageKind COLLATE Latin1_General_100_BIN2='HtmlEmail' AND DATALENGTH(Q.MessageKind)=9
                  AND A.NewStatus IS NOT NULL" + (parentId.HasValue ? " AND Q.DependsOnOutboxId=@ParentId" : ""));
            if (parentId.HasValue) query.AddParameter("@ParentId", parentId.Value);
            query.AddParameter("@Limit", limit);
            transaction.Update(query);
        }

        // Called immediately before SMTP (or with a local validation error). Only Processing permits Send.
        public string BeginHtmlAttempt(PortalToplantiOutboxItem item, string preparationError)
        {
            return TransitionHtml(item, true, false, preparationError);
        }

        public string FinishHtml(PortalToplantiOutboxItem item, bool accepted, string error)
        {
            return TransitionHtml(item, false, accepted, error);
        }

        private string TransitionHtml(PortalToplantiOutboxItem item, bool starting, bool accepted, string error)
        {
            using (var transaction = new SqlTransactionContext(connectionString))
            {
                // Lock the same row as JENGA's cancellation before reading StopRequested. An acceptance
                // or existing receipt takes precedence over cancellation and the retry ceiling.
                var query = new SqlQuery(@"
                    DECLARE @stop bit, @attempts int, @recipient nvarchar(320), @receipt datetime2(3),
                            @dependency varchar(16), @state varchar(16), @now datetime2(3);
                    SELECT @stop=Q.StopRequested,@attempts=Q.AttemptCount,@recipient=Q.Recipient,
                        @dependency=CASE
                            WHEN Q.DependsOnOutboxId IS NULL THEN 'Ready'
                            WHEN P.Id IS NULL OR P.Status IN ('Failed','Cancelled') THEN 'Cancelled'
                            WHEN P.Status='Sent' AND D.OutboxId IS NOT NULL THEN 'Ready'
                            ELSE 'Waiting' END
                    FROM dbo.PortalToplantiOutbox_Table Q WITH (UPDLOCK)" + DependencyJoin + @"
                    WHERE Q.Id=@Id AND Q.Status='Processing' AND Q.LeaseId=@Lease
                      AND Q.LeaseUntilUtc>SYSUTCDATETIME() AND Q.SourceApp='JENGA' AND Q.MessageKind='HtmlEmail'
                      AND (Q.Recipient=@claimedRecipient OR (Q.Recipient IS NULL AND @claimedRecipient IS NULL));
                    IF @stop IS NULL THROW 50011, N'E-posta işleme hakkı sona erdi.', 1;

                    SELECT @receipt=SentUtc FROM dbo.PortalToplantiDelivery_Table WITH (UPDLOCK,HOLDLOCK)
                        WHERE OutboxId=@Id AND Recipient=@recipient;
                    SET @now=SYSUTCDATETIME();
                    IF @accepted=1 AND @receipt IS NULL
                    BEGIN
                        INSERT dbo.PortalToplantiDelivery_Table(OutboxId,Recipient,SentUtc) VALUES(@Id,@recipient,@now);
                        SET @receipt=@now;
                    END;

                    IF @receipt IS NOT NULL SET @state='Sent';
                    ELSE IF @stop=1 OR @dependency='Cancelled' SET @state='Cancelled';
                    ELSE IF @dependency='Waiting' SET @state='Waiting';
                    ELSE IF @starting=1 AND @attempts>=8
                    BEGIN
                        SET @state='Failed';
                        SET @error=N'Son denemenin işleme süresi doldu. Yeniden denemeden önce SMTP teslimini kontrol edin.';
                    END
                    ELSE
                    BEGIN
                        IF @starting=1 SET @attempts=@attempts+1;
                        SET @state=CASE WHEN @starting=1 AND @error IS NULL THEN 'Processing'
                                        WHEN @attempts>=8 THEN 'Failed' ELSE 'Pending' END;
                    END;

                    UPDATE dbo.PortalToplantiOutbox_Table SET
                        Status=@state,AttemptCount=@attempts,UpdatedUtc=@now,SentUtc=@receipt,
                        LastError=CASE WHEN @state IN ('Failed','Pending') THEN @error
                                       WHEN @state='Processing' THEN LastError ELSE NULL END,
                        NextAttemptUtc=CASE WHEN @state='Pending' THEN DATEADD(minute,
                            CASE WHEN @attempts>=6 THEN 60 ELSE POWER(2,@attempts) END,@now) ELSE NextAttemptUtc END,
                        Payload=CASE WHEN @state IN ('Sent','Cancelled') THEN N'' ELSE Payload END,
                        LeaseId=CASE WHEN @state='Processing' THEN @Lease END,
                        LeaseUntilUtc=CASE WHEN @state='Processing' THEN DATEADD(minute,5,@now) END
                    WHERE Id=@Id AND LeaseId=@Lease AND Status='Processing' AND LeaseUntilUtc>@now;
                    IF @@ROWCOUNT<>1 THROW 50012, N'E-posta sonucu kaydedilemedi.', 1;
                    SELECT @state AS NewStatus;");
                query.AddParameter("@Id", item.Id);
                query.AddParameter("@Lease", item.Lease);
                query.AddParameter("@claimedRecipient", item.Recipient);
                query.AddParameter("@starting", starting);
                query.AddParameter("@accepted", accepted);
                query.Parameters.Add(new System.Data.SqlClient.SqlParameter("@error", SqlDbType.NVarChar, 2000)
                    { Value = (object)error ?? DBNull.Value });
                string state = (string)transaction.Select(query).Rows[0]["NewStatus"];
                if (state == "Sent" || state == "Failed" || state == "Cancelled")
                    ReconcileWaiting(transaction, item.Id, int.MaxValue);
                transaction.Complete();
                return state;
            }
        }

        public HashSet<string> Delivered(int id)
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var transaction = new SqlTransactionContext(connectionString))
            {
                var query = new SqlQuery("SELECT Recipient FROM dbo.PortalToplantiDelivery_Table WHERE OutboxId=@Id");
                query.AddParameter("@Id", id);
                DataTable rows = transaction.Select(query);
                if (rows != null) foreach (DataRow row in rows.Rows) result.Add(Convert.ToString(row["Recipient"]));
                transaction.Complete();
            }
            return result;
        }

        public void Renew(PortalToplantiOutboxItem item)
        {
            using (var transaction = new SqlTransactionContext(connectionString))
            {
                Renew(item, transaction);
                transaction.Complete();
            }
        }

        private static void Renew(PortalToplantiOutboxItem item, SqlTransactionContext transaction)
        {
            var query = new SqlQuery(@"UPDATE dbo.PortalToplantiOutbox_Table SET UpdatedUtc=SYSUTCDATETIME(),LeaseUntilUtc=DATEADD(minute,5,SYSUTCDATETIME())
                WHERE Id=@Id AND LeaseId=@Lease AND Status='Processing' AND LeaseUntilUtc>SYSUTCDATETIME()");
            query.AddParameter("@Id", item.Id); query.AddParameter("@Lease", item.Lease);
            if (transaction.ExecuteAffectedRows(query) != 1) throw new InvalidOperationException("Bildirim işleme hakkı sona erdi; gönderim durduruldu.");
        }

        public void MarkDelivered(PortalToplantiOutboxItem item, string recipient)
        {
            using (var transaction = new SqlTransactionContext(connectionString))
            {
                Renew(item, transaction);
                var query = new SqlQuery(@"IF NOT EXISTS (SELECT 1 FROM dbo.PortalToplantiDelivery_Table WHERE OutboxId=@Id AND Recipient=@Recipient)
                    INSERT INTO dbo.PortalToplantiDelivery_Table (OutboxId,Recipient,SentUtc) VALUES (@Id,@Recipient,SYSUTCDATETIME())");
                query.AddParameter("@Id", item.Id); query.AddParameter("@Recipient", recipient);
                transaction.Update(query);
                transaction.Complete();
            }
        }

        public void SavePlan(PortalToplantiOutboxItem item, string plan)
        {
            using (var transaction = new SqlTransactionContext(connectionString))
            {
                Renew(item, transaction);
                var query = new SqlQuery("UPDATE dbo.PortalToplantiOutbox_Table SET UpdatedUtc=SYSUTCDATETIME(),DeliveryPlan=@Plan WHERE Id=@Id AND LeaseId=@Lease AND DeliveryPlan IS NULL");
                query.AddParameter("@Id", item.Id); query.AddParameter("@Lease", item.Lease); query.AddParameter("@Plan", plan);
                if (transaction.ExecuteAffectedRows(query) != 1) throw new InvalidOperationException("Bildirim alıcı planı kaydedilemedi.");
                transaction.Complete();
            }
        }

        public void Finish(PortalToplantiOutboxItem item, bool succeeded, string error)
        {
            using (var transaction = new SqlTransactionContext(connectionString))
            {
                Renew(item, transaction);
                var query = new SqlQuery(@"UPDATE dbo.PortalToplantiOutbox_Table SET
                    Status=CASE WHEN @Success=1 THEN 'Sent' WHEN AttemptCount>=8 THEN 'Failed' ELSE 'Pending' END,
                    UpdatedUtc=SYSUTCDATETIME(),
                    NextAttemptUtc=CASE WHEN @Success=0 AND AttemptCount<8 THEN DATEADD(minute,
                        CASE WHEN AttemptCount>=6 THEN 60 ELSE POWER(2,AttemptCount) END,SYSUTCDATETIME())
                        ELSE NextAttemptUtc END,
                    SentUtc=CASE WHEN @Success=1 THEN SYSUTCDATETIME() ELSE NULL END,LastError=@Error,LeaseId=NULL,LeaseUntilUtc=NULL
                    WHERE Id=@Id AND LeaseId=@Lease AND Status='Processing'");
                query.AddParameter("@Id", item.Id); query.AddParameter("@Lease", item.Lease);
                query.AddParameter("@Success", succeeded); query.AddParameter("@Error", succeeded ? (object)DBNull.Value : error);
                if (transaction.ExecuteAffectedRows(query) != 1) throw new InvalidOperationException("Bildirim sonucu kaydedilemedi.");
                transaction.Complete();
            }
        }

        public string Parameter(string key)
        {
            var query = new SqlQuery("SELECT TOP (1) Deger FROM OrtakParametre_Table WHERE Anahtar=@Key ORDER BY Sira,Deger");
            query.AddParameter("@Key", key);
            return ScalarText(query, "Deger");
        }

        public string Address(int personId)
        {
            var query = new SqlQuery("SELECT TOP (1) InternetEPosta FROM IletisimBilgileri_Table WHERE PersonelId=@Id ORDER BY Adres");
            query.AddParameter("@Id", personId);
            return ScalarText(query, "InternetEPosta");
        }

        public string PersonName(int personId)
        {
            var query = new SqlQuery(@"SELECT LTRIM(RTRIM(ISNULL(Adi,'')+' '+ISNULL(Soyadi,''))) AS AdiSoyadi
                FROM Personel_Table WHERE Id=@Id");
            query.AddParameter("@Id", personId);
            return ScalarText(query, "AdiSoyadi");
        }

        public string CoordinatorName(int unitId)
        {
            var query = new SqlQuery(@"SELECT COALESCE(NULLIF(LTRIM(RTRIM(KisaAdi)),''),Adi) AS BirimAdi
                FROM BirimTanim_Table WHERE Id=@Id");
            query.AddParameter("@Id", unitId);
            return ScalarText(query, "BirimAdi");
        }

        private string ScalarText(SqlQuery query, string field)
        {
            string value;
            using (var transaction = new SqlTransactionContext(connectionString))
            {
                DataTable rows = transaction.Select(query);
                value = rows == null || rows.Rows[0].IsNull(field) ? null : Convert.ToString(rows.Rows[0][field]);
                transaction.Complete();
            }
            return value;
        }
    }
}
