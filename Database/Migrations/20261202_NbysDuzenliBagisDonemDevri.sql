-- NBYS paketini yayımlamadan önce çalıştırın.
IF COL_LENGTH(N'dbo.DuzenliNakitBagisci_Table', N'OncekiDonemBagisAdedi') IS NULL
BEGIN
    ALTER TABLE dbo.DuzenliNakitBagisci_Table ADD OncekiDonemBagisAdedi int NOT NULL
        CONSTRAINT DF_DuzenliNakitBagisci_OncekiDonemBagisAdedi DEFAULT (0)
        CONSTRAINT CK_DuzenliNakitBagisci_OncekiDonemBagisAdedi CHECK (OncekiDonemBagisAdedi >= 0);
END;
