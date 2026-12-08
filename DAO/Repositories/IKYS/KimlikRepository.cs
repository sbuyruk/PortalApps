using DAO.Ortak;
using System;
using System.Data;
using System.Diagnostics;
using Utility.Logging;

namespace DAO.Repositories.IKYS
{
    public class KimlikRepository
    {
        private readonly DbClass db;
        private readonly CrudQueryBuilder queryBuilder;
        public KimlikRepository() : this(new DbClass()) { }
        public KimlikRepository(DbClass db) { if (db == null) throw new ArgumentNullException("db"); this.db = db; queryBuilder = new CrudQueryBuilder(); }
        public DataTable SelectById(int id) { SqlQuery q = new SqlQuery("SELECT * FROM Kimlik_Table WHERE Id=@Id"); q.AddParameter("@Id", id); return db.SelectFromDb(q, ""); }
        public DataTable SelectById(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            SqlQuery query = new SqlQuery("SELECT * FROM Kimlik_Table WITH (UPDLOCK, HOLDLOCK) WHERE Id=@Id"); query.AddParameter("@Id", id);
            Stopwatch clock = Stopwatch.StartNew(); bool succeeded = false;
            try { DataTable result = transaction.Select(query); succeeded = true; return result; }
            finally { transaction.DeferSqlTrace(context, "SELECT", "Kimlik.SelectById", clock.ElapsedMilliseconds, succeeded); }
        }
        public DataTable SelectAll() { return db.SelectFromDb(new SqlQuery("SELECT * FROM Kimlik_Table"), ""); }

        public int Insert<T>(T item, SqlTransactionContext transaction, PortalLogContext context)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            Stopwatch clock = Stopwatch.StartNew(); bool succeeded = false;
            try { int id = transaction.Insert(queryBuilder.BuildInsert(item, "Kimlik_Table")); succeeded = id > 0; return id; }
            finally { transaction.DeferSqlTrace(context, "INSERT", "Kimlik.Insert", clock.ElapsedMilliseconds, succeeded); }
        }

        public bool Update<T>(T item, SqlTransactionContext transaction, PortalLogContext context)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            Stopwatch clock = Stopwatch.StartNew(); bool succeeded = false;
            try { succeeded = transaction.Update(queryBuilder.BuildUpdate(item, "Kimlik_Table")); return succeeded; }
            finally { transaction.DeferSqlTrace(context, "UPDATE", "Kimlik.Update", clock.ElapsedMilliseconds, succeeded); }
        }

        public DataTable SelectByPersonelId(int personelId) { SqlQuery q = new SqlQuery("SELECT * FROM Kimlik_Table WHERE PersonelId=@PersonelId ORDER BY Id"); q.AddParameter("@PersonelId", personelId); return db.SelectFromDb(q, ""); }
        public DataTable SelectByPersonelId(int personelId, PortalLogContext context)
        { SqlQuery q = new SqlQuery("SELECT * FROM Kimlik_Table WHERE PersonelId=@PersonelId ORDER BY Id"); q.AddParameter("@PersonelId", personelId); return PortalSqlReadExecutor.Select(q, context, "KimlikRepository.SelectByPersonelId"); }
        public DataTable SelectByPersonelId(int personelId, SqlTransactionContext transaction, PortalLogContext context)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            SqlQuery query = new SqlQuery("SELECT * FROM Kimlik_Table WITH (UPDLOCK, HOLDLOCK) WHERE PersonelId=@PersonelId ORDER BY Id");
            query.AddParameter("@PersonelId", personelId);
            Stopwatch clock = Stopwatch.StartNew(); bool succeeded = false;
            try { DataTable result = transaction.Select(query); succeeded = true; return result; }
            finally { transaction.DeferSqlTrace(context, "SELECT", "Kimlik.SelectByPersonelId", clock.ElapsedMilliseconds, succeeded); }
        }
        public DataTable SelectByTcKimlikNo(string kimlikNo) { SqlQuery q = new SqlQuery("SELECT * FROM Kimlik_Table WHERE TCKimlikNo=@TCKimlikNo ORDER BY Id"); q.AddParameter("@TCKimlikNo", kimlikNo); return db.SelectFromDb(q, ""); }
        public DataTable SelectByTcKimlikNo(string kimlikNo, PortalLogContext context)
        { SqlQuery q = new SqlQuery("SELECT * FROM Kimlik_Table WHERE TCKimlikNo=@TCKimlikNo ORDER BY Id"); q.AddParameter("@TCKimlikNo", kimlikNo); return PortalSqlReadExecutor.Select(q, context, "Kimlik.SelectByTcKimlikNo"); }
        public DataTable SelectByTcKimlikNo(string kimlikNo, SqlTransactionContext transaction, PortalLogContext context)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            var query = new SqlQuery("SELECT * FROM Kimlik_Table WITH (UPDLOCK,HOLDLOCK) WHERE TCKimlikNo=@TCKimlikNo ORDER BY Id");
            query.AddParameter("@TCKimlikNo", kimlikNo);
            return PortalSqlReadExecutor.Select(query, context, "Kimlik.SelectByTcKimlikNo", transaction);
        }
        public DataTable SelectAllFromKimlik() { return db.SelectFromDb(new SqlQuery("SELECT * FROM KIMLIK_BILGILERI"), ""); }

        public DataTable SelectById(int id, PortalLogContext context)
        { SqlQuery q = new SqlQuery("SELECT * FROM Kimlik_Table WHERE Id=@Id"); q.AddParameter("@Id", id); return PortalSqlReadExecutor.Select(q, context, "Kimlik.SelectById"); }

        public DataTable SelectAll(PortalLogContext context)
        { return PortalSqlReadExecutor.Select(new SqlQuery("SELECT * FROM Kimlik_Table"), context, "Kimlik.SelectAll"); }

        public DataTable SelectAllFromKimlik(PortalLogContext context)
        { return PortalSqlReadExecutor.Select(new SqlQuery("SELECT * FROM KIMLIK_BILGILERI"), context, "Kimlik.SelectAllFromKimlik"); }
    }
}
