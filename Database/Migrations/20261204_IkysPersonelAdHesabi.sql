IF COL_LENGTH(N'dbo.Personel_Table', N'AdHesapDurumu') IS NULL
    ALTER TABLE dbo.Personel_Table ADD AdHesapDurumu tinyint NULL;
