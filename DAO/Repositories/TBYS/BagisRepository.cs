using DAO.Ortak;
using Utility.Logging;
using System;
using System.Data;

namespace DAO.Repositories.TBYS
{
    public class BagisRepository
    {
        private readonly TbysSqlExecutor db;
        private readonly CrudQueryBuilder queryBuilder;

        public BagisRepository()
        {
            db = new TbysSqlExecutor("BagisRepository");
            queryBuilder = new CrudQueryBuilder();
        }

        public BagisRepository(PortalLogContext context)
        {
            db = new TbysSqlExecutor(context, "BagisRepository");
            queryBuilder = new CrudQueryBuilder();
        }

        public DataTable SelectById(int id)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM TasinmazBagis_Table WHERE Id=@Id");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectAll()
        {
            return db.SelectFromDb(new SqlQuery("SELECT * FROM TasinmazBagis_Table"), "");
        }

        public DataTable SelectByBagisciId(int bagisciId)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM TasinmazBagis_Table WHERE BagisciId=@BagisciId");
            query.AddParameter("@BagisciId", bagisciId);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectByTasinmazId(int tasinmazId)
        {
            SqlQuery query = new SqlQuery("SELECT TOP (1) * FROM TasinmazBagis_Table WHERE TasinmazId=@TasinmazId ORDER BY Id");
            query.AddParameter("@TasinmazId", tasinmazId);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectBagisciBagisYilVeTarihleri()
        {
            SqlQuery query = new SqlQuery(@"
                SELECT DISTINCT B.BagisciId, T.BagisYili, B.BagisTarihi
                FROM TasinmazBagis_Table B
                    INNER JOIN Tasinmaz_Table T ON T.Id=B.TasinmazId
                WHERE B.BagisciId IS NOT NULL
                ORDER BY B.BagisciId, B.BagisTarihi");
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectByBagisciIdGroupByKullanimSekli(int bagisciId)
        {
            SqlQuery query = new SqlQuery(@"
                SELECT B.KullanimSekli,COUNT(A.Id) Adet,B.Ili, SUM(B.TahminiRayicDegeri) TahminiRayic,
                    SUM(NULLIF(B.YaklasikPiyasaDegeri, 0)) AS YaklasikPiyasaDegeri
                FROM TasinmazBagis_Table A
                    INNER JOIN Tasinmaz_Table B ON B.Id=A.TasinmazId
                WHERE A.BagisciId=@BagisciId
                GROUP BY B.KullanimSekli,B.Ili");
            query.AddParameter("@BagisciId", bagisciId);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectByBagisciIdAsJson(int bagisciId)
        {
            SqlQuery query = new SqlQuery(@"
                SELECT A.Id BagisciId, A.Adi, A.Soyadi, C.Id TasinmazId, C.Adres
                FROM TasinmazBagisci_Table A
                    INNER JOIN TasinmazBagis_Table B ON B.BagisciId=A.Id
                    INNER JOIN Tasinmaz_Table C ON C.Id=B.TasinmazId AND C.EnvanterdeMi=1
                WHERE B.BagisciId=@BagisciId");
            query.AddParameter("@BagisciId", bagisciId);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectTasinmazByBagisciId(int bagisciId, string[] envanterdenCikmaSebepleri)
        {
            bool includeSatisVsDahil = envanterdenCikmaSebepleri != null;
            string sebepInClause = includeSatisVsDahil
                ? string.Join(",", CreateParameterNames(envanterdenCikmaSebepleri.Length))
                : string.Empty;
            string inventoryFilter = includeSatisVsDahil
                ? "AND (A.EnvanterdeMi=1 OR (A.EnvanterdeMi=0 AND A.EnvanterdenCikmaSebebi IN (" + sebepInClause + ")))"
                : "AND A.EnvanterdeMi=1";
            string envanterColumns = includeSatisVsDahil
                ? ",A.EnvanterdeMi,A.EnvanterdenCikmaSebebi,A.YaklasikPiyasaDegeri,COALESCE(C.IlAdi+'-'+D.IlceAdi,C.IlAdi,D.IlceAdi) AS IlVeIlce"
                : string.Empty;
            SqlQuery query = new SqlQuery(@"
                SELECT ROW_NUMBER() OVER (ORDER BY A.Id,B.BagisTarihi) AS Sirano,
                    A.Id TasinmazId,A.TahminiRayicDegeri,A.Cinsi,A.KullanimSekli,A.Adres,
                    A.MulkiyetSekli,A.KiraDurumu,A.EmlakBeyanDegeri,A.TahminiRayicDegeri" + envanterColumns + @",
                    B.Id BagisId,B.BagisYili,
                    D.IlceAdi +'-'+C.IlAdi IlIlce,B.BagisTarihi
                FROM TasinmazBagis_Table B
                INNER JOIN Tasinmaz_Table A ON A.Id=B.TasinmazId
                LEFT JOIN Il_Table C ON C.IlAdi=A.Ili
                LEFT JOIN Ilce_Table D ON D.IlceAdi=A.Ilcesi AND D.IlId=C.Id
                WHERE B.BagisciId=@BagisciId " + inventoryFilter + @"
                ORDER BY A.Id,B.BagisTarihi");
            query.AddParameter("@BagisciId", bagisciId);
            if (includeSatisVsDahil)
            {
                for (int i = 0; i < envanterdenCikmaSebepleri.Length; i++)
                    query.AddParameter("@Sebep" + i, envanterdenCikmaSebepleri[i]);
            }
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectSumTahminiRayicByBagisciId(int bagisciId)
        {
            SqlQuery query = new SqlQuery(@"
                SELECT SUM(TahminiRayicDegeri) Toplam
                FROM TasinmazBagis_Table A
                INNER JOIN Tasinmaz_Table B ON B.Id=A.TasinmazId AND B.EnvanterdeMi=1
                WHERE A.BagisciId=@BagisciId");
            query.AddParameter("@BagisciId", bagisciId);
            return db.SelectFromDb(query, "");
        }

        private static string[] CreateParameterNames(int count)
        {
            string[] names = new string[count];
            for (int i = 0; i < count; i++) names[i] = "@Sebep" + i;
            return names;
        }

        public DataTable SelectByTasinmazId(int tasinmazId, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery("SELECT TOP (1) * FROM TasinmazBagis_Table WITH (UPDLOCK, HOLDLOCK) WHERE TasinmazId=@TasinmazId ORDER BY Id");
            query.AddParameter("@TasinmazId", tasinmazId);
            return db.SelectFromDb(query, transaction, context);
        }

        public DataTable SelectById(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM TasinmazBagis_Table WITH (UPDLOCK, HOLDLOCK) WHERE Id=@Id");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, transaction, context);
        }

        public DataTable SelectInventoryDonations(int propertyId, SqlTransactionContext transaction, PortalLogContext context)
        {
            var query = new SqlQuery(@"SELECT Id, Envanterde FROM dbo.TasinmazBagis_Table WITH (UPDLOCK, HOLDLOCK)
                WHERE TasinmazId=@Id AND (Envanterde=1 OR Envanterde IS NULL) ORDER BY Id");
            query.AddParameter("@Id", propertyId);
            return db.SelectFromDb(query, transaction, context);
        }

        public bool MarkOutOfInventory(int id, int propertyId, SqlTransactionContext transaction, PortalLogContext context)
        {
            var query = new SqlQuery(@"UPDATE dbo.TasinmazBagis_Table SET Envanterde=0, Degistiren=@Kullanici,
                DegistirmeTarihi=@Tarih WHERE Id=@Id AND TasinmazId=@TasinmazId");
            query.AddParameter("@Id", id);
            query.AddParameter("@TasinmazId", propertyId);
            query.AddParameter("@Kullanici", context.UserLogin);
            query.AddParameter("@Tarih", DateTime.Now);
            return db.UpdateExactlyOne(query, transaction, context);
        }

        public DataTable SelectExitedDonations(int propertyId, SqlTransactionContext transaction, PortalLogContext context)
        {
            var query = new SqlQuery(@"SELECT Id, Envanterde FROM dbo.TasinmazBagis_Table WITH (UPDLOCK, HOLDLOCK)
                WHERE TasinmazId=@Id AND Envanterde=0 ORDER BY Id");
            query.AddParameter("@Id", propertyId);
            return db.SelectFromDb(query, transaction, context);
        }

        public bool MarkInInventory(int id, int propertyId, SqlTransactionContext transaction, PortalLogContext context)
        {
            var query = new SqlQuery(@"UPDATE dbo.TasinmazBagis_Table SET Envanterde=1, Degistiren=@Kullanici,
                DegistirmeTarihi=@Tarih WHERE Id=@Id AND TasinmazId=@TasinmazId AND Envanterde=0");
            query.AddParameter("@Id", id);
            query.AddParameter("@TasinmazId", propertyId);
            query.AddParameter("@Kullanici", context.UserLogin);
            query.AddParameter("@Tarih", DateTime.Now);
            return db.UpdateExactlyOne(query, transaction, context);
        }

        public int Insert<T>(T entity, SqlTransactionContext transaction, PortalLogContext context)
        {
            return db.Insert(queryBuilder.BuildInsert(entity, "TasinmazBagis_Table"), transaction, context);
        }

        public bool Update<T>(T entity, SqlTransactionContext transaction, PortalLogContext context)
        {
            return db.Update2Db(queryBuilder.BuildUpdate(entity, "TasinmazBagis_Table"), transaction, context);
        }

        public bool UpdateDonationDate(int id, int propertyId, DateTime? donationDate, DateTime changedAt,
            string changedBy, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery(@"UPDATE TasinmazBagis_Table
                SET BagisTarihi=@BagisTarihi, BagisYili=COALESCE(YEAR(@BagisTarihi), BagisYili),
                    DegistirmeTarihi=@ChangedAt, Degistiren=@ChangedBy
                WHERE Id=@Id AND TasinmazId=@TasinmazId");
            query.AddParameter("@Id", id);
            query.AddParameter("@TasinmazId", propertyId);
            query.AddParameter("@BagisTarihi", donationDate);
            query.AddParameter("@ChangedAt", changedAt);
            query.AddParameter("@ChangedBy", changedBy);
            return db.Update2Db(query, transaction, context);
        }

        public bool Delete(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            return db.DeleteFromDb(queryBuilder.BuildDelete("TasinmazBagis_Table", id), transaction, context);
        }
    }
}
