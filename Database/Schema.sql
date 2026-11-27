-- InvestNote - Database Schema
-- Database engine: Microsoft SQL Server
-- Creates the database, tables and constraints.

CREATE DATABASE InvestNoteDb;
GO

USE InvestNoteDb;
GO

-- Create Brokers table
CREATE TABLE dbo.Brokers
(
	Id INT IDENTITY(1,1) NOT NULL,
	FullName NVARCHAR(150) NOT NULL,
	ShortName NVARCHAR(30) NOT NULL,

	CONSTRAINT PK_Brokers PRIMARY KEY (Id),
	CONSTRAINT UQ_Brokers_FullName UNIQUE (FullName),
	CONSTRAINT UQ_Brokers_ShortName UNIQUE (ShortName)
);

-- Create Currencies table
CREATE TABLE dbo.Currencies
(
	Id INT IDENTITY(1,1) NOT NULL,
	Code CHAR(3) NOT NULL,
	Name NVARCHAR(50) NOT NULL,

	CONSTRAINT PK_Currencies PRIMARY KEY (Id),
    CONSTRAINT UQ_Currencies_Code UNIQUE (Code),
    CONSTRAINT UQ_Currencies_Name UNIQUE (Name)
);

-- Create AssetTypes table
CREATE TABLE dbo.AssetTypes
(
	Id INT IDENTITY(1,1) NOT NULL,
	Name NVARCHAR(50) NOT NULL,

	CONSTRAINT PK_AssetTypes PRIMARY KEY (Id),
    CONSTRAINT UQ_AssetTypes_Name UNIQUE (Name)
);

-- Create CashOperationTypes table
CREATE TABLE dbo.CashOperationTypes
(
    Id INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(50) NOT NULL,
    Direction SMALLINT NOT NULL,

    CONSTRAINT PK_CashOperationTypes PRIMARY KEY (Id),
    CONSTRAINT UQ_CashOperationTypes_Name UNIQUE (Name),
    CONSTRAINT CK_CashOperationTypes_Direction 
		CHECK (Direction IN (1, -1))
);

-- Create TransactionTypes table
CREATE TABLE dbo.TransactionTypes
(
    Id INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(50) NOT NULL,
    Direction SMALLINT NOT NULL,

    CONSTRAINT PK_TransactionTypes PRIMARY KEY (Id),
    CONSTRAINT UQ_TransactionTypes_Name UNIQUE (Name),
    CONSTRAINT CK_TransactionTypes_Direction 
		CHECK (Direction IN (1, -1))
);

-- Create BrokerageAccounts table
CREATE TABLE dbo.BrokerageAccounts
(
	Id INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    BrokerId INT NOT NULL,
    CurrencyId INT NOT NULL,
    IsActive BIT NOT NULL
        CONSTRAINT DF_BrokerageAccounts_IsActive DEFAULT (1),

    CONSTRAINT PK_BrokerageAccounts PRIMARY KEY (Id),
    CONSTRAINT UQ_BrokerageAccounts_Name UNIQUE (Name),

    CONSTRAINT FK_BrokerageAccounts_Brokers
        FOREIGN KEY (BrokerId)
        REFERENCES dbo.Brokers (Id),

    CONSTRAINT FK_BrokerageAccounts_Currencies
        FOREIGN KEY (CurrencyId)
        REFERENCES dbo.Currencies (Id)
);

-- Create Instruments table
CREATE TABLE dbo.Instruments
(
    Id INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(150) NOT NULL,
    Symbol NVARCHAR(30) NOT NULL,
    Isin CHAR(12) NOT NULL,
    AssetTypeId INT NOT NULL,

    CONSTRAINT PK_Instruments PRIMARY KEY (Id),
    CONSTRAINT UQ_Instruments_Isin UNIQUE (Isin),

    CONSTRAINT FK_Instruments_AssetTypes
        FOREIGN KEY (AssetTypeId)
        REFERENCES dbo.AssetTypes (Id)
);

-- Create CashOperations table
CREATE TABLE dbo.CashOperations
(
    Id INT IDENTITY(1,1) NOT NULL,
    BrokerageAccountId INT NOT NULL,
    CashOperationTypeId INT NOT NULL,
    Amount DECIMAL(19,2) NOT NULL,
    OperationDate DATE NOT NULL,
    Note NVARCHAR(250) NULL,

    CONSTRAINT PK_CashOperations PRIMARY KEY (Id),

    CONSTRAINT CK_CashOperations_Amount
        CHECK (Amount > 0),

    CONSTRAINT FK_CashOperations_BrokerageAccounts
        FOREIGN KEY (BrokerageAccountId)
        REFERENCES dbo.BrokerageAccounts (Id),

    CONSTRAINT FK_CashOperations_CashOperationTypes
        FOREIGN KEY (CashOperationTypeId)
        REFERENCES dbo.CashOperationTypes (Id)
);

-- Create Transactions table
CREATE TABLE dbo.Transactions
(
    Id INT IDENTITY(1,1) NOT NULL,
    BrokerageAccountId INT NOT NULL,
    InstrumentId INT NOT NULL,
    TransactionTypeId INT NOT NULL,
    Quantity DECIMAL(18,6) NOT NULL,
    UnitPrice DECIMAL(19,4) NOT NULL,
    Fee DECIMAL(19,2) NOT NULL
        CONSTRAINT DF_Transactions_Fee DEFAULT (0),
    TransactionDate DATE NOT NULL,
    Note NVARCHAR(250) NULL,

    CONSTRAINT PK_Transactions PRIMARY KEY (Id),

    CONSTRAINT CK_Transactions_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_Transactions_UnitPrice
        CHECK (UnitPrice > 0),

    CONSTRAINT CK_Transactions_Fee
        CHECK (Fee >= 0),

    CONSTRAINT FK_Transactions_BrokerageAccounts
        FOREIGN KEY (BrokerageAccountId)
        REFERENCES dbo.BrokerageAccounts (Id),

    CONSTRAINT FK_Transactions_Instruments
        FOREIGN KEY (InstrumentId)
        REFERENCES dbo.Instruments (Id),

    CONSTRAINT FK_Transactions_TransactionTypes
        FOREIGN KEY (TransactionTypeId)
        REFERENCES dbo.TransactionTypes (Id)
);