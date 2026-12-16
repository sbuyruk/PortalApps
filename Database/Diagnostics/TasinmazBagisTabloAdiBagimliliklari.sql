-- Yayından önce hedef PortalApps veritabanında çalıştırın.
-- Katalogda veya modül metninde eski tablo adına başvuran nesneleri listeler.
-- Sonuçtaki tanımları inceleyin. Dış rapor ve uygulama sorguları bu katalogda yer almaz.
DECLARE @KaynakId int = OBJECT_ID(N'dbo.Bagis_Table', N'U');

SELECT SCHEMA_NAME(o.schema_id) AS Sema, o.name AS Nesne, o.type_desc AS Tur
FROM sys.objects AS o
WHERE o.is_ms_shipped = 0
  AND (EXISTS (
          SELECT 1 FROM sys.sql_expression_dependencies AS d
          WHERE d.referencing_id = o.object_id AND d.referenced_id = @KaynakId
      ) OR EXISTS (
          SELECT 1 FROM sys.sql_modules AS m
          WHERE m.object_id = o.object_id
            AND PATINDEX(N'%[^a-zA-Z0-9_]Bagis[_]Table[^a-zA-Z0-9_]%',
                         N' ' + COALESCE(m.definition, N'') + N' ') > 0
      ) OR EXISTS (
          SELECT 1 FROM sys.synonyms AS s
          WHERE s.object_id = o.object_id AND PARSENAME(s.base_object_name, 1) = N'Bagis_Table'
      ))
ORDER BY Sema, Nesne;
