using DAO.Ortak;
using System;
using System.Data;
using System.Diagnostics;
using Utility.Logging;

namespace DAO.Repositories.IKYS
{
    public class MaasHareketRepository
    {
        private readonly DbClass db;
        private readonly CrudQueryBuilder queryBuilder;

        public MaasHareketRepository() : this(new DbClass()) { }
        public MaasHareketRepository(DbClass db)
        {
            if (db == null) throw new ArgumentNullException("db");
            this.db = db;
            queryBuilder = new CrudQueryBuilder();
        }
        public DataTable SelectById(int id)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM MaasHareket_Table WHERE Id=@Id");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectById(int id, SqlTransactionContext transaction, PortalLogContext context)
        { if (transaction == null) throw new ArgumentNullException("transaction"); SqlQuery query = new SqlQuery("SELECT * FROM MaasHareket_Table WITH (UPDLOCK, HOLDLOCK) WHERE Id=@Id"); query.AddParameter("@Id", id); return TraceSelect(query, "MaasHareket.SelectById", transaction, context); }
        public DataTable SelectAll() { return db.SelectFromDb(new SqlQuery("SELECT * FROM MaasHareket_Table"), ""); }

        public int Insert<T>(T item, SqlTransactionContext transaction, PortalLogContext context)
        { if (transaction == null) throw new ArgumentNullException("transaction"); Stopwatch clock = Stopwatch.StartNew(); bool succeeded = false; try { int id = transaction.Insert(queryBuilder.BuildInsert(item, "MaasHareket_Table")); succeeded = id > 0; return id; } finally { transaction.DeferSqlTrace(context, "INSERT", "MaasHareket.Insert", clock.ElapsedMilliseconds, succeeded); } }

        public bool Update<T>(T item, SqlTransactionContext transaction, PortalLogContext context)
        { if (transaction == null) throw new ArgumentNullException("transaction"); return TraceWrite(queryBuilder.BuildUpdate(item, "MaasHareket_Table"), "UPDATE", "MaasHareket.Update", transaction, context); }

        public bool Delete(int id, SqlTransactionContext transaction, PortalLogContext context)
        { if (transaction == null) throw new ArgumentNullException("transaction"); return TraceWrite(queryBuilder.BuildDelete("MaasHareket_Table", id), "DELETE", "MaasHareket.Delete", transaction, context); }
        public DataTable SelectByTarih(DateTime tarih)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM MaasHareket_Table WHERE Tarih=@Tarih ORDER BY Derece,Kademe");
            query.AddParameter("@Tarih", tarih);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectByTarih(DateTime tarih, PortalLogContext context)
        { SqlQuery query = new SqlQuery("SELECT * FROM MaasHareket_Table WHERE Tarih=@Tarih ORDER BY Derece,Kademe"); query.AddParameter("@Tarih", tarih); return TraceSelect(query, "MaasHareket.SelectByTarih", context); }

        // Ücret grubunun tamamını kaldıran SalaryScaleWriteRepository tarafından kullanılır.
        public bool DeleteByGrupId(int grupId, SqlTransactionContext transaction, PortalLogContext context)
        { if (transaction == null) throw new ArgumentNullException("transaction"); SqlQuery query = new SqlQuery("DELETE FROM MaasHareket_Table WHERE GrupId=@GrupId"); query.AddParameter("@GrupId", grupId); return TraceWrite(query, "DELETE", "MaasHareket.DeleteByGrupId", transaction, context); }

        public int DeleteByTarih(DateTime tarih, SqlTransactionContext transaction, PortalLogContext context)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            SqlQuery query = new SqlQuery("DELETE FROM MaasHareket_Table WHERE Tarih=@Tarih");
            query.AddParameter("@Tarih", tarih);
            Stopwatch clock = Stopwatch.StartNew();
            bool succeeded = false;
            try
            {
                int affected = transaction.ExecuteAffectedRows(query);
                succeeded = true;
                return affected;
            }
            finally
            {
                transaction.DeferSqlTrace(context, "DELETE", "MaasHareket.DeleteByTarih", clock.ElapsedMilliseconds, succeeded);
            }
        }
        private DataTable TraceSelect(SqlQuery query, string name, SqlTransactionContext transaction, PortalLogContext context)
        { Stopwatch clock = Stopwatch.StartNew(); bool succeeded = false; try { DataTable result = transaction.Select(query); succeeded = true; return result; } finally { transaction.DeferSqlTrace(context, "SELECT", name, clock.ElapsedMilliseconds, succeeded); } }
        private DataTable TraceSelect(SqlQuery query, string name, PortalLogContext context)
        {
            return PortalSqlReadExecutor.Select(query, context, name);
        }
        private static bool TraceWrite(SqlQuery query, string operation, string name, SqlTransactionContext transaction, PortalLogContext context)
        { Stopwatch clock = Stopwatch.StartNew(); bool succeeded = false; try { succeeded = transaction.Update(query); return succeeded; } finally { transaction.DeferSqlTrace(context, operation, name, clock.ElapsedMilliseconds, succeeded); } }

        public DataTable SelectById(int id, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM MaasHareket_Table WHERE Id=@Id");
            query.AddParameter("@Id", id);
            return PortalSqlReadExecutor.Select(query, context, "MaasHareket.SelectById");
        }

        public DataTable SelectAll(PortalLogContext context)
        { return PortalSqlReadExecutor.Select(new SqlQuery("SELECT * FROM MaasHareket_Table"), context, "MaasHareket.SelectAll"); }

        public DataTable SelectByTarih(DateTime tarih, SqlTransactionContext transaction, PortalLogContext context)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            SqlQuery query = new SqlQuery("SELECT * FROM MaasHareket_Table WITH (UPDLOCK, HOLDLOCK) WHERE Tarih=@Tarih ORDER BY Derece,Kademe");
            query.AddParameter("@Tarih", tarih);
            return PortalSqlReadExecutor.Select(query, context, "MaasHareket.SelectByTarih", transaction);
        }
    }
}
