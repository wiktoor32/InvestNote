-- InvestNote - Seed Data
-- Database engine: Microsoft SQL Server
-- Populates lookup tables with initial data.

USE InvestNoteDb;
GO

-- Brokers
INSERT INTO dbo.Brokers (FullName, ShortName)
VALUES
    (N'XTB S.A.', N'XTB'),
    (N'Dom Maklerski mBanku', N'MBANK'),
    (N'Interactive Brokers', N'IBKR');

-- Currencies
INSERT INTO dbo.Currencies (Code, Name)
VALUES
    ('PLN', N'Polski złoty'),
    ('EUR', N'Euro'),
    ('USD', N'Dolar amerykański'),
    ('GBP', N'Funt szterling');

-- Asset types
INSERT INTO dbo.AssetTypes (Name)
VALUES
    (N'Akcja'),
    (N'ETF'),
    (N'Surowiec');

-- Cash operation types
INSERT INTO dbo.CashOperationTypes (Name, Direction)
VALUES
    (N'Wpłata', 1),
    (N'Wypłata', -1);

-- Transaction types
INSERT INTO dbo.TransactionTypes (Name, Direction)
VALUES
    (N'Kupno', -1),
    (N'Sprzedaż', 1);