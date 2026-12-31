-- TBYS / PortalApps. Uygulama ve geri alma sırasında kart düzenlemelerini durdurun.
-- ONIZLE kalıcı veri değiştirmez. UYGULA değişiklikleri tek işlemde yedekler ve uygular.
-- GERI_AL yalnızca belirtilen işlem kimliğindeki alanları, değer değişmemişse geri alır.
-- Eski metni birebir geri yükleyebilmek için yedek tablo korunur. Genişleyen sütunlar daraltılmaz.
DECLARE @Islem varchar(10) = 'ONIZLE';
DECLARE @GeriAlId uniqueidentifier = NULL;

IF @@TRANCOUNT <> 0
    THROW 50001, N'Scripti açık bir işlem bulunmayan ayrı bir oturumda çalıştırınız.', 1;
IF @Islem IS NULL OR @Islem NOT IN ('ONIZLE', 'UYGULA', 'GERI_AL')
    THROW 50002, N'İşlem ONIZLE, UYGULA veya GERI_AL olmalıdır.', 1;
IF OBJECT_ID(N'dbo.Tasinmaz_Table', N'U') IS NULL OR OBJECT_ID(N'dbo.TasinmazKaynakHedef_Table', N'U') IS NULL
    THROW 50003, N'TBYS taşınmaz ve bağlantı tablolarını kontrol ediniz.', 1;

-- E edinme, C çıkış. NULL hedefler insan kararı gerektirir. Güncel adlar kendileriyle eşleşir.
-- Türkçe I/İ farkı ve yalnızca büyük/küçük harfi değişen adlar da ayırt edilir.
DECLARE @Esleme TABLE
(
    Tur char(1), Eski nvarchar(255) COLLATE Latin1_General_100_BIN2,
    Yeni nvarchar(255) COLLATE Latin1_General_100_BIN2, NotMetni nvarchar(255),
    PRIMARY KEY (Tur, Eski)
);
INSERT INTO @Esleme (Tur, Eski, Yeni, NotMetni) VALUES
    ('E', N'Bağış', N'Bağış Alma', NULL),
    ('E', N'Vasiyetin Tenfizi', N'Vasiyetin Tenfizi', NULL),
    ('E', N'Mahkeme Kararı', N'Mahkeme Kararıyla Edinme', NULL),
    ('E', N'Satın Alma', NULL, N'Satın Alma Tümü veya Satın Alma (Hisse Değişikliği)'),
    ('E', N'Tashih/Cins Tashihi', N'Tashih/Cins Tashihi', NULL),
    ('E', N'İmar Uygulaması', N'İmar Uygulaması', NULL),
    ('E', N'Kadastro (Yenileme)', N'Kadastro Yenileme', NULL),
    ('E', N'Trampa/Takas', N'Trampa/Takas', NULL),
    ('E', N'Ifraz', N'İfraz', NULL),
    ('E', N'Toplulaştırma', N'Toplulaştırma', NULL),
    ('E', N'Tevhit', N'Tevhit', NULL),
    ('E', N'Kat Mülkiyeti', NULL, N'Kat Mülkiyeti Tesisi veya Kat İrtifakından Kat Mülkiyetine Geçiş İşlemi'),
    ('E', N'Kamulaştırma (Tümü)', N'Kamulaştırma Tümü', NULL),
    ('E', N'Kamulaştırma (Kısmi)', N'Kamulaştırma Kısmi', NULL),
    ('E', N'TÜRK KARA KUV.GÜÇ.VAKFI', N'KKK Güç.Vak.Devir', NULL),
    ('E', N'TÜRK DENIZ KUV.GÜÇ.VAKFI', N'Dz.K.Güç.Vak.Devir', NULL),
    ('E', N'TÜRK HAVA KUV.GÜÇ.VAKFI', N'Hv.K.Güç.Vak.Devir', NULL),
    ('E', N'Yeniden İnşa', N'Yeniden İnşa', NULL),
    ('E', N'Kat İrtifakı Tesisi', N'Kat İrtifakı Tesisi', NULL),
    ('E', N'Mülkiyet Hisse Oranı Düzeltmesi', N'Mülkiyet Hisse Oranlarının Düzeltilmesi', NULL),
    ('E', N'6306 Sayılı Kanun Gereği Tevhit', N'6306 Sayılı Kanun Gereği Tevhit İşlemi', NULL),
    ('E', N'3082 S.Y. Göre Toplulaştırma', NULL, N'3082 ile 3083 farklı. Belgeye göre karar verin.'),
    ('E', N'Kentsel Dönüşüm', N'Kentsel Dönüşüm', NULL),
    ('E', N'İntifa Hakkı Terkini', NULL, N'Yeni edinme listesinde yok. Feragat ile birleştirilmez.'),
    ('E', N'TÜRK DENİZ KUV.GÜÇ.VAKFI', N'Dz.K.Güç.Vak.Devir', NULL),
    ('C', N'Satış', NULL, N'Satış Tümü veya Hisse Satışı'),
    ('C', N'Taşınmaz İadesi', N'Taşınmaz İadesi', NULL),
    ('C', N'Taşınmaz Satın Alma', NULL, N'Yeni çıkış listesinde karşılığı yok.'),
    ('C', N'İzale-i Şuyu ile Satış', N'İzale-i Şuyu ile Satış', NULL),
    ('C', N'Trampa', N'Trampa/Takas', NULL),
    ('C', N'Takas', N'Trampa/Takas', NULL),
    ('C', N'Kat İrtifakından Kat Mülkiyetine Geçiş', N'Kat İrtifakından Kat Mülkiyetine Geçiş İşlemi', NULL),
    ('C', N'Kat Mülkiyeti Terkini', N'Kat Mülkiyeti Terkini', NULL),
    ('C', N'Mahkeme Kararı ile Envanterden Çıkarma', N'Mahkeme kararıyla elden çıkarma', NULL),
    ('C', N'Resmi Kuruma Bedelsiz Devir', N'Bedelsiz Devir', NULL),
    ('C', N'Hisse Birleştirme Yoluyla Bağış', NULL, N'Yeni çıkış listesinde karşılığı yok.'),
    ('C', N'Kat Karşılığı İnşaat', NULL, N'Kat irtifakı, kat mülkiyeti veya başka bir işlem olabilir.'),
    ('C', N'Kamulaştırma', NULL, N'Kamulaştırma Tümü veya Kamulaştırma Kısmi'),
    ('C', N'Kısmi Kamulaştırma', N'Kamulaştırma Kısmi', NULL),
    ('C', N'İmar Uygulaması', N'İmar Uygulaması', NULL),
    ('C', N'İfraz', N'İfraz', NULL),
    ('C', N'Tevhit', N'Tevhit', NULL),
    ('C', N'Resmi Kurumdan Gelen Yazı ile Düşülmesi', N'Resmi Kurumdan Gelen Yazı ile Düşülmesi', NULL),
    ('C', N'Toplulaştırma İşlemi', N'Toplulaştırma', NULL),
    ('C', N'Yeniden İnşa', N'Yeniden İnşa', NULL),
    ('C', N'Tapusu Olmayan Taşınmaz', N'Tapusu Olmayan Taşınmaz', NULL),
    ('C', N'Kadastro Uygulaması', NULL, N'Yenileme türünü belgeyle doğrulayın.'),
    ('C', N'3402 S.Y.nın 22/A Md.Gereğince Yenilemenin Tescili', N'3402 S.Y.nın 22/A Md.Gereğince Yenilemenin Tescili', NULL),
    ('C', N'İntifa Hakkı Terkini', N'İntifa hakkı terkini', NULL),
    ('C', N'Tapu Bilgi Değişikliği', N'Tapu Bilgisi Değişikliği', NULL),
    ('C', N'Cins Değişikliği', N'Cins Değişikliği', NULL),
    ('C', N'Plan değişikliği', NULL, N'Yeni çıkış listesinde karşılığı yok.'),
    ('C', N'Diğer', NULL, N'Kartın açıklamasını ve işlem belgesini inceleyin.'),
    ('E', N'Bağış Alma', N'Bağış Alma', NULL),
    ('E', N'KKK Güç.Vak.Devir', N'KKK Güç.Vak.Devir', NULL),
    ('E', N'Hv.K.Güç.Vak.Devir', N'Hv.K.Güç.Vak.Devir', NULL),
    ('E', N'Dz.K.Güç.Vak.Devir', N'Dz.K.Güç.Vak.Devir', NULL),
    ('E', N'Mahkeme Kararıyla Edinme', N'Mahkeme Kararıyla Edinme', NULL),
    ('E', N'Satın Alma Tümü', N'Satın Alma Tümü', NULL),
    ('E', N'Satın Alma (Hisse Değişikliği)', N'Satın Alma (Hisse Değişikliği)', NULL),
    ('E', N'Kadastro Yenileme', N'Kadastro Yenileme', NULL),
    ('E', N'İfraz', N'İfraz', NULL),
    ('E', N'Kamulaştırma Tümü', N'Kamulaştırma Tümü', NULL),
    ('E', N'Kamulaştırma Kısmi', N'Kamulaştırma Kısmi', NULL),
    ('E', N'Kat Mülkiyeti Tesisi', N'Kat Mülkiyeti Tesisi', NULL),
    ('E', N'Kat Mülkiyeti Terkini', N'Kat Mülkiyeti Terkini', NULL),
    ('E', N'Mülkiyet Hisse Oranlarının Düzeltilmesi', N'Mülkiyet Hisse Oranlarının Düzeltilmesi', NULL),
    ('E', N'6306 Sayılı Kanun Gereği Tevhit İşlemi', N'6306 Sayılı Kanun Gereği Tevhit İşlemi', NULL),
    ('E', N'6306 sayılı Kanun Gereği Kat Mülkiyeti Terkini ve Beyanı', N'6306 sayılı Kanun Gereği Kat Mülkiyeti Terkini ve Beyanı', NULL),
    ('E', N'3083 Sayılı Kanun Gereği Toplulaştırma', N'3083 Sayılı Kanun Gereği Toplulaştırma', NULL),
    ('E', N'3402 S.Y.nın 22/A Md.Gereğince Yenilemenin Tescili', N'3402 S.Y.nın 22/A Md.Gereğince Yenilemenin Tescili', NULL),
    ('E', N'Taşınmaz İadesi', N'Taşınmaz İadesi', NULL),
    ('E', N'Tapu Bilgisi Değişikliği', N'Tapu Bilgisi Değişikliği', NULL),
    ('E', N'Resmi Kurumdan Gelen Yazı ile Düşülmesi', N'Resmi Kurumdan Gelen Yazı ile Düşülmesi', NULL),
    ('E', N'İzale-i Şuyu ile Satış', N'İzale-i Şuyu ile Satış', NULL),
    ('E', N'Bedelsiz Devir', N'Bedelsiz Devir', NULL),
    ('E', N'Yola Terk', N'Yola Terk', NULL),
    ('E', N'Yeşilalana Terk', N'Yeşilalana Terk', NULL),
    ('E', N'Tapusu Olmayan Taşınmaz', N'Tapusu Olmayan Taşınmaz', NULL),
    ('E', N'Yapı Kayıt Belgesi Olan Taşınmaz', N'Yapı Kayıt Belgesi Olan Taşınmaz', NULL),
    ('E', N'İstimlak', N'İstimlak', NULL),
    ('E', N'Cins Değişikliği', N'Cins Değişikliği', NULL),
    ('E', N'İntifa Hakkından Feragat Edilmesi', N'İntifa Hakkından Feragat Edilmesi', NULL),
    ('E', N'Kat İrtifakından Kat Mülkiyetine Geçiş İşlemi', N'Kat İrtifakından Kat Mülkiyetine Geçiş İşlemi', NULL),
    ('C', N'İntifa hakkı terkini', N'İntifa hakkı terkini', NULL),
    ('C', N'Mahkeme kararıyla elden çıkarma', N'Mahkeme kararıyla elden çıkarma', NULL),
    ('C', N'Satış Tümü', N'Satış Tümü', NULL),
    ('C', N'Hisse Satışı', N'Hisse Satışı', NULL),
    ('C', N'Tashih/Cins Tashihi', N'Tashih/Cins Tashihi', NULL),
    ('C', N'Kadastro Yenileme', N'Kadastro Yenileme', NULL),
    ('C', N'Trampa/Takas', N'Trampa/Takas', NULL),
    ('C', N'Toplulaştırma', N'Toplulaştırma', NULL),
    ('C', N'Kamulaştırma Tümü', N'Kamulaştırma Tümü', NULL),
    ('C', N'Kamulaştırma Kısmi', N'Kamulaştırma Kısmi', NULL),
    ('C', N'Kat İrtifakı Tesisi', N'Kat İrtifakı Tesisi', NULL),
    ('C', N'Kat Mülkiyeti Tesisi', N'Kat Mülkiyeti Tesisi', NULL),
    ('C', N'Mülkiyet Hisse Oranlarının Düzeltilmesi', N'Mülkiyet Hisse Oranlarının Düzeltilmesi', NULL),
    ('C', N'6306 Sayılı Kanun Gereği Tevhit İşlemi', N'6306 Sayılı Kanun Gereği Tevhit İşlemi', NULL),
    ('C', N'6306 sayılı Kanun Gereği Kat Mülkiyeti Terkini ve Beyanı', N'6306 sayılı Kanun Gereği Kat Mülkiyeti Terkini ve Beyanı', NULL),
    ('C', N'3083 Sayılı Kanun Gereği Toplulaştırma', N'3083 Sayılı Kanun Gereği Toplulaştırma', NULL),
    ('C', N'Kentsel Dönüşüm', N'Kentsel Dönüşüm', NULL),
    ('C', N'Tapu Bilgisi Değişikliği', N'Tapu Bilgisi Değişikliği', NULL),
    ('C', N'Bedelsiz Devir', N'Bedelsiz Devir', NULL),
    ('C', N'Yola Terk', N'Yola Terk', NULL),
    ('C', N'Yeşilalana Terk', N'Yeşilalana Terk', NULL),
    ('C', N'Yapı Kayıt Belgesi Olan Taşınmaz', N'Yapı Kayıt Belgesi Olan Taşınmaz', NULL),
    ('C', N'İstimlak', N'İstimlak', NULL),
    ('C', N'İntifa Hakkından Feragat Edilmesi', N'İntifa Hakkından Feragat Edilmesi', NULL),
    ('C', N'Kat İrtifakından Kat Mülkiyetine Geçiş İşlemi', N'Kat İrtifakından Kat Mülkiyetine Geçiş İşlemi', NULL);

-- B, bağlantı satırındaki çıkış sebebidir. Kayıt ID bu durumda bağlantının birincil anahtarıdır.
DECLARE @Plan TABLE
(
    Alan char(1), KayitId int, TasinmazId int,
    Onceki nvarchar(max) COLLATE Latin1_General_100_BIN2,
    Sonraki nvarchar(max) COLLATE Latin1_General_100_BIN2,
    NotMetni nvarchar(255), PRIMARY KEY (Alan, KayitId)
);
DECLARE @IslemId uniqueidentifier = NEWID();
DECLARE @Genislet nvarchar(max) = N'';
DECLARE @Beklenen int, @Etkilenen int;
SET XACT_ABORT ON;

BEGIN TRY
    IF @Islem <> 'ONIZLE' BEGIN TRANSACTION;

    IF @Islem IN ('ONIZLE', 'UYGULA')
    BEGIN
        -- En uzun güncel seçenek 56 karakterdir. Yalnızca yetersiz metin sütunlarını genişlet.
        -- Mevcut karşılaştırma düzeni ve NULL özelliği korunur.
        SELECT @Genislet = (
            SELECT N'ALTER TABLE dbo.' + QUOTENAME(OBJECT_NAME(C.object_id))
                + N' ALTER COLUMN ' + QUOTENAME(C.name) + N' nvarchar(255) COLLATE ' + C.collation_name
                + CASE WHEN C.is_nullable = 1 THEN N' NULL;' ELSE N' NOT NULL;' END + NCHAR(10)
            FROM sys.columns AS C
            WHERE ((C.object_id = OBJECT_ID(N'dbo.Tasinmaz_Table') AND C.name IN (N'EdinmeSekli', N'EnvanterdenCikmaSebebi'))
                OR (C.object_id = OBJECT_ID(N'dbo.TasinmazKaynakHedef_Table') AND C.name = N'CikarmaSebebi'))
              AND C.max_length <> -1
              AND ((C.system_type_id = TYPE_ID(N'nvarchar') AND C.max_length < 112)
                OR (C.system_type_id = TYPE_ID(N'varchar') AND C.max_length < 56))
            ORDER BY C.object_id, C.column_id
            FOR XML PATH(''), TYPE
        ).value('.', 'nvarchar(max)');

        IF @Islem = 'UYGULA' AND @Genislet <> N'' EXEC sys.sp_executesql @Genislet;

        ;WITH Degerler AS
        (
            SELECT V.Alan, T.Id AS KayitId, T.Id AS TasinmazId, V.Deger
            FROM dbo.Tasinmaz_Table AS T
            CROSS APPLY (VALUES
                ('E', CONVERT(nvarchar(max), T.EdinmeSekli) COLLATE Latin1_General_100_BIN2),
                ('C', CONVERT(nvarchar(max), T.EnvanterdenCikmaSebebi) COLLATE Latin1_General_100_BIN2)
            ) AS V(Alan, Deger)
            UNION ALL
            SELECT 'B', R.Id, R.KaynakTasinmazId, CONVERT(nvarchar(max), R.CikarmaSebebi) COLLATE Latin1_General_100_BIN2
            FROM dbo.TasinmazKaynakHedef_Table AS R
        )
        INSERT INTO @Plan (Alan, KayitId, TasinmazId, Onceki, Sonraki, NotMetni)
        SELECT D.Alan, D.KayitId, D.TasinmazId, D.Deger, M.Yeni,
               CASE WHEN M.Eski IS NULL THEN N'Tanınmayan değer. Korunacak.' ELSE M.NotMetni END
        FROM Degerler AS D
        LEFT JOIN @Esleme AS M ON M.Tur = CASE WHEN D.Alan = 'B' THEN 'C' ELSE D.Alan END
                              AND M.Eski = LTRIM(RTRIM(D.Deger))
        WHERE NULLIF(LTRIM(RTRIM(D.Deger)), N'') IS NOT NULL
          AND (M.Yeni IS NULL OR D.Deger <> M.Yeni OR DATALENGTH(D.Deger) <> DATALENGTH(M.Yeni));

        SELECT CASE Alan WHEN 'E' THEN N'Edinme' WHEN 'C' THEN N'Çıkış' ELSE N'Bağlantı' END AS [Alan],
               Onceki AS [Eski değer], Sonraki AS [Yeni değer], COUNT(*) AS [Satır sayısı],
               COALESCE(NotMetni, N'Güncellenecek') AS [Karar]
        FROM @Plan GROUP BY Alan, Onceki, Sonraki, NotMetni ORDER BY Alan, Onceki;

        SELECT TasinmazId AS [Taşınmaz ID], Alan, KayitId AS [Kayıt ID], Onceki AS [Korunan değer], NotMetni AS [İnceleme]
        FROM @Plan WHERE Sonraki IS NULL ORDER BY Alan, Onceki, TasinmazId;

        IF @Islem = 'ONIZLE'
        BEGIN
            SELECT @Genislet AS [Gereken sütun genişletmeleri];
            RETURN;
        END;

        IF EXISTS (SELECT 1 FROM @Plan WHERE Sonraki IS NOT NULL)
        BEGIN
            IF OBJECT_ID(N'dbo.TBYS_TasinmazNedenYedek_20261231', N'U') IS NULL
                CREATE TABLE dbo.TBYS_TasinmazNedenYedek_20261231
                (
                    IslemId uniqueidentifier NOT NULL, Alan char(1) NOT NULL, KayitId int NOT NULL, TasinmazId int NOT NULL,
                    Onceki nvarchar(max) NOT NULL, Sonraki nvarchar(max) NOT NULL,
                    UygulamaUtc datetime2 NOT NULL DEFAULT SYSUTCDATETIME(), GeriAlmaUtc datetime2 NULL,
                    PRIMARY KEY (IslemId, Alan, KayitId)
                );

            INSERT INTO dbo.TBYS_TasinmazNedenYedek_20261231 (IslemId, Alan, KayitId, TasinmazId, Onceki, Sonraki)
            SELECT @IslemId, Alan, KayitId, TasinmazId, Onceki, Sonraki FROM @Plan WHERE Sonraki IS NOT NULL;
        END;
    END
    ELSE
    BEGIN
        IF @GeriAlId IS NULL OR OBJECT_ID(N'dbo.TBYS_TasinmazNedenYedek_20261231', N'U') IS NULL
            THROW 50004, N'Geri alma için yedek ve geçerli işlem kimliği gereklidir.', 1;
        SET @IslemId = @GeriAlId;
        INSERT INTO @Plan (Alan, KayitId, TasinmazId, Onceki, Sonraki)
        SELECT Alan, KayitId, TasinmazId, Sonraki, Onceki
        FROM dbo.TBYS_TasinmazNedenYedek_20261231 WITH (UPDLOCK, HOLDLOCK)
        WHERE IslemId = @IslemId AND GeriAlmaUtc IS NULL;
        IF @@ROWCOUNT = 0
            THROW 50005, N'İşlem bulunamadı veya daha önce geri alındı.', 1;
    END;

    -- Aynı alanları uygulama ve geri alma için kullan. Bu arada değişmiş/silinmiş satırları ezme.
    SELECT @Beklenen = COUNT(*) FROM @Plan WHERE Sonraki IS NOT NULL;
    IF @Beklenen = 0
    BEGIN
        COMMIT TRANSACTION;
        SELECT @Islem AS [İşlem], CAST(NULL AS uniqueidentifier) AS [İşlem kimliği], 0 AS [Değişen alan sayısı];
        RETURN;
    END;
    SET @Etkilenen = 0;

    UPDATE T SET EdinmeSekli = P.Sonraki
    FROM dbo.Tasinmaz_Table AS T
    JOIN @Plan AS P ON P.Alan = 'E' AND P.KayitId = T.Id
    WHERE P.Sonraki IS NOT NULL
      AND CONVERT(nvarchar(max), T.EdinmeSekli) COLLATE Latin1_General_100_BIN2 = P.Onceki
      AND DATALENGTH(CONVERT(nvarchar(max), T.EdinmeSekli)) = DATALENGTH(P.Onceki);
    SET @Etkilenen += @@ROWCOUNT;

    UPDATE T SET EnvanterdenCikmaSebebi = P.Sonraki
    FROM dbo.Tasinmaz_Table AS T
    JOIN @Plan AS P ON P.Alan = 'C' AND P.KayitId = T.Id
    WHERE P.Sonraki IS NOT NULL
      AND CONVERT(nvarchar(max), T.EnvanterdenCikmaSebebi) COLLATE Latin1_General_100_BIN2 = P.Onceki
      AND DATALENGTH(CONVERT(nvarchar(max), T.EnvanterdenCikmaSebebi)) = DATALENGTH(P.Onceki);
    SET @Etkilenen += @@ROWCOUNT;

    UPDATE R SET CikarmaSebebi = P.Sonraki
    FROM dbo.TasinmazKaynakHedef_Table AS R
    JOIN @Plan AS P ON P.Alan = 'B' AND P.KayitId = R.Id AND P.TasinmazId = R.KaynakTasinmazId
    WHERE P.Sonraki IS NOT NULL
      AND CONVERT(nvarchar(max), R.CikarmaSebebi) COLLATE Latin1_General_100_BIN2 = P.Onceki
      AND DATALENGTH(CONVERT(nvarchar(max), R.CikarmaSebebi)) = DATALENGTH(P.Onceki);
    SET @Etkilenen += @@ROWCOUNT;

    IF @Etkilenen <> @Beklenen
        THROW 50006, N'Kayıt sayısı veya değerler değişti. İşlem geri alındı.', 1;

    -- Kod sayfasından, kesilmeden veya tetikleyicilerden kaynaklanan metin kaybını da engelle.
    IF EXISTS
    (
        SELECT 1
        FROM @Plan AS P
        LEFT JOIN dbo.Tasinmaz_Table AS T ON P.Alan IN ('E', 'C') AND T.Id = P.KayitId
        LEFT JOIN dbo.TasinmazKaynakHedef_Table AS R ON P.Alan = 'B' AND R.Id = P.KayitId AND R.KaynakTasinmazId = P.TasinmazId
        CROSS APPLY (VALUES (CASE P.Alan
            WHEN 'E' THEN CONVERT(nvarchar(max), T.EdinmeSekli) COLLATE Latin1_General_100_BIN2
            WHEN 'C' THEN CONVERT(nvarchar(max), T.EnvanterdenCikmaSebebi) COLLATE Latin1_General_100_BIN2
            WHEN 'B' THEN CONVERT(nvarchar(max), R.CikarmaSebebi) COLLATE Latin1_General_100_BIN2 END)) AS V(Deger)
        WHERE P.Sonraki IS NOT NULL AND (V.Deger IS NULL OR V.Deger <> P.Sonraki OR DATALENGTH(V.Deger) <> DATALENGTH(P.Sonraki))
    )
        THROW 50007, N'Kaydedilen metin beklenen değerle uyuşmuyor. İşlem geri alındı.', 1;

    IF @Islem = 'GERI_AL'
        UPDATE dbo.TBYS_TasinmazNedenYedek_20261231 SET GeriAlmaUtc = SYSUTCDATETIME()
        WHERE IslemId = @IslemId AND GeriAlmaUtc IS NULL;

    COMMIT TRANSACTION;
    SELECT @Islem AS [İşlem], CASE WHEN @Etkilenen > 0 THEN @IslemId END AS [İşlem kimliği],
           @Etkilenen AS [Değişen alan sayısı];
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
