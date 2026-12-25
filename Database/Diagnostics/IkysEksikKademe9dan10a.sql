-- IKYS | 9'dan 10'a geçişi maaşa yansıyıp geçmişe işlenmemiş olabilecek personel.
-- Salt okunur. Her satır bir maaş hareketidir. NULL sınırlar tüm dönemleri kapsar.
-- Örneğin Kasım 2026 için '20261101' ve '20261130' kullanın.
-- "Elle kontrol" satırlarında 9. kademe doğrulanamadı. Bu satırlarda yalnızca
-- maaştaki eski ilerleme tarihi ipucu verir. Zaten 10. kademede olanlar da çıkabilir.
-- Silinen veya hiç kaydedilmeyen maaşlar bu sorguyla saptanamaz.
SET NOCOUNT ON;
DECLARE @Baslangic date = NULL, @Bitis date = NULL;

-- Eski kayıt akışında maaş 10. kademeden yazılırken ilerleme tarihi eski
-- yılda kalıyordu. PersonelId de boş veya 0 olabildiğinden ad ve soyadı
-- yalnızca tek bir kişiye uyuyorsa aday kimlik olarak kullanıyoruz.
;WITH Adlar AS
(
    SELECT LTRIM(RTRIM(Adi)) AS Adi, LTRIM(RTRIM(Soyadi)) AS Soyadi,
           COUNT(*) AS KisiSayisi, CASE WHEN COUNT(*) = 1 THEN MIN(Id) END AS TekId
    FROM dbo.Personel_Table
    GROUP BY LTRIM(RTRIM(Adi)), LTRIM(RTRIM(Soyadi))
),
Maaslar AS
(
    SELECT M.Id AS MaasHareketId, M.Tarih, M.PersonelId AS MaasPersonelId,
           CASE WHEN M.PersonelId > 0 THEN M.PersonelId ELSE A.TekId END AS PersonelId,
           A.KisiSayisi, M.Adi, M.Soyadi, M.Derece, M.Kademe,
           CAST(M.DereceKademeIlerlemeTarihi AS date) AS MaastakiIlerlemeTarihi
    FROM dbo.MaasHareket_Table AS M
    LEFT JOIN Adlar AS A ON ISNULL(M.PersonelId, 0) <= 0
        AND A.Adi = LTRIM(RTRIM(M.Adi)) AND A.Soyadi = LTRIM(RTRIM(M.Soyadi))
    WHERE M.Kademe = 10
      AND (@Baslangic IS NULL OR M.Tarih >= @Baslangic)
      AND (@Bitis IS NULL OR M.Tarih < DATEADD(day, 1, @Bitis))
)
SELECT CASE
           WHEN M.PersonelId IS NULL AND M.KisiSayisi > 1 THEN N'Elle kontrol — birden fazla adaş'
           WHEN M.PersonelId IS NULL THEN N'Elle kontrol — kişi bulunamadı'
           WHEN D.Id IS NULL THEN N'Elle kontrol — kademe geçmişi bulunamadı'
           WHEN ISNULL(M.MaasPersonelId, 0) <= 0 THEN N'9 → 10 adayı — ad ve soyadı doğrulayın'
           ELSE N'9 → 10 adayı — PersonelId eşleşti'
       END AS Durum,
       M.PersonelId, P.SicilNo, M.Adi, M.Soyadi, M.Tarih AS MaasTarihi,
       M.Derece, D.Kademe AS GecmistekiKademe, M.Kademe AS MaastakiKademe,
       M.MaastakiIlerlemeTarihi, D.DegisimTarihi AS SonDegisimTarihi,
       DATEADD(year, YEAR(M.Tarih) - YEAR(D.DegisimTarihi),
               CAST(D.DegisimTarihi AS date)) AS BeklenenIlerlemeTarihi,
       Sonra.IlkOnuncuKademeTarihi, M.MaasHareketId, M.MaasPersonelId, D.Id AS SonDegisimId
FROM Maaslar AS M
LEFT JOIN dbo.Personel_Table AS P ON P.Id = M.PersonelId
OUTER APPLY
(
    -- Önce maaş tarihindeki son kaydı bul. Burada 9'a göre süzmek
    -- sonraki bir yükselmeyi gözden kaçırır.
    SELECT TOP (1) K.Id, K.Derece, K.Kademe, K.DegisimTarihi
    FROM dbo.DereceKademeDegisim_Table AS K
    WHERE K.PersonelId = M.PersonelId AND K.DegisimTarihi <= M.Tarih
    ORDER BY K.DegisimTarihi DESC, K.Id DESC
) AS D
OUTER APPLY
(
    -- Daha sonra yapılan düzeltmeler eski ayın durumunu gizlemesin.
    SELECT MIN(K.DegisimTarihi) AS IlkOnuncuKademeTarihi
    FROM dbo.DereceKademeDegisim_Table AS K
    WHERE K.PersonelId = M.PersonelId AND K.Derece = M.Derece
      AND K.Kademe = 10 AND K.DegisimTarihi > M.Tarih
) AS Sonra
WHERE (D.Kademe = 9 AND D.Derece = M.Derece
       AND MONTH(D.DegisimTarihi) = MONTH(M.Tarih)
       AND YEAR(D.DegisimTarihi) < YEAR(M.Tarih))
   OR (D.Id IS NULL
       AND MONTH(M.MaastakiIlerlemeTarihi) = MONTH(M.Tarih)
       AND YEAR(M.MaastakiIlerlemeTarihi) < YEAR(M.Tarih))
ORDER BY M.Tarih, M.Soyadi, M.Adi, M.MaasHareketId;
