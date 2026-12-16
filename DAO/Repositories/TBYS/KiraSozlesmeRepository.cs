using DAO.Ortak;
using Utility.Logging;
using System;
using System.Data;
using Utility.HelperClasses;
using Utility.ProjeGlobal;

namespace DAO.Repositories.TBYS
{
    public class KiraSozlesmeRepository
    {
        private readonly TbysSqlExecutor db;
        private readonly CrudQueryBuilder queryBuilder;

        public KiraSozlesmeRepository()
        {
            db = new TbysSqlExecutor("KiraSozlesmeRepository");
            queryBuilder = new CrudQueryBuilder();
        }

        public KiraSozlesmeRepository(PortalLogContext context)
        {
            db = new TbysSqlExecutor(context, "KiraSozlesmeRepository");
            queryBuilder = new CrudQueryBuilder();
        }

        public DataTable SelectById(int id)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM KiraSozlesme_Table WHERE Id=@Id");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, "");
        }

        public bool HasProtectedDeleteLinks(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery(@"
                SELECT 1 AS InUse WHERE
                    EXISTS (SELECT 1 FROM HukukiTakip_Table WITH (UPDLOCK, HOLDLOCK) WHERE SozlesmeId=@Id)
                    OR EXISTS (SELECT 1 FROM KiraBorcuTakip_Table WITH (UPDLOCK, HOLDLOCK) WHERE KiraSozlesmeId=@Id)
                    OR EXISTS (SELECT 1 FROM OdemePlani_Table P WITH (UPDLOCK, HOLDLOCK)
                        INNER JOIN KiraBorcuTakip_Table K WITH (UPDLOCK, HOLDLOCK) ON K.OdemePlaniId=P.Id WHERE P.SozlesmeId=@Id)
                    OR EXISTS (SELECT 1 FROM OdemeAyristirma_Table WITH (UPDLOCK, HOLDLOCK) WHERE SozlesmeId=@Id)
                    OR EXISTS (SELECT 1 FROM Odeme_Table O WITH (UPDLOCK, HOLDLOCK)
                        INNER JOIN TeminatIslem_Table T WITH (UPDLOCK, HOLDLOCK) ON T.OdemeId=O.Id WHERE O.SozlesmeId=@Id)
                    OR EXISTS (SELECT 1 FROM Odeme_Table O WITH (UPDLOCK, HOLDLOCK)
                        INNER JOIN KiraEkstreAktarma_Table E WITH (UPDLOCK, HOLDLOCK) ON E.OdemeId=O.Id WHERE O.SozlesmeId=@Id)
                    OR EXISTS (SELECT 1 FROM Odeme_Table O WITH (UPDLOCK, HOLDLOCK)
                        INNER JOIN OdemeAyristirma_Table A WITH (UPDLOCK, HOLDLOCK) ON A.OdemeId=O.Id WHERE O.SozlesmeId=@Id)");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, transaction, context) != null;
        }

        public DataTable SelectAll()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT * FROM KiraSozlesme_Table
                ORDER BY CASE WHEN DosyaNo=0 THEN 2 ELSE 1 END,ISNULL(DosyaNo,999999)"), "");
        }

        public DataTable SelectAllActive()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT * FROM KiraSozlesme_Table
                WHERE Aktif=1
                ORDER BY CASE WHEN DosyaNo=0 THEN 2 ELSE 1 END,ISNULL(DosyaNo,999999)"), "");
        }

        public bool UpdateActiveStatus(int id, bool aktif, string durum, DateTime durumDegistirmeTar, string degistiren, DateTime degistirmeTarihi, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery(@"UPDATE KiraSozlesme_Table
                SET Aktif=@Aktif, SozlesmeDurumu=@Durum, DurumDegismeTar=@DurumDegismeTar,
                    Degistiren=@Degistiren, DegistirmeTarihi=@DegistirmeTarihi
                WHERE Aktif=1 AND Id=@Id");
            query.AddParameter("@Aktif", aktif);
            query.AddParameter("@Durum", durum);
            query.AddParameter("@DurumDegismeTar", durumDegistirmeTar);
            query.AddParameter("@Degistiren", degistiren);
            query.AddParameter("@DegistirmeTarihi", degistirmeTarihi);
            query.AddParameter("@Id", id);
            return db.UpdateExactlyOne(query, transaction, context);
        }

        public DataTable SelectRenewalRegion(string province, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery("SELECT BolgeId FROM Il_Table WITH (HOLDLOCK) WHERE LOWER(IlAdi)=LOWER(@IlAdi) ORDER BY Id");
            query.AddParameter("@IlAdi", province ?? string.Empty);
            return db.SelectFromDb(query, transaction, context);
        }
        public DataTable SelectListReturnDataTable(int kiraciId, int aktif, int bolgeId)
        {
            string bolgeStr = bolgeId == ProjeConstants.HEPSI_INT || bolgeId == ProjeConstants.BOLGE_GENELMUDURLUK_INT ? string.Empty : string.Format(" AND S.BolgeId={0} ", bolgeId);
            string aktifStr = aktif == ProjeConstants.KIRASOZLESME_AKTIF_HEPSI_INT ? "" : " AND S.Aktif = " + aktif;
            string kiraciStr = kiraciId < 1 ? "" : " AND S.KiraciId=" + kiraciId;
            string sql = string.Format(@"
                SELECT S.Id KiraSozlesmeId, S.DosyaNo, H.KisaAdi Bolge,S.BolgeId, S.KiraciId, S.Aktif, F.BolumNo, D.Adres, D.Ili,D.Ilcesi,ArtisAyi,
                    IlkSozlesmeTar,SozBasTar, SozBitTar,DATEDIFF(dd,S.SozBasTar,GETDATE()) SozlesmeBasladi,
                    S.KiraBedeli KiraBedeli,S.OdemeSekli,S.TaksitSayisi, S.KefilAdiSoyadi,
                    S.KefilTCKimlikNo, S.KefilAdresi, S.KefilTel,S.TeminatCinsi,
                    S.TeminatTutari, S.OdenenTeminatTutari, S.IadeTeminatTutari, S.KalanTeminatTutari,
                    S.TeminatAciklama, S.TeminatOdemeTarihi,
                    K.Adi KiraciAdi, K.Soyadi KiraciSoyadi, S.SozlesmeDurumu, S.DurumDegismeTar, S.Aktif, S.SozlesmePDFDosyasi,K.KiralamaAmaci
                FROM KiraSozlesme_Table S
                    LEFT JOIN Kiraci_Table K on K.Id= S.KiraciId
                    LEFT OUTER JOIN SozlesmeTasinmaz_Table C On C.SozlesmeId=S.Id
                    LEFT OUTER JOIN Tasinmaz_Table D ON D.Id=C.TasinmazId
                    LEFT OUTER JOIN BagimsizBolum_Table F ON F.TasinmazId=D.Id AND F.Id=C.BolumId
                    INNER JOIN Bolge_Table H ON H.Id=S.BolgeId
                WHERE 1 > 0
                {0} {1} {2}
                ORDER BY DosyaNo, S.Id", aktifStr, kiraciStr, bolgeStr);
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectList(int kiraciId, int aktif, int bolgeId)
        {
            string bolgeStr = bolgeId == ProjeConstants.HEPSI_INT || bolgeId == ProjeConstants.BOLGE_GENELMUDURLUK_INT ? string.Empty : string.Format(" AND S.BolgeId={0} ", bolgeId);
            string aktifStr = aktif == ProjeConstants.KIRASOZLESME_AKTIF_HEPSI_INT ? "" : " AND S.Aktif = " + aktif;
            string kiraciStr = kiraciId < 1 ? "" : " AND S.KiraciId=" + kiraciId;
            string sql = string.Format(@"
                SELECT S.*
                FROM KiraSozlesme_Table S
                    LEFT JOIN Kiraci_Table K on K.Id= S.KiraciId
                    LEFT OUTER JOIN SozlesmeTasinmaz_Table C On C.SozlesmeId=S.Id
                    LEFT OUTER JOIN Tasinmaz_Table D ON D.Id=C.TasinmazId
                    LEFT OUTER JOIN BagimsizBolum_Table F ON F.TasinmazId=D.Id AND F.Id=C.BolumId
                    INNER JOIN Bolge_Table H ON H.Id=S.BolgeId
                WHERE 1 > 0
                {0} {1} {2}
                ORDER BY DosyaNo, S.Id", aktifStr, kiraciStr, bolgeStr);
            return db.SelectFromDb(new SqlQuery(sql), "");
        }

        public DataTable SelectList(int kiraciId, int aktif, int bolgeId, SqlTransactionContext transaction, PortalLogContext context)
        {
            string bolgeStr = bolgeId == ProjeConstants.HEPSI_INT || bolgeId == ProjeConstants.BOLGE_GENELMUDURLUK_INT ? string.Empty : string.Format(" AND S.BolgeId={0} ", bolgeId);
            string aktifStr = aktif == ProjeConstants.KIRASOZLESME_AKTIF_HEPSI_INT ? "" : " AND S.Aktif = " + aktif;
            string kiraciStr = kiraciId < 1 ? "" : " AND S.KiraciId=" + kiraciId;
            string sql = string.Format(@"
                SELECT S.*
                FROM KiraSozlesme_Table S
                    LEFT JOIN Kiraci_Table K on K.Id= S.KiraciId
                    LEFT OUTER JOIN SozlesmeTasinmaz_Table C On C.SozlesmeId=S.Id
                    LEFT OUTER JOIN Tasinmaz_Table D ON D.Id=C.TasinmazId
                    LEFT OUTER JOIN BagimsizBolum_Table F ON F.TasinmazId=D.Id AND F.Id=C.BolumId
                    INNER JOIN Bolge_Table H ON H.Id=S.BolgeId
                WHERE 1 > 0
                {0} {1} {2}
                ORDER BY DosyaNo, S.Id", aktifStr, kiraciStr, bolgeStr);
            return db.SelectFromDb(new SqlQuery(sql), transaction, context);
        }
        public DataTable SelectRentIncreaseDue(int bolgeId, string tarih)
        {
            string bolgeStr = bolgeId == ProjeConstants.HEPSI_INT || bolgeId == ProjeConstants.BOLGE_GENELMUDURLUK_INT ? string.Empty : string.Format(" AND S.BolgeId={0} ", bolgeId);
            string sql = string.Format(@"
                SELECT S.Id KiraSozlesmeId, K.Adres, K.Ili,K.Ilcesi,K.Semt,H.KisaAdi Bolge,S.BolgeId,
                    IlkSozlesmeTar,SozBasTar,SozBitTar,S.ArtisAyi,
                    S.KiraBedeli KiraBedeli, S.Aktif, S.OdemeSekli,
                    S.KiraciId, K.Adi KiraciAdi, K.Soyadi KiraciSoyadi,K.KiralamaAmaci
                FROM KiraSozlesme_Table S
                    LEFT JOIN Kiraci_Table K on K.Id= S.KiraciId
                    INNER JOIN Bolge_Table H ON H.Id=S.BolgeId
                WHERE 1>0 AND S.Aktif = 1
                    {0}
                    AND (CONVERT(int,ArtisAyi) = DATEPART(MM,{1}) AND YEAR(SozBitTar)=DATEPART(YYYY,{1}))
                ORDER BY S.BolgeId, SozBitTar", bolgeStr, tarih);
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectRealizedRentIncreases(int bolgeId, string baslangic, string bitis)
        {
            string bolgeStr = bolgeId == ProjeConstants.HEPSI_INT || bolgeId == ProjeConstants.BOLGE_GENELMUDURLUK_INT ? string.Empty : string.Format(" AND A.BolgeId={0} ", bolgeId);
            string sql = string.Format(@"
                SELECT A.Id KiraSozlesmeId, C.Adres, C.Ili,C.Ilcesi,C.Semt,E.KisaAdi Bolge,A.BolgeId,
                    A.IlkSozlesmeTar, A.SozBasTar, A.SozBitTar,
                    B.SozBasTar OncekiSozBasTar, B.SozBitTar OncekiSozBitTar,
                    A.ArtisAyi, A.KiraBedeli, B.KiraBedeli OncekiKiraBedeli,
                    A.Aktif, A.OdemeSekli, A.KiraciId, C.Adi KiraciAdi, C.Soyadi KiraciSoyadi,C.KiralamaAmaci,
                    A.OdemeSekli
                FROM KiraSozlesme_Table A
                    LEFT JOIN KiraSozlesme_Table B ON A.KiraciId=B.KiraciId AND B.SozBitTar=A.SozBasTar AND B.Aktif=0
                    LEFT JOIN Kiraci_Table C on C.Id= A.KiraciId
                    LEFT JOIN Bolge_Table E ON E.Id=A.BolgeId
                WHERE A.Aktif=1 AND A.SozBasTar >={0} AND A.SozBasTar<{1}
                    {2}
                ORDER BY A.BolgeId, SozBitTar DESC", baslangic, bitis, bolgeStr);
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectListByYear(int yil)
        {
            string sql = string.Format(@"
                SELECT S.Id KiraSozlesmeId, S.DosyaNo, S.Bolge, S.BolgeId, S.KiraciId, S.Aktif, F.BolumNo, D.Adres, D.Ili,D.Ilcesi,
                    FORMAT(S.IlkSozlesmeTar,'dd/MM/yyyy') IlkSozlesmeTar,
                    FORMAT(S.SozBasTar, 'dd/MM/yyyy') SozBasTar,
                    FORMAT(S.SozBitTar, 'dd/MM/yyyy') SozBitTar,
                    S.KiraBedeli KiraBedeli,S.OdemeSekli,S.TaksitSayisi, S.KefilAdiSoyadi,
                    S.KefilTCKimlikNo, S.KefilAdresi, S.KefilTel,S.TeminatCinsi,
                    S.TeminatTutari, S.OdenenTeminatTutari, S.IadeTeminatTutari, S.KalanTeminatTutari,
                    S.TeminatAciklama, S.TeminatOdemeTarihi,
                    K.Adi KiraciAdi, K.Soyadi KiraciSoyadi, S.SozlesmeDurumu, S.DurumDegismeTar
                FROM KiraSozlesme_Table S
                    LEFT JOIN Kiraci_Table K on K.Id= S.KiraciId
                    LEFT OUTER JOIN SozlesmeTasinmaz_Table C On C.SozlesmeId=S.Id
                    LEFT OUTER JOIN Tasinmaz_Table D ON D.Id=C.TasinmazId
                    LEFT OUTER JOIN BagimsizBolum_Table F ON F.TasinmazId=D.Id AND F.Id=C.BolumId
                    LEFT JOIN Il_Table E ON E.IlAdi=D.Ili
                WHERE YEAR(S.IlkSozlesmeTar)={0}
                ORDER BY DosyaNo", yil);
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectCompletedListByYear(int yil)
        {
            string sql = string.Format(@"
                SELECT S.Id KiraSozlesmeId, S.DosyaNo, S.Bolge, S.BolgeId, S.KiraciId, S.Aktif, F.BolumNo, D.Adres, D.Ili,D.Ilcesi,
                    FORMAT(S.IlkSozlesmeTar,'dd/MM/yyyy') IlkSozlesmeTar,
                    FORMAT(S.SozBasTar, 'dd/MM/yyyy') SozBasTar,
                    FORMAT(S.SozBitTar, 'dd/MM/yyyy') SozBitTar,
                    S.KiraBedeli KiraBedeli,S.OdemeSekli,S.TaksitSayisi, S.KefilAdiSoyadi,
                    S.KefilTCKimlikNo, S.KefilAdresi, S.KefilTel,S.TeminatCinsi,
                    S.TeminatTutari, S.OdenenTeminatTutari, S.IadeTeminatTutari, S.KalanTeminatTutari,
                    S.TeminatAciklama, S.TeminatOdemeTarihi,
                    K.Adi KiraciAdi, K.Soyadi KiraciSoyadi, S.SozlesmeDurumu, S.DurumDegismeTar
                FROM KiraSozlesme_Table S
                    LEFT JOIN Kiraci_Table K on K.Id= S.KiraciId
                    LEFT OUTER JOIN SozlesmeTasinmaz_Table C On C.SozlesmeId=S.Id
                    LEFT OUTER JOIN Tasinmaz_Table D ON D.Id=C.TasinmazId
                    LEFT OUTER JOIN BagimsizBolum_Table F ON F.TasinmazId=D.Id AND F.Id=C.BolumId
                    LEFT JOIN Il_Table E ON E.IlAdi=D.Ili
                WHERE YEAR(S.DurumDegismeTar)={0}
                    AND S.SozlesmeDurumu in ({1},{2})
                ORDER BY DosyaNo", yil, ProjeConstants.KIRASOZLESME_DURUMU_BITTI.ReturnQuotedValue(), ProjeConstants.KIRASOZLESME_DURUMU_FESIH.ReturnQuotedValue());
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectActiveByKiraciId(int kiraciId)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM KiraSozlesme_Table WHERE Aktif=1 AND KiraciId=@KiraciId ORDER BY SozBastar DESC");
            query.AddParameter("@KiraciId", kiraciId);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectActiveByKiraciId(int kiraciId, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM KiraSozlesme_Table WITH (UPDLOCK, HOLDLOCK) WHERE Aktif=1 AND KiraciId=@KiraciId ORDER BY SozBasTar DESC, Id DESC");
            query.AddParameter("@KiraciId", kiraciId);
            return db.SelectFromDb(query, transaction, context);
        }
        public DataTable SelectByKiraciId(int kiraciId)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM KiraSozlesme_Table WHERE KiraciId=@KiraciId");
            query.AddParameter("@KiraciId", kiraciId);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectAllByKiraciId(int kiraciId)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM KiraSozlesme_Table WHERE KiraciId=@KiraciId ORDER BY SozBasTar DESC, DosyaNo");
            query.AddParameter("@KiraciId", kiraciId);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectBalanceTransferSummaryByTenant(int kiraciId)
        {
            SqlQuery query = new SqlQuery(@"
                SELECT S.*, CAST(CASE WHEN PreviousContract.Id IS NULL THEN 0 ELSE 1 END AS bit) AS OncekiSozlesmeVar,
                    LastPlan.AnaPara AS SonAnaPara, LastPlan.FaizliBakiye AS SonFaizliBakiye
                FROM KiraSozlesme_Table S
                OUTER APPLY (
                    SELECT TOP (1) P.Id
                    FROM KiraSozlesme_Table P
                    WHERE P.KiraciId=S.KiraciId AND P.SozBasTar<S.SozBasTar
                    ORDER BY P.SozBasTar DESC
                ) PreviousContract
                OUTER APPLY (
                    SELECT TOP (1) O.AnaPara, O.FaizliBakiye
                    FROM OdemePlani_Table O
                    WHERE O.SozlesmeId=PreviousContract.Id
                    ORDER BY O.Sira DESC
                ) LastPlan
                WHERE S.KiraciId=@KiraciId
                ORDER BY S.SozBasTar DESC, S.DosyaNo");
            query.AddParameter("@KiraciId", kiraciId);
            return db.SelectFromDb(query, "");
        }

        public DataTable SelectAllByKiraciId(int kiraciId, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM KiraSozlesme_Table WITH (UPDLOCK, HOLDLOCK) WHERE KiraciId=@KiraciId ORDER BY SozBasTar DESC, DosyaNo");
            query.AddParameter("@KiraciId", kiraciId);
            return db.SelectFromDb(query, transaction, context);
        }
        public DataTable SelectByKiraciIdAndDate(int kiraciId, string tarih)
        {
            string sql = string.Format("SELECT * FROM KiraSozlesme_Table WHERE KiraciId={0} AND ({1} >= SozBasTar AND {1} < SozBitTar)", kiraciId.ReturnQuotedValue(), tarih);
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectCompletedByKiraciId(int kiraciId)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM KiraSozlesme_Table WHERE Aktif=0 AND KiraciId=@KiraciId ORDER BY SozBastar DESC");
            query.AddParameter("@KiraciId", kiraciId);
            return db.SelectFromDb(query, "");
        }
        public DataTable SelectNearestByKiraciIdAndDate(int kiraciId, DateTime tarih)
        {
            return SelectNearestByKiraciIdAndDate(kiraciId, tarih, null, null);
        }

        public DataTable SelectNearestByKiraciIdAndDate(int kiraciId, DateTime tarih,
            SqlTransactionContext transaction, PortalLogContext context)
        {
            DateTime odemeGunu = tarih.Date;
            string table = transaction == null ? "KiraSozlesme_Table" : "KiraSozlesme_Table WITH (UPDLOCK, HOLDLOCK)";
            SqlQuery query = new SqlQuery("SELECT TOP (1) * FROM " + table + " WHERE KiraciId=@KiraciId AND SozBasTar <= @OdemeGunu AND SozBitTar >= @OdemeGunu ORDER BY SozBasTar DESC, Id DESC");
            query.AddParameter("@KiraciId", kiraciId);
            query.AddParameter("@OdemeGunu", odemeGunu);
            DataTable result = transaction == null ? db.SelectFromDb(query, "") : db.SelectFromDb(query, transaction, context);
            if (result != null && result.Rows.Count > 0) return result;

            // Preserve the legacy preference for the next contract when the date is outside all contracts.
            query = new SqlQuery("SELECT TOP (1) * FROM " + table + " WHERE KiraciId=@KiraciId AND SozBasTar > @OdemeGunu AND SozBitTar >= @OdemeGunu ORDER BY SozBasTar, Id DESC");
            query.AddParameter("@KiraciId", kiraciId);
            query.AddParameter("@OdemeGunu", odemeGunu);
            result = transaction == null ? db.SelectFromDb(query, "") : db.SelectFromDb(query, transaction, context);
            if (result != null && result.Rows.Count > 0) return result;

            query = new SqlQuery("SELECT TOP (1) * FROM " + table + " WHERE KiraciId=@KiraciId AND SozBasTar < @OdemeGunu ORDER BY SozBasTar DESC, Id DESC");
            query.AddParameter("@KiraciId", kiraciId);
            query.AddParameter("@OdemeGunu", odemeGunu);
            return transaction == null ? db.SelectFromDb(query, "") : db.SelectFromDb(query, transaction, context);
        }
        public DataTable SelectByTasinmazId(int tasinmazId)
        {
            string sql = string.Format(@"
                SELECT A.*
                FROM KiraSozlesme_Table A
                    LEFT OUTER JOIN SozlesmeTasinmaz_Table B ON B.SozlesmeId=A.Id
                    LEFT OUTER JOIN TasinmazBagis_Table C ON C.TasinmazId=B.TasinmazId
                WHERE A.Aktif=1 AND B.TasinmazId={0}
                ORDER BY B.TasinmazId", tasinmazId.ReturnQuotedValue());
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectAddressById(int sozlesmeId)
        {
            string sql = string.Format(@"
                SELECT A.Id,C.Adres,C.Ili,C.Ilcesi
                FROM KiraSozlesme_Table A
                    LEFT JOIN SozlesmeTasinmaz_Table B On B.SozlesmeId=A.Id
                    LEFT JOIN Tasinmaz_Table C On C.Id=B.TasinmazId
                WHERE A.Id= {0}", sozlesmeId.ReturnQuotedValue());
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectSecurityDepositSummaryByRegionAndPurpose(int bolgeId, string kiralamaAmaci)
        {
            string bolgeStr = bolgeId == ProjeConstants.HEPSI_INT || bolgeId == ProjeConstants.BOLGE_GENELMUDURLUK_INT ? string.Empty : string.Format(" AND A.BolgeId={0} ", bolgeId);
            string purposeStr = string.IsNullOrEmpty(kiralamaAmaci) || kiralamaAmaci.Equals(ProjeConstants.HEPSI) ? "" : " AND KiralamaAmaci=" + kiralamaAmaci.ReturnQuotedValue();
            string sql = string.Format(@"
                SELECT BolgeId, B.KiralamaAmaci, COUNT(A.Id) Adet, SUM(TeminatTutari) TeminatTutari, SUM(KalanTeminatTutari) KalanTeminatTutari
                FROM KiraSozlesme_Table A
                    INNER JOIN Kiraci_Table B ON B.Id=A.KiraciId
                WHERE A.Aktif=1 {0} {1}
                GROUP BY A.BolgeId, B.KiralamaAmaci
                ORDER BY BolgeId", bolgeStr, purposeStr);
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectTenantCountAndRentTotal(int bolgeId, int ay, int yil)
        {
            string bolgeStr = bolgeId == ProjeConstants.HEPSI_INT || bolgeId == ProjeConstants.BOLGE_GENELMUDURLUK_INT ? string.Empty : string.Format(" AND C.BolgeId={0} ", bolgeId);
            string sql = string.Format(@"
                SELECT H.KisaAdi Bolge,B.KiralamaAmaci,
                    SUM(D.KiraBedeli) + (SUM(D.FaizTutari)*-1) Tahakkuk,
                    SUM(A.OdenenTutar) Tahsil,
                    COUNT(DISTINCT(C.ID)) KiraciSayisi,
                    COUNT(DISTINCT(A.KiraciId)) OdeyenKiraci
                FROM Odeme_Table A
                    INNER JOIN Kiraci_Table B ON B.Id=A.KiraciId
                    INNER JOIN KiraSozlesme_Table C ON C.Id=A.SozlesmeId
                    INNER JOIN OdemePlani_Table D ON D.Id=A.OdemePlaniId
                    LEFT JOIN TeminatIslem_Table E ON E.OdemeId=A.Id
                    LEFT JOIN Bolge_Table H ON H.Id=C.BolgeId
                WHERE YEAR(A.OdemeTarihi) ={0} AND MONTH(A.OdemeTarihi) ={1} {2}
                GROUP BY H.KisaAdi,B.KiralamaAmaci", yil, ay, bolgeStr);
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectTenantCountByRegionAndDate(int bolgeId, int ay, int yil)
        {
            DateTime firstDay = new DateTime(yil, ay, 1);
            DateTime lastDay = firstDay.AddMonths(1).AddDays(-1);
            string region = bolgeId == ProjeConstants.HEPSI_INT || bolgeId == ProjeConstants.BOLGE_GENELMUDURLUK_INT ? string.Empty : string.Format(" AND A.BolgeId={0} ", bolgeId);
            string plan = string.Format(@"(C.Id IN (SELECT Id FROM OdemePlani_Table WHERE A.TaksitSayisi>1 AND VadeBitTar BETWEEN {0} AND {1}) OR C.Id IN (SELECT Id FROM OdemePlani_Table WHERE A.TaksitSayisi<2 AND C.VadeBitTar BETWEEN {0} AND {1} AND (ABS(FaizliBakiye/A.KiraBedeli)*C.Sira >= 0.5)))", firstDay.ReturnTRDateFormat(), lastDay.ReturnDDMMYYYFormat());
            string sql = string.Format(@"
                SELECT A.Id KiraSozlesmeId,H.KisaAdi Bolge,A.BolgeId,A.DosyaNo,B.Adi+' '+B.Soyadi Kiraci,E.Adres+' '+ISNULL(F.BolumNo,'') Adres,
                    A.IlkSozlesmeTar,A.SozBasTar,A.SozBitTar,A.ArtisAyi,A.OdemeSekli,A.KiraBedeli,
                    C.AnaPara,C.FaizTutari,C.FaizliBakiye,C.VadeBasTar,C.VadeBitTar,E.KullanimSekli,E.Ili,E.Ilcesi,
                    A.TeminatOdemeTarihi,A.TeminatTutari,A.OdenenTeminatTutari,A.IadeTeminatTutari,A.KalanTeminatTutari,
                    ABS(FaizliBakiye/(A.KiraBedeli/12))*C.Sira/(A.KiraBedeli/12) AySayisi,A.TaksitSayisi,A.OdemeSekli,B.KiralamaAmaci
                FROM KiraSozlesme_Table A
                    INNER JOIN Kiraci_Table B ON B.Id=A.KiraciId
                    INNER JOIN Bolge_Table H ON H.Id=A.BolgeId
                    LEFT JOIN OdemePlani_Table C ON C.SozlesmeId=A.Id AND {3}
                    LEFT JOIN SozlesmeTasinmaz_Table D ON D.SozlesmeId=A.Id AND D.Id=(SELECT TOP 1 Id FROM SozlesmeTasinmaz_Table WHERE SozlesmeId=A.Id)
                    LEFT JOIN Tasinmaz_Table E ON E.Id=D.TasinmazId
                    LEFT JOIN BagimsizBolum_Table F ON F.Id=D.BolumId
                WHERE 1>0 {0} AND A.SozBasTar<{2} AND A.SozBitTar>={1}
                    AND (A.SozlesmeDurumu='Devam Ediyor' OR (A.SozlesmeDurumu!='Devam Ediyor' AND A.SozlesmeDurumu!='Yenilendi' AND A.DurumDegismeTar BETWEEN {1} AND {2}) OR (A.SozlesmeDurumu='Yenilendi' AND A.SozBitTar>{2}))
                ORDER BY A.BolgeId,A.DosyaNo,B.Adi", region, firstDay.ConvertToDatetimeEmptyIfNull().ReturnQuotedValue(), lastDay.ConvertToDatetimeEmptyIfNull().ReturnQuotedValue(), plan);
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectByKiraciAdi(string adi)
        {
            string sql = string.Format(@"SELECT DosyaNo, Adi + Soyadi, COUNT(Adi + Soyadi)
                FROM KiraSozlesme_Table A INNER JOIN Kiraci_Table B ON B.Id=A.KiraciId
                WHERE A.KiraciId > 0 AND B.Adi ={0}
                GROUP BY DosyaNo, Adi + Soyadi HAVING COUNT(Adi + Soyadi)>1", adi.ReturnQuotedValue());
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectTransferRequiredActiveContracts()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT A.Id AS SozlesmeId,A.DosyaNo,A.KiraciId,K.Adi+' '+K.Soyadi AS KiraciAdi,
                    A.SozBasTar,A.SozBitTar,A.KiraBedeli,A.DevirAnaPara,A.DevirFaizTutari,A.DevirFaizliBakiye,
                    OP.AnaPara AS SonAnaPara,OP.FaizliBakiye AS SonFaizliBakiye
                FROM KiraSozlesme_Table A
                INNER JOIN Kiraci_Table K ON K.Id=A.KiraciId
                CROSS APPLY (SELECT TOP 1 Id FROM KiraSozlesme_Table WHERE KiraciId=A.KiraciId AND SozBasTar<A.SozBasTar ORDER BY SozBasTar DESC) AS OncekiSoz
                CROSS APPLY (SELECT TOP 1 AnaPara,FaizliBakiye FROM OdemePlani_Table WHERE SozlesmeId=OncekiSoz.Id ORDER BY Sira DESC) AS OP
                WHERE A.Aktif=1 AND (OP.AnaPara!=A.DevirAnaPara OR OP.FaizliBakiye!=A.DevirFaizliBakiye)
                ORDER BY A.DosyaNo,A.Id"), "");
        }
        public DataTable SelectNext(int id, int dosyaNo)
        {
            string sql = dosyaNo > 0
                ? string.Format("SELECT * FROM KiraSozlesme_Table WHERE Aktif=1 AND DosyaNo > {0} ORDER BY DosyaNo,Id", dosyaNo.ReturnQuotedValue())
                : string.Format("SELECT * FROM KiraSozlesme_Table WHERE Aktif=1 AND DosyaNo IS NULL AND Id > {0} ORDER BY DosyaNo,Id", id.ReturnQuotedValue());
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectPreviousByTenant(int kiraciId, string sozBasTar)
        {
            string sql = string.Format("SELECT * FROM KiraSozlesme_Table WHERE KiraciId={0} AND SozBastar < {1} ORDER BY SozBasTar DESC", kiraciId.ReturnQuotedValue(), sozBasTar);
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectPreviousByTenant(int kiraciId, DateTime sozBasTar, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery("SELECT TOP (1) * FROM KiraSozlesme_Table WITH (UPDLOCK, HOLDLOCK) WHERE KiraciId=@KiraciId AND SozBastar < @SozBasTar ORDER BY SozBasTar DESC");
            query.AddParameter("@KiraciId", kiraciId);
            query.AddParameter("@SozBasTar", sozBasTar);
            return db.SelectFromDb(query, transaction, context);
        }
        public DataTable SelectPrevious(int id, int dosyaNo)
        {
            string sql = dosyaNo > 0
                ? string.Format("SELECT * FROM KiraSozlesme_Table WHERE Aktif=1 AND DosyaNo < {0} ORDER BY DosyaNo DESC,Id DESC", dosyaNo.ReturnQuotedValue())
                : string.Format("SELECT * FROM KiraSozlesme_Table WHERE Aktif=1 AND DosyaNo IS NULL AND Id < {0} ORDER BY DosyaNo DESC,Id DESC", id.ReturnQuotedValue());
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectMax()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT * FROM KiraSozlesme_Table
                WHERE DosyaNo=(SELECT MAX(DosyaNo) FROM KiraSozlesme_Table WHERE Aktif=1)"), "");
        }
        public DataTable SelectMin()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT * FROM KiraSozlesme_Table
                WHERE DosyaNo=(SELECT MIN(DosyaNo) FROM KiraSozlesme_Table WHERE Aktif=1 AND DosyaNo>0)"), "");
        }
        public DataTable SelectNextCompleted(int id, int dosyaNo)
        {
            string sql = dosyaNo > 0
                ? string.Format("SELECT * FROM KiraSozlesme_Table WHERE Aktif=0 AND DosyaNo > {0} ORDER BY DosyaNo,Id", dosyaNo.ReturnQuotedValue())
                : string.Format("SELECT * FROM KiraSozlesme_Table WHERE Aktif=0 AND DosyaNo IS NULL AND Id > {0} ORDER BY DosyaNo,Id", id.ReturnQuotedValue());
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectPreviousCompleted(int id, int dosyaNo)
        {
            string sql = dosyaNo > 0
                ? string.Format("SELECT * FROM KiraSozlesme_Table WHERE Aktif=0 AND DosyaNo < {0} ORDER BY DosyaNo DESC,Id DESC", dosyaNo.ReturnQuotedValue())
                : string.Format("SELECT * FROM KiraSozlesme_Table WHERE Aktif=0 AND DosyaNo IS NULL AND Id < {0} ORDER BY DosyaNo DESC,Id DESC", id.ReturnQuotedValue());
            return db.SelectFromDb(new SqlQuery(sql), "");
        }
        public DataTable SelectMaxCompleted()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT * FROM KiraSozlesme_Table
                WHERE DosyaNo=(SELECT MAX(DosyaNo) FROM KiraSozlesme_Table WHERE Aktif=0)"), "");
        }
        public DataTable SelectMinCompleted()
        {
            return db.SelectFromDb(new SqlQuery(@"
                SELECT * FROM KiraSozlesme_Table
                WHERE DosyaNo=(SELECT MIN(DosyaNo) FROM KiraSozlesme_Table WHERE Aktif=0 AND DosyaNo>0)"), "");
        }

        public DataTable SelectById(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery("SELECT * FROM KiraSozlesme_Table WITH (UPDLOCK, HOLDLOCK) WHERE Id=@Id");
            query.AddParameter("@Id", id);
            return db.SelectFromDb(query, transaction, context);
        }

        public int Insert<T>(T entity, SqlTransactionContext transaction, PortalLogContext context)
        {
            return db.Insert(queryBuilder.BuildInsert(entity, "KiraSozlesme_Table"), transaction, context);
        }

        public bool Update<T>(T entity, SqlTransactionContext transaction, PortalLogContext context)
        {
            return db.Update2Db(queryBuilder.BuildUpdate(entity, "KiraSozlesme_Table"), transaction, context);
        }

        public bool Delete(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            return db.DeleteFromDb(queryBuilder.BuildDelete("KiraSozlesme_Table", id), transaction, context);
        }

        public bool UpdateTenant(int id, int tenantId, DateTime changedAt, string changedBy,
            SqlTransactionContext transaction, PortalLogContext context)
        {
            SqlQuery query = new SqlQuery(@"
                UPDATE KiraSozlesme_Table SET KiraciId=@TenantId, DegistirmeTarihi=@ChangedAt, Degistiren=@ChangedBy
                WHERE Id=@Id;
                IF @@ROWCOUNT <> 1 THROW 50001, N'Sözleşmenin kiracı bilgisi güncellenemedi.', 1;");
            query.AddParameter("@Id", id);
            query.AddParameter("@TenantId", tenantId);
            query.AddParameter("@ChangedAt", changedAt);
            query.AddParameter("@ChangedBy", changedBy);
            return db.Update2Db(query, transaction, context);
        }
    }
}
