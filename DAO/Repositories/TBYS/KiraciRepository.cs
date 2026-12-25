using DAO.Ortak;
using Utility.Logging;
using System;
using System.Data;
using System.Text;
using Utility.ProjeGlobal;

namespace DAO.Repositories.TBYS
{
    public class KiraciRepository
    {
        private readonly TbysSqlExecutor db;

        public KiraciRepository()
        {
            db = new TbysSqlExecutor("KiraciRepository");
        }

        public KiraciRepository(PortalLogContext context)
        {
            db = new TbysSqlExecutor(context, "KiraciRepository");
        }

        public DataTable SelectById(int id)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM Kiraci_Table WHERE Id=@Id");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectAll()
        {
            return db.SelectFromDb(new SqlQuery("SELECT * FROM Kiraci_Table"), "");
        }

        public DataTable SelectActiveTenants()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT S.DosyaNo,A.*
                FROM Kiraci_Table A
                INNER JOIN KiraSozlesme_Table S ON S.KiraciId=A.Id AND S.Aktif=1
                INNER JOIN OdemePlani_Table O ON O.Id=(SELECT TOP 1 Id FROM OdemePlani_Table WHERE SozlesmeId=S.Id)
                ORDER BY CASE WHEN DosyaNo=0 THEN 2 ELSE 1 END,ISNULL(DosyaNo,999999), S.Id, A.Id"), "");
        }
        public DataTable SelectAllReturnJson()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT ROW_NUMBER() OVER (ORDER BY CASE WHEN DosyaNo=0 THEN 2 ELSE 1 END,ISNULL(DosyaNo,999999), S.Id, A.Id) AS Sirano,
                    S.DosyaNo, A.Id KiraciId, Adi,Soyadi,TCKimlikNo,VergiDairesi,VergiNo, A.Ilcesi +'-'+ A.Ili IlIlce, Semt,A.Adres,A.Telefon,A.Eposta, A.KiralamaAmaci,A.Aciklama,
                    S.Id SozlesmeId,S.Aktif
                FROM Kiraci_Table A
                    LEFT JOIN KiraSozlesme_Table S On S.KiraciId=A.Id AND S.Aktif=1
                    LEFT JOIN SozlesmeTasinmaz_Table C On C.Id=(Select top 1 Id from SozlesmeTasinmaz_Table where SozlesmeId=S.ID)
                    LEFT JOIN Tasinmaz_Table D On D.Id=C.TasinmazId
                ORDER BY CASE WHEN DosyaNo=0 THEN 2 ELSE 1 END,ISNULL(DosyaNo,999999), S.Id, A.Id"), "");
        }
        public DataTable SelectAllReturnDataTable(string secim, int bolgeId)
        {
            return SelectAllReturnDataTable(secim, bolgeId, false);
        }

        public DataTable SelectForTenantList(string secim, int bolgeId)
        {
            return SelectAllReturnDataTable(secim, bolgeId, true);
        }

        private DataTable SelectAllReturnDataTable(string secim, int bolgeId, bool includeLatestContract)
        {
            bool active = secim == ProjeConstants.KIRASOZLESME_AKTIF_INT.ToString();
            if (active || secim == ProjeConstants.KIRASOZLESME_AKTIF_DEGIL_INT.ToString())
            {
                string columns = TenantExcelColumns;
                if (includeLatestContract)
                    columns = "A.Id AS SonSozlesmeId, " + (active ? TenantExcelColumns : FormerTenantColumns);

                return SelectTenantsByContractStatus(bolgeId, active, columns);
            }

            StringBuilder sql = new StringBuilder(@"
                SELECT " + (includeLatestContract ? @"
                    (SELECT TOP (1) K.Id FROM KiraSozlesme_Table K
                     WHERE K.KiraciId=A.Id AND K.Aktif=S.Aktif
                     ORDER BY K.SozBasTar DESC) AS SonSozlesmeId," : "") + @"
                    C.IlAdi Ili,D.IlceAdi Ilcesi,D.IlceAdi, D.IlceAdi +'-'+ C.IlAdi As IlIlce,
                    E.KisaAdi As Bolge,A.Id KiraciId, A.Adi, Soyadi, MAX(SozBasTar), COUNT(KiraciId),
                    MAX(S.Id) SozlesmeId,S.Aktif, S.KiraBedeli,S.OdemeSekli,TCKimlikNo,VergiDairesi,VergiNo, Semt,
                    A.Adres,A.Telefon,A.Eposta, A.KiralamaAmaci,A.Aciklama
                FROM KiraSozlesme_Table S RIGHT JOIN Kiraci_Table A ON A.Id=S.KiraciId
                LEFT JOIN Il_Table C ON C.Id=A.IlId LEFT JOIN Ilce_Table D ON D.Id=A.IlceId LEFT JOIN Bolge_Table E ON E.Id=C.BolgeId
                WHERE 1=1 ");
            SqlQuery query = new SqlQuery();
            if (!secim.Equals(ProjeConstants.KIRASOZLESME_AKTIF_HEPSI_INT.ToString())) { sql.Append(" AND S.Aktif=@Aktif "); query.AddParameter("@Aktif", secim); }
            if (bolgeId != ProjeConstants.HEPSI_INT && bolgeId != ProjeConstants.BOLGE_GENELMUDURLUK_INT) { sql.Append(" AND S.BolgeId=@BolgeId "); query.AddParameter("@BolgeId", bolgeId); }
            sql.Append(@" GROUP BY A.Id,A.Adi,Soyadi,TCKimlikNo,VergiDairesi,VergiNo,D.IlceAdi,C.IlAdi,D.IlceAdi +'-'+ C.IlAdi,E.KisaAdi,
                Semt,A.Adres,A.Telefon,A.Eposta,A.KiralamaAmaci,A.Aciklama,S.Aktif,S.KiraBedeli,S.OdemeSekli ORDER BY A.Adi ");
            query.Sql = sql.ToString();
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectByBolge(string aktif, string bolge)
        {
            string activeFilter = aktif.Equals(ProjeConstants.KIRASOZLESME_AKTIF_HEPSI_INT.ToString()) ? "" : " WHERE A.Aktif=@Aktif ";
            string regionFilter = bolge.Equals(ProjeConstants.BOLGE_HEPSI) ? "" : (string.IsNullOrEmpty(activeFilter) ? " WHERE A.Bolge=@Bolge " : " AND A.Bolge=@Bolge ");
            SqlQuery query = new SqlQuery(string.Format(@"
                SELECT A.Id SozlesmeId,A.IlkSozlesmeTar,A.SozBasTar,A.SozBitTar,A.SozlesmeDurumu,A.KiraBedeli,A.OdemeSekli,A.TeminatTutari,A.Aktif,
                    B.Id KiraciId,B.Adi,B.Soyadi,B.Adres KiraciAdresi,B.Ili KiraciIli,B.Ilcesi KiraciIlcesi
                FROM KiraSozlesme_Table A LEFT JOIN Kiraci_Table B ON B.Id=A.KiraciId {0}{1}", activeFilter, regionFilter));
            if (!aktif.Equals(ProjeConstants.KIRASOZLESME_AKTIF_HEPSI_INT.ToString())) query.AddParameter("@Aktif", aktif);
            if (!bolge.Equals(ProjeConstants.BOLGE_HEPSI)) query.AddParameter("@Bolge", bolge);
            return db.SelectFromDb(query, "");
        }

        private const string FormerTenantColumns = @"
            A.KiraciId, B.Adi, A.Aktif, B.Soyadi, A.Id AS SozlesmeId,
            F.IlAdi AS Ili, D.IlceAdi AS Ilcesi, D.IlceAdi, D.IlceAdi +'-'+ F.IlAdi AS IlIlce, E.KisaAdi AS Bolge,
            B.TCKimlikNo, B.VergiDairesi, B.VergiNo, B.Semt, B.Adres, B.Telefon, B.Eposta, B.KiralamaAmaci";

        // Keep the existing Excel column order and the names assigned to the two unnamed aggregates.
        private const string TenantExcelColumns = @"
            F.IlAdi AS Ili, D.IlceAdi AS Ilcesi, D.IlceAdi, D.IlceAdi +'-'+ F.IlAdi AS IlIlce,
            E.KisaAdi AS Bolge, A.KiraciId, B.Adi, B.Soyadi, A.SozBasTar AS Column1, A.SozlesmeSayisi AS Column2,
            A.Id AS SozlesmeId, A.Aktif, A.KiraBedeli, A.OdemeSekli, B.TCKimlikNo, B.VergiDairesi, B.VergiNo,
            B.Semt, B.Adres, B.Telefon, B.Eposta, B.KiralamaAmaci, B.Aciklama";

        public DataTable SelectWithoutActiveContract(int bolgeId)
        {
            return SelectTenantsByContractStatus(bolgeId, false, FormerTenantColumns);
        }

        private DataTable SelectTenantsByContractStatus(int bolgeId, bool active, string columns)
        {
            bool filterByRegion = bolgeId != ProjeConstants.HEPSI_INT && bolgeId != ProjeConstants.BOLGE_GENELMUDURLUK_INT;
            // An active contract in any region excludes the tenant from the former tenant list.
            string excludeActiveTenants = active ? "" : @"
                AND NOT EXISTS (
                    SELECT 1 FROM KiraSozlesme_Table C WHERE C.KiraciId=A.KiraciId AND C.Aktif=1
                )";
            SqlQuery query = new SqlQuery(@"
                WITH SiraliSozlesmeler AS (
                    SELECT S.Id, S.KiraciId, S.Aktif, S.BolgeId, S.SozBasTar, S.KiraBedeli, S.OdemeSekli,
                        COUNT(*) OVER (PARTITION BY S.KiraciId) AS SozlesmeSayisi,
                        ROW_NUMBER() OVER (PARTITION BY S.KiraciId ORDER BY S.SozBasTar DESC, S.Id DESC) AS Sira
                    FROM KiraSozlesme_Table S
                    WHERE S.Aktif=@Aktif " + (filterByRegion ? "AND S.BolgeId=@BolgeId" : "") + @"
                )
                SELECT " + columns + @"
                FROM SiraliSozlesmeler A
                INNER JOIN Kiraci_Table B ON B.Id=A.KiraciId
                LEFT JOIN Il_Table F ON F.Id=B.IlId
                LEFT JOIN Ilce_Table D ON D.Id=B.IlceId
                LEFT JOIN Bolge_Table E ON E.Id=A.BolgeId
                WHERE A.Sira=1 " + excludeActiveTenants + @"
                ORDER BY B.Adi, A.KiraciId");
            query.AddParameter("@Aktif", active);
            if (filterByRegion) query.AddParameter("@BolgeId", bolgeId);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectByFilter(string filter)
        {
            SqlQuery query = new SqlQuery(@"SELECT A.*,B.*,B.Id SozlesmeId FROM Kiraci_Table A
                INNER JOIN KiraSozlesme_Table B ON B.KiraciId=A.Id AND B.Id in (SELECT Top 1 Id FROM KiraSozlesme_Table WHERE KiraciId=A.Id ORDER BY SozBitTar DESC)
                WHERE Adi like @Filter OR TCKimlikNo like @Filter OR Telefon like @Filter OR Adres like @Filter
                ORDER BY SozBasTar DESC,Aktif DESC,KiraciId");
            query.AddParameter("@Filter", "%" + filter + "%");
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectByFilterSimple(string filter)
        {
            SqlQuery query = new SqlQuery(@"SELECT Id KiraciId,Adi,Soyadi,TCKimlikNo,Ili,Ilcesi,Adres,Telefon FROM Kiraci_Table
                WHERE Adi like @Filter OR TCKimlikNo like @Filter OR Telefon like @Filter OR Adres like @Filter ORDER BY KiraciId");
            query.AddParameter("@Filter", "%" + filter + "%");
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectNext(int id) { SqlQuery q = new SqlQuery("SELECT * FROM Kiraci_Table WHERE Id > @Id ORDER BY Id"); q.AddParameter("@Id", id); return db.SelectFromDb(q, ""); }
        public DataTable SelectPrevious(int id) { SqlQuery q = new SqlQuery("SELECT * FROM Kiraci_Table WHERE Id < @Id ORDER BY Id DESC"); q.AddParameter("@Id", id); return db.SelectFromDb(q, ""); }
        public DataTable SelectMax() { return db.SelectFromDb(new SqlQuery("SELECT * FROM Kiraci_Table ORDER BY Id DESC"), ""); }
        public DataTable SelectMin() { return db.SelectFromDb(new SqlQuery("SELECT * FROM Kiraci_Table ORDER BY Id"), ""); }
        public DataTable SelectByName(string adi, string soyadi)
        {
            SqlQuery query = new SqlQuery(@"SELECT A.* FROM Kiraci_Table A INNER JOIN KiraSozlesme_Table B ON B.KiraciId=A.Id
                AND B.Id IN (SELECT MAX(Id) FROM KiraSozlesme_Table WHERE KiraciId=A.Id GROUP BY KiraciId) WHERE Adi Like @Adi");
            query.AddParameter("@Adi", "%" + adi.Trim() + "%");
            if (!string.IsNullOrEmpty(soyadi)) { query.Sql += " AND Soyadi LIKE @Soyadi"; query.AddParameter("@Soyadi", "%" + soyadi + "%"); }
            query.Sql += " ORDER BY B.SozBasTar DESC";
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectById(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM Kiraci_Table WITH (UPDLOCK, HOLDLOCK) WHERE Id=@Id");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, transaction, context);
        }

        public int Insert<T>(T entity, SqlTransactionContext transaction, PortalLogContext context) { return db.Insert(new CrudQueryBuilder().BuildInsert(entity, "Kiraci_Table"), transaction, context); }
        public bool Update<T>(T entity, SqlTransactionContext transaction, PortalLogContext context) { return db.Update2Db(new CrudQueryBuilder().BuildUpdate(entity, "Kiraci_Table"), transaction, context); }
        public bool Delete(int id, SqlTransactionContext transaction, PortalLogContext context) { return db.DeleteFromDb(new CrudQueryBuilder().BuildDelete("Kiraci_Table", id), transaction, context); }
    }
}
