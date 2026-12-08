using DAO.Ortak;
using System;
using System.Data;
using Utility.Logging;

namespace DAO.Repositories.IKYS
{
    public enum AdHesapDurumu : byte
    {
        ItBildirimiBekleniyor = 0,
        ItOnayiBekleniyor = 1,
        IkysBildirimiBekleniyor = 2,
        EslemeBekleniyor = 3,
        Eslestirildi = 4
    }

    public static class PersonelAdRepository
    {
        private static SqlQuery ForPerson(string sql, int id)
        {
            var query = new SqlQuery(sql);
            query.AddParameter("@Id", id);
            return query;
        }

        public static void Start(int id, SqlTransactionContext transaction)
        {
            var query = ForPerson(@"UPDATE dbo.Personel_Table SET AdHesapDurumu=@State
                WHERE Id=@Id AND AdHesapDurumu IS NULL", id);
            query.AddParameter("@State", (byte)AdHesapDurumu.ItBildirimiBekleniyor);
            if (transaction.ExecuteAffectedRows(query) != 1)
                throw new InvalidOperationException("Personel için AD hesap süreci başlatılamadı.");
        }

        public static DataRow Read(int id, PortalLogContext context)
        {
            var query = ForPerson(@"SELECT Adi, Soyadi, SicilNo, KullaniciAdi, AdHesapDurumu
                FROM dbo.Personel_Table WHERE Id=@Id AND AdHesapDurumu IS NOT NULL", id);
            var table = PortalSqlReadExecutor.Select(query, context, "PersonelAd.Read");
            return table == null ? null : table.Rows[0];
        }

        public static bool IsManaged(int id, SqlTransactionContext transaction)
        {
            return transaction.Select(ForPerson("SELECT Id FROM dbo.Personel_Table WHERE Id=@Id AND AdHesapDurumu IS NOT NULL", id)) != null;
        }

        public static DataTable AssignedAccounts(PortalLogContext context)
        {
            var query = new SqlQuery(@"SELECT KullaniciAdi FROM dbo.Personel_Table
                WHERE NULLIF(LTRIM(RTRIM(KullaniciAdi)),'') IS NOT NULL");
            return PortalSqlReadExecutor.Select(query, context, "PersonelAd.AssignedAccounts");
        }

        public static void Confirm(int id, SqlTransactionContext transaction)
        {
            var query = ForPerson(@"UPDATE dbo.Personel_Table SET AdHesapDurumu=@Confirmed
                WHERE Id=@Id AND AdHesapDurumu IN (@PendingMail,@PendingConfirmation)", id);
            query.AddParameter("@Confirmed", (byte)AdHesapDurumu.IkysBildirimiBekleniyor);
            query.AddParameter("@PendingMail", (byte)AdHesapDurumu.ItBildirimiBekleniyor);
            query.AddParameter("@PendingConfirmation", (byte)AdHesapDurumu.ItOnayiBekleniyor);
            transaction.ExecuteAffectedRows(query);
        }

        public static bool TryMarkMatched(int id, string userName, SqlTransactionContext transaction)
        {
            var query = ForPerson(@"UPDATE dbo.Personel_Table SET AdHesapDurumu=@Matched WHERE Id=@Id
                AND AdHesapDurumu IN (@Confirmed,@Notified)
                AND NULLIF(LTRIM(RTRIM(KullaniciAdi)),'') IS NULL
                AND NOT EXISTS (SELECT 1 FROM dbo.Personel_Table WITH (UPDLOCK,HOLDLOCK)
                    WHERE LTRIM(RTRIM(KullaniciAdi)) COLLATE Latin1_General_100_CI_AS = @UserName)", id);
            query.AddParameter("@UserName", userName);
            query.AddParameter("@Matched", (byte)AdHesapDurumu.Eslestirildi);
            query.AddParameter("@Confirmed", (byte)AdHesapDurumu.IkysBildirimiBekleniyor);
            query.AddParameter("@Notified", (byte)AdHesapDurumu.EslemeBekleniyor);
            return transaction.ExecuteAffectedRows(query) == 1;
        }

        public static bool AdvanceNotification(int id, bool forIkys, SqlTransactionContext transaction)
        {
            var query = ForPerson(@"UPDATE dbo.Personel_Table SET AdHesapDurumu=@Next
                WHERE Id=@Id AND AdHesapDurumu=@Pending", id);
            query.AddParameter("@Pending", (byte)(forIkys ? AdHesapDurumu.IkysBildirimiBekleniyor : AdHesapDurumu.ItBildirimiBekleniyor));
            query.AddParameter("@Next", (byte)(forIkys ? AdHesapDurumu.EslemeBekleniyor : AdHesapDurumu.ItOnayiBekleniyor));
            return transaction.ExecuteAffectedRows(query) == 1;
        }
    }
}
