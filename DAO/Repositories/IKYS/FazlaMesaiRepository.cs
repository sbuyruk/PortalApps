using DAO.Ortak;
using System;
using Utility.Logging;

namespace DAO.Repositories.IKYS
{
    public class FazlaMesaiRepository
    {
        // Jenga.Models.IKYS.OvertimeEntryStatus.Pending
        private const int YoneticiOnayinda = 1;

        public int CountPendingReviews(int amirId, PortalLogContext context)
        {
            var query = new SqlQuery(@"
                IF NOT EXISTS (SELECT 1 FROM dbo.BirimTanim_Table WHERE AmirId = @AmirId AND Aktif = 1)
                BEGIN
                    SELECT 0 AS Adet;
                    RETURN;
                END;

                WITH Pending AS (
                    SELECT e.PersonelId, u.Id AS UnitId, u.AmirId, u.ParentId
                    FROM dbo.OvertimeEntry_Table e
                    JOIN dbo.BirimTanim_Table u ON u.Id = e.UnitId AND u.Aktif = 1
                    WHERE e.Status = @Pending AND e.PeriodId IS NULL AND e.PersonelId <> @AmirId
                        AND (u.AmirId = @AmirId OR u.AmirId = e.PersonelId)
                ), ManagerChain AS (
                    -- A manager's own entry goes to the first different manager above the unit.
                    SELECT DISTINCT UnitId, AmirId AS EntryOwner, ParentId, AmirId AS CurrentManager,
                        CAST('/' + CAST(UnitId AS varchar(11)) + '/' AS varchar(max)) AS Visited
                    FROM Pending WHERE PersonelId = AmirId
                    UNION ALL
                    SELECT c.UnitId, c.EntryOwner, u.ParentId, u.AmirId,
                        CAST(c.Visited + CAST(u.Id AS varchar(11)) + '/' AS varchar(max))
                    FROM ManagerChain c
                    JOIN dbo.BirimTanim_Table u ON u.Id = c.ParentId AND u.Aktif = 1
                    WHERE (c.CurrentManager IS NULL OR c.CurrentManager = c.EntryOwner)
                        AND CHARINDEX('/' + CAST(u.Id AS varchar(11)) + '/', c.Visited) = 0
                )
                SELECT COUNT(*) AS Adet FROM Pending p
                WHERE p.AmirId = @AmirId OR (p.PersonelId = p.AmirId AND EXISTS (
                    SELECT 1 FROM ManagerChain c WHERE c.UnitId = p.UnitId AND c.CurrentManager = @AmirId
                ))
                OPTION (MAXRECURSION 0)");
            query.AddParameter("@Pending", YoneticiOnayinda);
            query.AddParameter("@AmirId", amirId);
            var table = PortalSqlReadExecutor.Select(query, context, "FazlaMesai.CountPendingReviews");
            return Convert.ToInt32(table.Rows[0]["Adet"]);
        }
    }
}
