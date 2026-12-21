using DAO.Ortak;
using Utility.ProjeGlobal;

namespace DAO.Repositories.NBYS
{
    internal static class NbysSecondYearCertificateSql
    {
        internal static readonly string ListApply = " OUTER APPLY (" + Evaluate(
            "R.Id = A.Id AND (A.BagisAdedi = 24 OR E.KacinciBelge = 2)", false) + ") Y ";

        internal static readonly string CreationCheck = Evaluate("R.Id = @RegularId", true);

        internal static readonly string GiftCheck = @"SELECT Y.ThanksSent, Y.DonationId
            FROM Armagan_Table A WITH (HOLDLOCK) " + GiftApply(true) + " WHERE A.Id = @GiftId";

        internal static string GiftApply(bool lockRows)
        {
            // Prefer the linked record when an older certificate is still awaiting dispatch.
            return " OUTER APPLY (" + Evaluate(@"A.KacinciBelge = 2 AND R.BagisciId = A.BagisciId
                AND (R.ArmaganId = A.Id OR R.Aktif = 1)
                ORDER BY CASE WHEN R.ArmaganId = A.Id THEN 0 ELSE 1 END, R.Id DESC", lockRows) + ") Y ";
        }

        internal const string PrintFilter = @" AND (ISNULL(A.KacinciBelge, 0) <> 2
            OR (Y.ThanksSent = 0 AND Y.DonationId IS NOT NULL))";

        private static string Evaluate(string regularFilter, bool lockRows)
        {
            string hint = lockRows ? " WITH (HOLDLOCK)" : "";
            // The import stores a period start. For older 12+12 rows recover the first
            // year's carry from the previous valid certificate, as in CreateCertificate.
            // Count calendar months separately from payments. Only a complete sequence
            // can supply the movement to link, and that movement must be in month 24.
            return @"SELECT TOP (1)
                    CASE WHEN EXISTS (
                        SELECT 1 FROM Armagan_Table T" + hint + @"
                        WHERE T.BagisciId = R.BagisciId
                            AND T.ArmaganTanimId = @ThanksDefinition AND ISNULL(T.BelgeGecersizMi, 0) <> 1
                            AND T.Durum IN (@Sent, @SentEarly, @SentOnline)
                            AND T.DovizCinsi = @Lira AND T.BagisMiktari >= @ThanksAmount
                            AND T.Tarih >= DATEADD(month, 12, S.FirstMonth)
                            AND T.Tarih <  DATEADD(month, 24, S.FirstMonth)
                    ) THEN 1 ELSE 0 END AS ThanksSent,
                    CASE WHEN M.MonthsPaid = 24 AND M.Payments = 24 THEN M.LastId END AS DonationId
                FROM DuzenliNakitBagisci_Table R" + hint + @"
                CROSS APPLY (SELECT CASE
                    WHEN R.BaslamaTarihi >= '99980101'
                        OR R.OncekiDonemBagisAdedi > DATEDIFF(month, '17530101', R.BaslamaTarihi) THEN NULL
                    WHEN R.OncekiDonemBagisAdedi > 0 THEN R.OncekiDonemBagisAdedi
                    WHEN EXISTS (
                        SELECT 1 FROM Armagan_Table P" + hint + @"
                        WHERE P.BagisciId = R.BagisciId AND P.ArmaganTanimId = @RegularDefinition
                            AND ISNULL(P.BelgeGecersizMi, 0) <> 1
                            AND ISNULL(NULLIF(P.KacinciBelge, 0), 1) = 1
                            AND P.Tarih >= '19010101' AND P.Tarih < CONVERT(date, R.BaslamaTarihi)
                    ) THEN 12 ELSE 0 END AS Carried) D
                CROSS APPLY (SELECT DATEADD(month, -D.Carried,
                    DATEFROMPARTS(YEAR(R.BaslamaTarihi), MONTH(R.BaslamaTarihi), 1)) AS FirstMonth) S
                OUTER APPLY (
                    SELECT TOP (1) MAX(H.Id) AS LastId, COUNT(*) OVER () AS MonthsPaid,
                        SUM(COUNT(*)) OVER () AS Payments
                    FROM NakitBagisHareket_Table H" + hint + @"
                    WHERE H.BagisciId = R.BagisciId
                        AND H.BagisTarihi >= CASE WHEN D.Carried = 0 THEN CONVERT(date, R.BaslamaTarihi) ELSE S.FirstMonth END
                        AND H.BagisTarihi < DATEADD(month, 24, S.FirstMonth)
                        AND H.BagisTarihi < DATEADD(day, 1, CONVERT(date, GETDATE()))
                        AND LTRIM(RTRIM(H.BagisTipi)) COLLATE Turkish_CI_AS = N'Düzenli Bağış'
                        AND H.BagisMiktari > 0 AND ISNULL(H.IadeEdildiMi, 0) = 0
                    GROUP BY YEAR(H.BagisTarihi), MONTH(H.BagisTarihi)
                    ORDER BY YEAR(H.BagisTarihi) DESC, MONTH(H.BagisTarihi) DESC
                ) M
                WHERE R.BagisciId > 0 AND R.BaslamaTarihi >= '19010101' AND " + regularFilter;
        }

        internal static void AddParameters(SqlQuery query)
        {
            query.AddParameter("@RegularDefinition", ProjeConstants.ARMAGAN_DUZENLIBAGISCIBELGESIID);
            query.AddParameter("@ThanksDefinition", ProjeConstants.ARMAGAN_TESEKKURID);
            query.AddParameter("@Sent", ProjeConstants.DURUM_GONDERILDI);
            query.AddParameter("@SentEarly", ProjeConstants.DURUM_ERKENGONDERILDI);
            query.AddParameter("@SentOnline", ProjeConstants.DURUM_EDEVLETTENBELGEGONDERILDI);
            query.AddParameter("@Lira", ProjeConstants.DOVIZ_TL);
            query.AddParameter("@ThanksAmount", 10000m);
        }
    }
}
