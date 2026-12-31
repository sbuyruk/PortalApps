using DAO.Ortak;
using System;
using System.Collections.Generic;
using System.Data;
using Utility.Logging;
using Utility.ProjeGlobal;
using System.Linq;

namespace DAO.Repositories.TBYS
{
    public class TasinmazRepository
    {
        private static readonly string[] PhotoColumns =
        {
            "TasinmazFoto", "TasinmazFoto1", "TasinmazFoto2", "TasinmazFoto3", "TasinmazFoto4",
            "TahkikatFoto", "KrokiFoto", "TapuFoto"
        };

        private readonly TbysSqlExecutor db;
        private readonly CrudQueryBuilder queryBuilder;

        public TasinmazRepository()
        {
            db = new TbysSqlExecutor("TasinmazRepository");
            queryBuilder = new CrudQueryBuilder();
        }

        public TasinmazRepository(PortalLogContext context)
        {
            db = new TbysSqlExecutor(context, "TasinmazRepository");
            queryBuilder = new CrudQueryBuilder();
        }

        public DataTable SelectById(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM Tasinmaz_Table WITH (UPDLOCK, HOLDLOCK) WHERE Id=@Id");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, transaction, context);
        }

        public DataTable SelectReplacementLinks(int sourceId)
        {
            SqlQuery query = new SqlQuery(@"SELECT R.Id AS BaglantiId, R.HedefTasinmazId, T.EnvanterdeMi, T.EdinmeSekli, T.Cinsi, T.Adres
                FROM dbo.TasinmazKaynakHedef_Table R
                JOIN dbo.Tasinmaz_Table T ON T.Id=R.HedefTasinmazId
                WHERE R.KaynakTasinmazId=@KaynakId ORDER BY R.HedefSiraNo");
            query.AddParameter("@KaynakId", sourceId);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectReplacementSources(int targetId)
        {
            var query = new SqlQuery(@"SELECT R.KaynakTasinmazId, T.EnvanterdeMi, T.EdinmeSekli, T.Cinsi, T.Adres
                FROM dbo.TasinmazKaynakHedef_Table R
                JOIN dbo.Tasinmaz_Table T ON T.Id=R.KaynakTasinmazId
                WHERE R.HedefTasinmazId=@HedefId ORDER BY R.KaynakTasinmazId");
            query.AddParameter("@HedefId", targetId);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectOutOfInventoryReplacementLinks()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT R.KaynakTasinmazId, R.HedefTasinmazId, H.EnvanterdeMi
                FROM dbo.TasinmazKaynakHedef_Table R
                JOIN dbo.Tasinmaz_Table K ON K.Id=R.KaynakTasinmazId
                JOIN dbo.Tasinmaz_Table H ON H.Id=R.HedefTasinmazId
                WHERE K.EnvanterdeMi=0
                ORDER BY R.KaynakTasinmazId, R.HedefSiraNo"), "");
        }

        public DataTable SelectPropertyLineage(int propertyId)
        {
            // Expand each property once per direction, but retain every edge of a split or merge.
            var query = new SqlQuery(@"
                DECLARE @Dugum TABLE (Yon int, Id int, Seviye int, PRIMARY KEY (Yon, Id));
                DECLARE @Dal TABLE (Yon int, UstId int, Id int, Sira int, Seviye int);
                DECLARE @Seviye int = 0;
                INSERT INTO @Dugum VALUES (-1, @Id, 0), (1, @Id, 0);
                WHILE EXISTS (SELECT 1 FROM @Dugum WHERE Seviye=@Seviye)
                BEGIN
                    INSERT INTO @Dal (Yon, UstId, Id, Sira, Seviye)
                    SELECT D.Yon, D.Id, R.KaynakTasinmazId, R.HedefSiraNo, @Seviye
                    FROM @Dugum D JOIN dbo.TasinmazKaynakHedef_Table R ON R.HedefTasinmazId=D.Id
                    WHERE D.Yon=-1 AND D.Seviye=@Seviye
                    UNION ALL
                    SELECT D.Yon, D.Id, R.HedefTasinmazId, R.HedefSiraNo, @Seviye
                    FROM @Dugum D JOIN dbo.TasinmazKaynakHedef_Table R ON R.KaynakTasinmazId=D.Id
                    WHERE D.Yon=1 AND D.Seviye=@Seviye;

                    INSERT INTO @Dugum (Yon, Id, Seviye)
                    SELECT DISTINCT B.Yon, B.Id, @Seviye+1 FROM @Dal B
                    WHERE B.Seviye=@Seviye AND NOT EXISTS
                        (SELECT 1 FROM @Dugum D WHERE D.Yon=B.Yon AND D.Id=B.Id);
                    SET @Seviye=@Seviye+1;
                END;
                INSERT INTO @Dal VALUES (0, @Id, @Id, 0, 0);
                SELECT B.Yon, B.UstId, T.Id, T.EnvanterdeMi, T.EdinmeSekli, T.AdaNo, T.ParselNo, T.BagimsizBolumNo
                FROM @Dal B JOIN dbo.Tasinmaz_Table T ON T.Id=B.Id
                ORDER BY B.Yon, B.Seviye, B.UstId, B.Sira, T.Id");
            query.AddParameter("@Id", propertyId);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectReplacementLinks(int sourceId, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery(@"SELECT Id, KaynakTasinmazId, HedefTasinmazId, HedefSiraNo, CikarmaSebebi
                FROM dbo.TasinmazKaynakHedef_Table WITH (UPDLOCK, HOLDLOCK)
                WHERE KaynakTasinmazId=@KaynakId ORDER BY HedefSiraNo");
            query.AddParameter("@KaynakId", sourceId);
            return db.SelectFromDb(query, transaction, context);
        }

        public int InsertReplacementLink(int sourceId, int targetId, int targetOrder, string exitReason,
            SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery(@"INSERT INTO dbo.TasinmazKaynakHedef_Table
                (KaynakTasinmazId, HedefTasinmazId, HedefSiraNo, CikarmaSebebi, OlusturmaTarihi, Olusturan)
                VALUES (@KaynakId, @HedefId, @SiraNo, @Sebep, @OlusturmaTarihi, @Olusturan)");
            query.AddParameter("@KaynakId", sourceId);
            query.AddParameter("@HedefId", targetId);
            query.AddParameter("@SiraNo", targetOrder);
            query.AddParameter("@Sebep", exitReason);
            query.AddParameter("@OlusturmaTarihi", DateTime.Now);
            query.AddParameter("@Olusturan", context.UserLogin);
            return db.Insert(query, transaction, context);
        }

        public DataTable SelectReplacementLinkForDetach(int id, int sourceId, int targetId, int? regionId,
            SqlTransactionContext transaction, PortalLogContext context)
        {
            var query = new SqlQuery(@"SELECT R.Id, R.KaynakTasinmazId, R.HedefTasinmazId, R.HedefSiraNo, R.CikarmaSebebi
                FROM dbo.Tasinmaz_Table S WITH (UPDLOCK, HOLDLOCK)
                JOIN dbo.TasinmazKaynakHedef_Table R WITH (UPDLOCK, HOLDLOCK) ON R.KaynakTasinmazId=S.Id
                WHERE S.Id=@KaynakId AND S.EnvanterdeMi=@Cikti AND R.Id=@Id AND R.HedefTasinmazId=@HedefId");
            query.AddParameter("@Id", id);
            query.AddParameter("@KaynakId", sourceId);
            query.AddParameter("@HedefId", targetId);
            query.AddParameter("@Cikti", ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI);
            if (regionId.HasValue)
            {
                query.Sql += @" AND EXISTS (SELECT 1 FROM dbo.IL_Table I WHERE I.Id=S.IlId AND I.BolgeId=@BolgeId)
                    AND EXISTS (SELECT 1 FROM dbo.Tasinmaz_Table T WITH (HOLDLOCK)
                        JOIN dbo.IL_Table I ON I.Id=T.IlId WHERE T.Id=R.HedefTasinmazId AND I.BolgeId=@BolgeId)";
                query.AddParameter("@BolgeId", regionId.Value);
            }
            return db.SelectFromDb(query, transaction, context);
        }

        public bool DeleteReplacementLink(int id, int sourceId, int targetId,
            SqlTransactionContext transaction, PortalLogContext context)
        {
            var query = new SqlQuery(@"DELETE FROM dbo.TasinmazKaynakHedef_Table
                WHERE Id=@Id AND KaynakTasinmazId=@KaynakId AND HedefTasinmazId=@HedefId");
            query.AddParameter("@Id", id);
            query.AddParameter("@KaynakId", sourceId);
            query.AddParameter("@HedefId", targetId);
            return db.DeleteFromDb(query, transaction, context);
        }

        public bool UpdateReplacementLinkReason(int id, int sourceId, string reason,
            SqlTransactionContext transaction, PortalLogContext context)
        {
            var query = new SqlQuery(@"UPDATE dbo.TasinmazKaynakHedef_Table
                SET CikarmaSebebi=@Sebep, Degistiren=@Kullanici, DegistirmeTarihi=@Tarih
                WHERE Id=@Id AND KaynakTasinmazId=@KaynakId");
            query.AddParameter("@Id", id);
            query.AddParameter("@KaynakId", sourceId);
            query.AddParameter("@Sebep", reason);
            query.AddParameter("@Kullanici", context.UserLogin);
            query.AddParameter("@Tarih", DateTime.Now);
            return db.UpdateExactlyOne(query, transaction, context);
        }

        public DataTable SelectReplacementLinkById(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM dbo.TasinmazKaynakHedef_Table WHERE Id=@Id");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, transaction, context);
        }

        public bool UpdateInventoryExit(int sourceId, int expectedState, int exitedState, string reason, DateTime date,
            decimal amount, string description, SqlTransactionContext transaction, PortalLogContext context)
        {
            var query = new SqlQuery(@"UPDATE dbo.Tasinmaz_Table
                SET EnvanterdeMi=@Durum, EnvanterdenCikmaSebebi=@Sebep, EnvanterdenCikmaTarihi=@Tarih,
                    EnvanterdenCikmaBedeli=@Bedel, Aciklama=@Aciklama, Degistiren=@Kullanici, DegistirmeTarihi=@DegistirmeTarihi
                WHERE Id=@Id AND EnvanterdeMi=@OncekiDurum");
            query.AddParameter("@Id", sourceId);
            query.AddParameter("@OncekiDurum", expectedState);
            query.AddParameter("@Durum", exitedState);
            query.AddParameter("@Sebep", reason);
            query.AddParameter("@Tarih", date == DateTime.MinValue ? (object)DBNull.Value : date);
            query.AddParameter("@Bedel", amount);
            query.AddParameter("@Aciklama", description);
            query.AddParameter("@Kullanici", context.UserLogin);
            query.AddParameter("@DegistirmeTarihi", DateTime.Now);
            return db.UpdateExactlyOne(query, transaction, context);
        }

        public bool RestoreInventory(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            var query = new SqlQuery(@"UPDATE dbo.Tasinmaz_Table
                SET EnvanterdeMi=@Envanterde, EnvanterdenCikmaSebebi=N'', EnvanterdenCikmaTarihi=NULL,
                    EnvanterdenCikmaBedeli=0, Degistiren=@Kullanici, DegistirmeTarihi=@Tarih
                WHERE Id=@Id AND EnvanterdeMi=@Cikti
                  AND NOT EXISTS (SELECT 1 FROM dbo.TasinmazKaynakHedef_Table WITH (UPDLOCK, HOLDLOCK)
                                  WHERE KaynakTasinmazId=@Id)");
            query.AddParameter("@Id", id);
            query.AddParameter("@Envanterde", ProjeConstants.TASINMAZ_ENVANTERDE);
            query.AddParameter("@Cikti", ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI);
            query.AddParameter("@Kullanici", context.UserLogin);
            query.AddParameter("@Tarih", DateTime.Now);
            return db.UpdateExactlyOne(query, transaction, context);
        }

        public DataTable SelectTargetLocation(string province, string district, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery(@"SELECT I.Id AS IlId, I.IlAdi, D.Id AS IlceId, D.IlceAdi, B.KisaAdi
                FROM dbo.IL_Table I LEFT JOIN dbo.Bolge_Table B ON B.Id=I.BolgeId
                LEFT JOIN dbo.ILCE_Table D ON D.IlId=I.Id AND D.IlceAdi=@Ilce
                WHERE I.IlAdi=@Il AND (@Ilce=N'' OR D.Id IS NOT NULL)");
            query.AddParameter("@Il", province);
            query.AddParameter("@Ilce", district ?? string.Empty);
            return db.SelectFromDb(query, transaction, context);
        }

        public DataTable SelectMergeTargets(int sourceId, int? regionId)
        {
            return SelectReplacementTargets(sourceId, regionId, false);
        }

        public DataTable SelectReplacementTargets(int sourceId, int? regionId, bool includeExited)
        {
            return db.SelectFromDb(MergeCandidateQuery(sourceId, null, regionId,
                includeExited ? (int?)null : ProjeConstants.TASINMAZ_ENVANTERDE, false), "");
        }

        public bool IsActiveMergeTarget(int sourceId, int targetId, int? regionId,
            SqlTransactionContext transaction, PortalLogContext context)
        {
            return IsEligibleReplacementTarget(sourceId, targetId, regionId, false, transaction, context);
        }

        public bool IsEligibleReplacementTarget(int sourceId, int targetId, int? regionId, bool includeExited,
            SqlTransactionContext transaction, PortalLogContext context)
        {
            return db.SelectFromDb(MergeCandidateQuery(sourceId, targetId, regionId,
                includeExited ? (int?)null : ProjeConstants.TASINMAZ_ENVANTERDE, false), transaction, context) != null;
        }

        public bool WouldCreateReplacementCycle(int sourceId, int targetId, SqlTransactionContext transaction, PortalLogContext context)
        {
            // Keep visited edges and empty outgoing ranges stable until the link is committed.
            var query = new SqlQuery(@"DECLARE @Visited TABLE (Id int PRIMARY KEY, Depth int);
                INSERT INTO @Visited VALUES (@TargetId, 0);
                DECLARE @Depth int = 0;
                WHILE EXISTS (SELECT 1 FROM @Visited WHERE Depth=@Depth)
                  AND NOT EXISTS (SELECT 1 FROM @Visited WHERE Id=@SourceId)
                BEGIN
                    INSERT INTO @Visited
                    SELECT DISTINCT R.HedefTasinmazId, @Depth+1
                    FROM @Visited V JOIN dbo.TasinmazKaynakHedef_Table R WITH (HOLDLOCK)
                      ON R.KaynakTasinmazId=V.Id
                    WHERE V.Depth=@Depth AND NOT EXISTS (SELECT 1 FROM @Visited P WHERE P.Id=R.HedefTasinmazId);
                    SET @Depth=@Depth+1;
                END;
                SELECT Id FROM @Visited WHERE Id=@SourceId");
            query.AddParameter("@SourceId", sourceId);
            query.AddParameter("@TargetId", targetId);
            return db.SelectFromDb(query, transaction, context) != null;
        }

        public DataTable SelectMergeSources(int sourceId, int state, int? regionId, string reason = ProjeConstants.ENVANTERDEN_CIKARMA_TEVHIT)
        {
            return db.SelectFromDb(MergeCandidateQuery(sourceId, null, regionId, state, true, reason), "");
        }

        public bool IsEligibleMergeSource(int id, int state, int? regionId, SqlTransactionContext transaction, PortalLogContext context,
            string reason = ProjeConstants.ENVANTERDEN_CIKARMA_TEVHIT)
        {
            return db.SelectFromDb(MergeCandidateQuery(0, id, regionId, state, true, reason), transaction, context) != null;
        }

        private static SqlQuery MergeCandidateQuery(int sourceId, int? candidateId, int? regionId, int? state, bool selectSources,
            string reason = null)
        {
            string lockHint = candidateId.HasValue ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
            bool listTargets = !selectSources && !candidateId.HasValue;
            string targetFields = listTargets ? ", T.TapuTasinmazNo, T.Adres" : string.Empty;
            SqlQuery query = new SqlQuery(@"SELECT T.Id, T.EdinmeSekli, T.EnvanterdeMi, CONCAT(N'#', T.Id, N' · ', T.Ili, N' / ', T.Ilcesi,
                    N' · Ada ', T.AdaNo, N' · Parsel ', T.ParselNo,
                    CASE WHEN NULLIF(T.BagimsizBolumNo, N'') IS NOT NULL
                         THEN CONCAT(N' · Bölüm ', T.BagimsizBolumNo) ELSE N'' END) AS TapuBilgisi" + targetFields + @"
                FROM dbo.Tasinmaz_Table T" + lockHint + @"
                LEFT JOIN dbo.IL_Table I ON I.Id=T.IlId
                WHERE T.Id<>@KaynakId");
            query.AddParameter("@KaynakId", sourceId);
            if (state.HasValue)
            {
                query.Sql += " AND T.EnvanterdeMi=@Durum";
                query.AddParameter("@Durum", state.Value);
            }
            else query.Sql += " AND T.EnvanterdeMi IN (0,1)";
            if (listTargets)
                query.Sql += @" AND NOT EXISTS (SELECT 1 FROM dbo.TasinmazKaynakHedef_Table R
                    WHERE R.KaynakTasinmazId=@KaynakId AND R.HedefTasinmazId=T.Id)";
            if (selectSources)
            {
                query.Sql += " AND NOT EXISTS (SELECT 1 FROM dbo.TasinmazKaynakHedef_Table R WHERE R.KaynakTasinmazId=T.Id)";
                if (state == ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI)
                {
                    query.Sql += " AND T.EnvanterdenCikmaSebebi=@Sebep";
                    query.AddParameter("@Sebep", reason);
                }
            }
            if (regionId.HasValue)
            {
                query.Sql += " AND I.BolgeId=@BolgeId";
                query.AddParameter("@BolgeId", regionId.Value);
            }
            if (candidateId.HasValue)
            {
                query.Sql += " AND T.Id=@AdayId";
                query.AddParameter("@AdayId", candidateId.Value);
            }
            query.Sql += " ORDER BY T.Id DESC";
            return query;
        }

        public DataTable SelectById(int id)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM Tasinmaz_Table WHERE Id=@Id");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectAdjacentIds(int id)
        {
            SqlQuery query = new SqlQuery(@"
                SELECT (SELECT MAX(Id) FROM Tasinmaz_Table WHERE Id < @Id) AS PreviousId,
                       (SELECT MIN(Id) FROM Tasinmaz_Table WHERE Id > @Id) AS NextId");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectAddressByBolumId(int tasinmazId, int bolumId)
        {
            SqlQuery query = new SqlQuery(@"
                SELECT A.Adres, A.Ili, A.Ilcesi, B.BolumNo
                FROM Tasinmaz_Table A
                LEFT JOIN BagimsizBolum_Table B ON B.TasinmazId=A.Id AND B.Id=@BolumId
                WHERE A.Id=@TasinmazId");
            query.AddParameter("@BolumId", bolumId);
            query.AddParameter("@TasinmazId", tasinmazId);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectByBolge(int bolgeId, int allRegion, int headquarters)
        {
            string regionFilter = bolgeId == allRegion || bolgeId == headquarters ? string.Empty : " AND E.Id=@BolgeId ";
            SqlQuery query = new SqlQuery(@"
                SELECT ROW_NUMBER() OVER(ORDER BY T.Id) AS Sirano, T.Id, T.Id TasinmazId, D.IlceAdi +'/'+C.IlAdi IliIlcesi,E.KisaAdi Bolge,
                    T.*, A.BagisTarihi AS BagisKayitTarihi,
                    B.Adi+' '+B.Soyadi Bagisci, B.Id BagisciId, B.Sag_vefat
                FROM Tasinmaz_Table T
                    LEFT JOIN TasinmazBagis_Table A ON A.TasinmazId=T.Id
                    LEFT JOIN TasinmazBagisci_Table B ON B.Id=A.BagisciId
                    LEFT JOIN IL_Table C ON C.Id=T.IlId
                    LEFT JOIN ILCE_Table D ON D.Id=T.IlceId
                    LEFT JOIN Bolge_Table E ON E.Id=C.BolgeId
                WHERE T.EnvanterdeMi=1" + regionFilter);
            if (!string.IsNullOrEmpty(regionFilter)) query.AddParameter("@BolgeId", bolgeId);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectWithoutDonor(string[] exitReasons)
        {
            string[] parameters = exitReasons.Select((reason, index) => "@Sebep" + index).ToArray();
            SqlQuery query = new SqlQuery(@"
                SELECT A.Id TasinmazId, A.Id TasinmazId, A.MulkiyetSekli,A.KullanimSekli,A.Ili,A.Ilcesi,A.Adres,A.EnvanterdeMi
                FROM Tasinmaz_Table A
                    LEFT JOIN TasinmazBagis_Table B ON B.TasinmazId=A.Id
                WHERE (B.BagisciId IS NULL OR B.BagisciId=0)
                    AND (A.EnvanterdeMi=1 OR (A.EnvanterdeMi=0 AND A.EnvanterdenCikmaSebebi IN (" + string.Join(",", parameters) + ")))" );
            for (int i = 0; i < exitReasons.Length; i++) query.AddParameter(parameters[i], exitReasons[i]);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectSectionNumbers(int inventoryState, string rentalEligibility)
        {
            SqlQuery query = new SqlQuery(@"
                SELECT A.Id, A.Id TasinmazId,A.Cinsi, A.Ili, A.Ilcesi, A.Ili+'/'+A.Ilcesi IliIlcesi,
                    A.SigortaDurumu, A.Adres,A.Adres+' '+A.Ili+'/'+A.Ilcesi AdresIliIlcesi,
                    A.MulkiyetSekli, A.KiraDurumu, A.KatMulkiyeti, A.SorumluBolge, A.EdinmeSekli,A.BagisYili, A.EmlakSicilNo,
                    A.EmlakBeyanDegeri, A.TahminiRayicDegeri, A.TapuTarihi, A.AdaNo, A.ParselNo, A.PaftaNo, A.Yuzolcumu, A.ArsaPayi, A.VakifHissesi,
                    A.YevmiyeNo,A.CiltNo, A.SahifeNo, A.KullanimSekli, A.TasinmazFoto, A.TasinmazFoto1, A.TasinmazFoto2, A.TapuFoto, A.KrokiFoto, A.TahkikatFoto,
                    A.Nitelik,A.BulunduguKat, A.Aciklama,A.EnvantereGirisTarihi, B.BolumNo,B.Id BolumId
                FROM Tasinmaz_Table A
                    LEFT JOIN BagimsizBolum_Table B ON B.TasinmazId = A.Id
                    LEFT JOIN KiraSozlesme_Table D ON D.Aktif=1 AND D.Id IN (SELECT SozlesmeId FROM SozlesmeTasinmaz_Table WHERE TasinmazId=A.Id AND (BolumId IS NULL OR BolumId=0 OR BolumId=B.Id))
                WHERE A.EnvanterdeMi=@Envanterde AND A.KirayaUygunluk=@KirayaUygunluk AND D.Id IS NULL
                ORDER BY A.Id");
            query.AddParameter("@Envanterde", inventoryState);
            query.AddParameter("@KirayaUygunluk", rentalEligibility);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectCountBySigorta(int bolgeId, string countColumn, string propertyColumn, string propertyValue, string sigortaValue, bool includeOutOfInventory, int allRegion, int headquarters)
        {
            string regionFilter = bolgeId == allRegion || bolgeId == headquarters ? string.Empty : " AND C.BolgeId=@BolgeId";
            string inventoryFilter = includeOutOfInventory ? " AND (B.EnvanterdeMi=1 OR B.EnvanterdeMi=2)" : " AND B.EnvanterdeMi=1";
            SqlQuery query = new SqlQuery("SELECT COUNT(" + (propertyColumn == "KullanimSekli" && includeOutOfInventory ? "A." : "B.") + countColumn + ") Adet FROM Sigorta_Table A INNER JOIN Tasinmaz_Table B ON B.Id=A.TasinmazId INNER JOIN Il_Table C ON C.Id=B.IlId WHERE 1=1" + inventoryFilter + regionFilter + " AND " + (propertyColumn == "KullanimSekli" && includeOutOfInventory ? "A." : "B.") + propertyColumn + "=@PropertyValue AND B.SigortaDurumu=@Sigorta");
            if (!string.IsNullOrEmpty(regionFilter)) query.AddParameter("@BolgeId", bolgeId);
            query.AddParameter("@PropertyValue", propertyValue);
            query.AddParameter("@Sigorta", sigortaValue);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectSectionsByTasinmazId(int tasinmazId)
        {
            SqlQuery query = new SqlQuery(@"
                SELECT A.KatMulkiyeti, A.KullanimSekli,A.Cinsi,A.MulkiyetSekli,D.Adi,D.Soyadi, A.Adres,A.Ilcesi,A.Ili,
                    A.AdaNo,A.ParselNo,A.Yuzolcumu,A.ArsaPayi,A.EnvanterdeMi,A.KullanimSekli,
                    B.Id BolumId,B.BolumNo, B.Aciklama,B.Nitelik, B.Metrekare, B.KullanimAmaci
                FROM Tasinmaz_Table A
                    LEFT JOIN BagimsizBolum_Table B ON B.TasinmazId=A.Id
                    LEFT JOIN TasinmazBagis_Table C ON C.TasinmazId=A.Id
                    LEFT JOIN TasinmazBagisci_Table D ON D.Id=C.BagisciId
                WHERE A.Id=@TasinmazId AND A.EnvanterdeMi=1 AND A.KatMulkiyeti=0");
            query.AddParameter("@TasinmazId", tasinmazId);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectTotalByOwnership()
        {
            return db.SelectFromDb(new SqlQuery("SELECT MulkiyetSekli, Count(Id) Adet FROM Tasinmaz_Table WHERE EnvanterdeMi=1 GROUP BY MulkiyetSekli"), "");
        }
        public DataTable SelectRentalEligibleTotals()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT EnvanterdeMi,COUNT(DISTINCT(A.Id)) AnaTasinmaz, Count(B.Id) AltBolum,COUNT(A.Id) ToplamKiralanabilir
                FROM Tasinmaz_Table A
                    LEFT JOIN BagimsizBolum_Table B ON B.TasinmazId=A.Id AND AltBolum=1
                WHERE EnvanterdeMi in (1,2) AND KirayaUygunluk='Kiraya Uygun'
                GROUP BY EnvanterdeMi"), "");
        }
        public DataTable SelectOutOfInventoryList(bool includeRegionNames)
        {
            string regionColumns = includeRegionNames ? "C.IlAdi Ili, D.IlceAdi Ilcesi, C.IlAdi+'/'+D.IlceAdi IliIlcesi, E.KisaAdi SorumluBolge" : "A.Ili Ili, A.Ilcesi Ilcesi, A.Ili+'/'+A.Ilcesi IliIlcesi, A.SorumluBolge";
            string addressColumns = includeRegionNames ? "A.Adres+' '+C.IlAdi+'/'+D.IlceAdi AdresIliIlcesi" : "A.Adres+' '+A.Ili+'/'+A.Ilcesi AdresIliIlcesi";
            string joins = includeRegionNames ? "LEFT JOIN IL_Table C ON C.Id=A.IlId LEFT JOIN ILCE_Table D ON D.Id=A.IlceId LEFT JOIN Bolge_Table E ON E.Id=C.BolgeId" : string.Empty;
            SqlQuery query = new SqlQuery("SELECT ROW_NUMBER() OVER(ORDER BY A.Id) AS Sirano, A.Id, A.Id TasinmazId,A.Cinsi," + regionColumns + ", A.SigortaDurumu, A.Adres," + addressColumns + ", A.MulkiyetSekli, A.KiraDurumu, A.KatMulkiyeti, A.EdinmeSekli,A.BagisYili, A.EmlakSicilNo, A.EmlakBeyanDegeri, A.TahminiRayicDegeri, A.TapuTarihi, A.AdaNo, A.ParselNo, A.PaftaNo, A.Yuzolcumu, A.ArsaPayi, A.VakifHissesi, A.YevmiyeNo,A.CiltNo, A.SahifeNo, A.KullanimSekli, A.TasinmazFoto, A.TasinmazFoto1, A.TasinmazFoto2, A.TapuFoto, A.KrokiFoto, A.TahkikatFoto, A.Nitelik,A.BulunduguKat,A.Aciklama,A.EnvantereGirisTarihi, B.BolumNo,B.Id BolumId FROM Tasinmaz_Table A LEFT JOIN BagimsizBolum_Table B ON B.TasinmazId=A.Id " + joins + " WHERE A.EnvanterdeMi=2");
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectAllInventoryReport()
        {
            return SelectAllInventoryReport(includeDonationAndRegistryDates: false);
        }
        public DataTable SelectAllInventoryReport(bool includeDonationAndRegistryDates)
        {
            string dateColumns = includeDonationAndRegistryDates
                ? "CONVERT(char(10), NULLIF(A.BagisTarihi, '19000101'), 104) AS BagisTarihi, CONVERT(char(10), T.TapuKayitTarihi, 104) AS [Tapu Kaydı Tarihi],"
                : string.Empty;
            return db.SelectFromDb(new SqlQuery(@"
                SELECT ROW_NUMBER() OVER(ORDER BY T.Id) AS Sirano,E.KisaAdi AS SorumluBolge,B.Adi+' '+B.Soyadi AS Bagisci,B.Sag_vefat,
                    T.Adres,D.IlceAdi AS Ilcesi,C.IlAdi AS Ili,T.Mahalle,T.Koy,T.Cadde,T.Sokak,T.Mevki,T.Giris,T.Blok,
                    T.AdaNo,T.ParselNo,T.PaftaNo,T.Yuzolcumu,T.ArsaPayi,T.VakifHissesi,T.YevmiyeNo,T.CiltNo,T.SahifeNo,
                    T.KullanimSekli,T.AnaTasinmazNitelik,T.BBNitelik,T.TapuTasinmazNo,T.Cinsi,T.MulkiyetSekli,T.KirayaUygunluk,T.KiraDurumu,
                    T.EdinmeSekli,T.BagisYili," + dateColumns + @"T.Nitelik,T.BulunduguKat,T.BagimsizBolumNo,T.TamHisse,T.HisseMiktariPay,T.HisseMiktariPayda,
                    T.ToplamKatSayisi,T.InsaYili,T.Metrekare,T.ToplamMetrekare,T.ProjeM2,T.ZeminTipi,T.ZeminHisse,T.BBBrutAlan,T.BBNetAlan,T.EnvantereGirisTarihi,
                    IIF(T.KatMulkiyeti=1,'Kat Mülkiyeti Var','Kat Mülkiyeti Yok') KatMulkiyeti,
                    IIF(T.KatIrtifaki=1,'Kat Irtifaki Var','Kat Irtifaki Yok') KatIrtifaki,
                    IIF(T.AltBolum=1,'Kat Alt Bölüm Var','Kat Alt Bölüm Yok') AltBolum,
                    T.TapuTarihi,T.TapuIslemTarihi,T.EmlakSicilNo,T.SigortaDurumu,T.Aciklama,T.EmlakBeyanDegeri,T.TahminiRayicDegeri,
                    T.YaklasikPiyasaDegeri,T.MuhasebeyeKayitliDeger,T.MalikSayisi,T.BagimsizBolumSayisi,T.YapiTarzi,T.InsaatinSinifi,T.ArazininCinsi,
                    T.Id TasinmazId,G.Id SozlesmeId,H.Adi,G.IlkSozlesmeTar,G.SozBasTar BaslamaTarihi,H.KiralamaAmaci,H.Adres KiraciAdresi,H.Ili,H.Ilcesi,
                    G.OdemeSekli,G.KiraBedeli,G.ArtisAyi,YEAR(G.SozBasTar)-YEAR(G.IlkSozlesmeTar) KiraSuresi,T.SatisPlani,T.SatisPlaniAciklama
                FROM Tasinmaz_Table T
                    LEFT OUTER JOIN TasinmazBagis_Table A ON A.TasinmazId=T.Id
                    LEFT OUTER JOIN TasinmazBagisci_Table B ON B.Id=A.BagisciId
                    LEFT JOIN IL_Table C ON C.Id=T.IlId LEFT JOIN ILCE_Table D ON D.Id=T.IlceId LEFT JOIN Bolge_Table E ON E.Id=C.BolgeId
                    OUTER APPLY (SELECT TOP 1 * FROM SozlesmeTasinmaz_Table F WHERE F.TasinmazId=T.Id ORDER BY F.SozlesmeId DESC) F
                    LEFT JOIN KiraSozlesme_Table G ON G.Id=F.SozlesmeId LEFT JOIN Kiraci_Table H ON H.Id=G.KiraciId
                WHERE T.EnvanterdeMi=1"), "");
        }
        public DataTable SelectSalesList()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT T.Adres, T.Ili, T.Ilcesi, T.AdaNo, T.ParselNo, T.Yuzolcumu, T.VakifHissesi,
                    T.EnvanterdenCikmaBedeli AS SatisBedeli, T.EnvanterdenCikmaTarihi AS SatisTarihi, T.Aciklama
                FROM Tasinmaz_Table T
                WHERE T.EnvanterdeMi=0
                    AND (T.EnvanterdenCikmaSebebi LIKE N'%Satış%' OR T.EnvanterdenCikmaSebebi LIKE N'%Kamulaştırma%')
                ORDER BY T.EnvanterdenCikmaTarihi DESC, T.Id DESC"), "");
        }

        public DataTable SelectAllOutOfInventoryReport()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT ROW_NUMBER() OVER(ORDER BY T.Id) AS Sirano,T.Id,T.Id TasinmazId,B.Adi+' '+B.Soyadi Bagisci,B.Id BagisciId,T.BagisYili,A.BagisTarihi,
                    T.Cinsi,T.Ili,T.Ilcesi,T.Ili+'/'+T.Ilcesi IliIlcesi,T.SigortaDurumu,T.Adres,T.Adres+' '+T.Ili+'/'+T.Ilcesi AdresIlIlce,
                    T.MulkiyetSekli,T.KiraDurumu,IIF(T.KatMulkiyeti=1,'Kat Mülkiyeti Var','Kat Mülkiyeti Yok') KatMulkiyeti,
                    T.SorumluBolge,T.EdinmeSekli,T.BagisYili,T.EmlakSicilNo,T.EmlakBeyanDegeri,T.TahminiRayicDegeri,T.TapuTarihi,
                    T.AdaNo,T.ParselNo,T.PaftaNo,T.Yuzolcumu,T.ArsaPayi,T.VakifHissesi,T.YevmiyeNo,T.CiltNo,T.SahifeNo,T.KullanimSekli,
                    T.TasinmazFoto,T.TasinmazFoto1,T.TasinmazFoto2,T.TapuFoto,T.KrokiFoto,T.TahkikatFoto,T.Nitelik,T.BulunduguKat,T.Aciklama,
                    T.EnvantereGirisTarihi,YEAR(T.EnvanterdenCikmaTarihi) EnvanterdenCikmaYili,T.EnvanterdenCikmaTarihi,T.EnvanterdenCikmaSebebi,T.EnvanterdenCikmaBedeli
                FROM Tasinmaz_Table T LEFT JOIN TasinmazBagis_Table A ON A.TasinmazId=T.Id LEFT JOIN TasinmazBagisci_Table B ON B.Id=A.BagisciId
                WHERE T.EnvanterdeMi=0"), "");
        }

        public DataTable SelectInventoryById(int id)
        {
            SqlQuery query = new SqlQuery(
                "SELECT * FROM Tasinmaz_Table WHERE EnvanterdeMi=1 AND Id=@Id");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectInventory()
        {
            return db.SelectFromDb(new SqlQuery(
                "SELECT * FROM Tasinmaz_Table WHERE EnvanterdeMi=1"), "");
        }
        public DataTable SelectInventoryByIlAdi(string ilAdi) { SqlQuery q = new SqlQuery("SELECT * FROM Tasinmaz_Table WHERE EnvanterdeMi=1 AND Ili=@IlAdi"); q.AddParameter("@IlAdi", ilAdi); return db.SelectFromDb(q, ""); }
        public DataTable SelectOutOfInventoryById(int id) { SqlQuery q = new SqlQuery("SELECT *,Convert(nvarchar,replace (EnvanterdenCikmaBedeli,'.',',')) as EnvanterdenCikmaBedeli FROM Tasinmaz_Table WHERE EnvanterdeMi=0 AND Id=@Id"); q.AddParameter("@Id", id); return db.SelectFromDb(q, ""); }
        public DataTable SelectInventoryValueTotal(string column, int bolgeId, int allRegion, int headquarters)
        {
            string filter = bolgeId == allRegion || bolgeId == headquarters ? string.Empty : " AND E.Id=@BolgeId";
            SqlQuery q = new SqlQuery("SELECT SUM(T." + column + ") Toplam FROM Tasinmaz_Table T LEFT JOIN Il_Table C ON C.Id=T.IlId LEFT JOIN Ilce_Table D ON D.Id=T.IlceId LEFT JOIN Bolge_Table E ON E.Id=C.BolgeId WHERE T.EnvanterdeMi=1" + filter);
            if (!string.IsNullOrEmpty(filter)) q.AddParameter("@BolgeId", bolgeId);
            return db.SelectFromDb(q, "");
        }
        public DataTable SelectFilteredValueTotal(string column, string filterColumn, string filterValue)
        {
            SqlQuery q = new SqlQuery("SELECT SUM(" + column + ") Toplam FROM Tasinmaz_Table WHERE EnvanterdeMi=1 AND " + filterColumn + "=@FilterValue");
            q.AddParameter("@FilterValue", filterValue);
            return db.SelectFromDb(q, "");
        }
        public DataTable SelectCountByIl(string countColumn, string ilAdi, string mulkiyetSekli, string value, string valueColumn)
        {
            SqlQuery q = new SqlQuery("SELECT COUNT(" + countColumn + ") Adet FROM Tasinmaz_Table WHERE EnvanterdeMi=1 AND Ili=@IlAdi AND MulkiyetSekli=@MulkiyetSekli AND " + valueColumn + "=@Value");
            q.AddParameter("@IlAdi", ilAdi);
            q.AddParameter("@MulkiyetSekli", mulkiyetSekli);
            q.AddParameter("@Value", value);
            return db.SelectFromDb(q, "");
        }
        public DataTable SelectCountByBolge(string countColumn, int bolgeId, string value, string valueColumn, int allRegion, int headquarters)
        {
            string regionFilter = bolgeId == allRegion || bolgeId == headquarters ? string.Empty : " AND D.Id=@BolgeId";
            SqlQuery q = new SqlQuery("SELECT COUNT(" + countColumn + ") Adet FROM Tasinmaz_Table A LEFT JOIN Il_Table B ON B.Id=A.IlId LEFT JOIN Bolge_Table D ON D.Id=B.BolgeId WHERE A.EnvanterdeMi=1" + regionFilter + " AND " + valueColumn + "=@Value");
            if (!string.IsNullOrEmpty(regionFilter)) q.AddParameter("@BolgeId", bolgeId);
            q.AddParameter("@Value", value);
            return db.SelectFromDb(q, "");
        }
        public DataTable SelectCountByBolgeFilters(string countColumn, string primaryColumn, string primaryValue, string kiraDurumu, string mulkiyetSekli, string kirayaUygunluk, int bolgeId, int allRegion, int headquarters)
        {
            string regionFilter = bolgeId == allRegion || bolgeId == headquarters ? string.Empty : " AND D.Id=@BolgeId";
            string optionalFilters = string.Empty;
            SqlQuery q = new SqlQuery();
            if (!string.IsNullOrEmpty(kiraDurumu)) { optionalFilters += " AND KiraDurumu=@KiraDurumu"; q.AddParameter("@KiraDurumu", kiraDurumu); }
            if (!string.IsNullOrEmpty(mulkiyetSekli)) { optionalFilters += " AND MulkiyetSekli=@MulkiyetSekli"; q.AddParameter("@MulkiyetSekli", mulkiyetSekli); }
            if (!string.IsNullOrEmpty(kirayaUygunluk)) { optionalFilters += " AND KirayaUygunluk=@KirayaUygunluk"; q.AddParameter("@KirayaUygunluk", kirayaUygunluk); }
            if (!string.IsNullOrEmpty(regionFilter)) q.AddParameter("@BolgeId", bolgeId);
            string primaryFilter = string.IsNullOrEmpty(primaryColumn) ? string.Empty : " AND " + primaryColumn + "=@PrimaryValue";
            if (!string.IsNullOrEmpty(primaryFilter)) q.AddParameter("@PrimaryValue", primaryValue);
            q.Sql = "SELECT COUNT(" + countColumn + ") Adet FROM Tasinmaz_Table A LEFT JOIN Il_Table B ON B.Id=A.IlId LEFT JOIN Bolge_Table D ON D.Id=B.BolgeId WHERE A.EnvanterdeMi=1" + regionFilter + primaryFilter + optionalFilters;
            return db.SelectFromDb(q, "");
        }
        public DataTable SelectNext(int id) { SqlQuery q = new SqlQuery("SELECT * FROM Tasinmaz_Table WHERE EnvanterdeMi=1 AND Id>@Id ORDER BY Id"); q.AddParameter("@Id", id); return db.SelectFromDb(q, ""); }
        public DataTable SelectPrev(int id) { SqlQuery q = new SqlQuery("SELECT * FROM Tasinmaz_Table WHERE EnvanterdeMi=1 AND Id<@Id ORDER BY Id DESC"); q.AddParameter("@Id", id); return db.SelectFromDb(q, ""); }
        public DataTable SelectExtreme(bool max) { return db.SelectFromDb(new SqlQuery("SELECT " + (max ? "MAX" : "MIN") + "(Id) Id FROM Tasinmaz_Table WHERE EnvanterdeMi=1"), ""); }

        public int Insert<T>(T entity, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = queryBuilder.BuildInsert(entity, "Tasinmaz_Table");
            SetTapuKayitTarihiParameterType(query);
            return db.Insert(query, transaction, context);
        }

        public bool Update<T>(T entity, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = queryBuilder.BuildUpdate(entity, "Tasinmaz_Table");
            SetTapuKayitTarihiParameterType(query);
            return db.Update2Db(query, transaction, context);
        }

        private static void SetTapuKayitTarihiParameterType(SqlQuery query)
        {
            var parameter = query.Parameters.Find(p => p.ParameterName == "@TapuKayitTarihi");
            if (parameter != null) parameter.SqlDbType = SqlDbType.Date;
        }

        public bool UpdatePhotos(int id, IDictionary<string, string> photos, DateTime changedAt, string changedBy,
            SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery();
            List<string> assignments = new List<string>();
            foreach (KeyValuePair<string, string> photo in photos)
            {
                if (!PhotoColumns.Contains(photo.Key))
                    throw new ArgumentException("Geçersiz taşınmaz fotoğraf alanı.", "photos");

                assignments.Add(photo.Key + "=@" + photo.Key);
                query.AddParameter("@" + photo.Key, photo.Value);
            }

            query.Sql = "UPDATE Tasinmaz_Table SET " + string.Join(", ", assignments) +
                ", DegistirmeTarihi=@ChangedAt, Degistiren=@ChangedBy WHERE Id=@Id";
            query.AddParameter("@Id", id);
            query.AddParameter("@ChangedAt", changedAt);
            query.AddParameter("@ChangedBy", changedBy);
            return db.UpdateExactlyOne(query, transaction, context);
        }

        public bool CanRemovePhotoFile(string photoName, SqlTransactionContext transaction, PortalLogContext context)
        {
            if (string.IsNullOrWhiteSpace(photoName) || PhotoColumns.Contains(photoName, StringComparer.OrdinalIgnoreCase))
                return false;

            SqlQuery query = new SqlQuery("SELECT TOP (1) Id FROM Tasinmaz_Table WHERE @PhotoName IN (" +
                string.Join(", ", PhotoColumns) + ")");
            query.AddParameter("@PhotoName", photoName);
            DataTable rows = db.SelectFromDb(query, transaction, context);
            return rows == null || rows.Rows.Count == 0;
        }

        public bool Delete(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            return db.DeleteFromDb(queryBuilder.BuildDelete("Tasinmaz_Table", id), transaction, context);
        }

        public bool UpdateInsuranceStatus(int id, string status, DateTime changedAt, string changedBy,
            SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery(@"
                UPDATE Tasinmaz_Table SET SigortaDurumu=@Status, DegistirmeTarihi=@ChangedAt, Degistiren=@ChangedBy
                WHERE Id=@Id;
                IF @@ROWCOUNT <> 1 THROW 50001, N'Taşınmazın sigorta durumu güncellenemedi.', 1;");
            query.AddParameter("@Id", id);
            query.AddParameter("@Status", (object)status ?? DBNull.Value);
            query.AddParameter("@ChangedAt", changedAt);
            query.AddParameter("@ChangedBy", changedBy);
            return db.Update2Db(query, transaction, context);
        }

        public bool UpdateDonor(int id, int donorId, string name, DateTime changedAt, string changedBy,
            SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery(@"
                UPDATE Tasinmaz_Table SET BagisciId=@DonorId, Bagisci=@Name,
                    DegistirmeTarihi=@ChangedAt, Degistiren=@ChangedBy
                WHERE Id=@Id;
                IF @@ROWCOUNT <> 1 THROW 50001, N'Taşınmazın bağışçı bilgisi güncellenemedi.', 1;");
            query.AddParameter("@Id", id);
            query.AddParameter("@DonorId", donorId);
            query.AddParameter("@Name", name);
            query.AddParameter("@ChangedAt", changedAt);
            query.AddParameter("@ChangedBy", changedBy);
            return db.Update2Db(query, transaction, context);
        }
    }
}
