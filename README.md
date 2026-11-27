# InvestNote

InvestNote is a **Windows desktop investment tracking application** developed as a C#/.NET learning and portfolio project using .NET MAUI, Entity Framework Core, and Microsoft SQL Server. It is designed to manage brokerage accounts, investment transactions, cash movements, and investment portfolios.

The project is being developed as part of a university course in business application development and as an opportunity to improve my practical C#/.NET development skills. It focuses on XAML user interfaces, Shell navigation, application theming, relational database design, Dependency Injection, and the Database First approach.

The idea for InvestNote grew out of my personal interest in stock market investing. I wanted a dedicated place to record and organize my own investments, with an interface and features tailored to my individual needs and preferences. Rather than developing an application solely to meet university requirements, I decided to build a tool that I would genuinely enjoy using and could continue to develop over time.

The application focuses on manually recorded investment data rather than real-time market prices.

**Project status:** In development.

## Features

### User interface and navigation

- Windows desktop user interface built with .NET MAUI and XAML.
- Sidebar navigation using .NET MAUI Shell.
- Five main application sections: Dashboard, Portfolio, Transactions, Brokerage Accounts, and Reports.
- Light and dark themes with persistent user preferences.
- Custom Windows title bar with theme-aware window controls.
- Shared color resources, styles, and application icons.
- Polish-language user interface.

### Database and data access

- Relational database schema consisting of nine tables and eight foreign keys.
- Entity models and `InvestNoteDbContext` generated from an existing SQL Server database using **EF Core Database First** scaffolding.
- SQL Server provider and DbContext registration through Dependency Injection.
- SQL scripts for database creation and initial lookup data.
- Database-level constraints to maintain referential integrity and validate stored values.

### Planned features

- **Dashboard:** display available cash, invested capital, and realized profit or loss for a selected brokerage account.
- **Portfolio:** display financial instruments, quantities, average purchase prices, and invested capital, with account and asset type filters.
- **Transactions:** record and browse buy and sell transactions, including fractional quantities, prices, and fees.
- **Brokerage accounts:** create and manage accounts, record deposits and withdrawals, and track available cash in the account currency.
- **Reports:** provide investment summaries and statistics based on recorded transactions.
- Implement the MVVM pattern, data binding, asynchronous data access, LINQ queries, input validation, and investment-related business rules.

The current version provides the application interface and database foundation. Database-backed views and investment management functionality are still under development.

## Tech stack

- **C# / .NET 10**
- **.NET MAUI** (Windows desktop application, Shell navigation)
- **XAML** (user interface, resource dictionaries, and styles)
- **Entity Framework Core 10** (Database First, scaffolding)
- **Microsoft SQL Server** (SQL Server Express)
- **T-SQL** (database schema and seed scripts)
- **Dependency Injection**
- **.NET MAUI Preferences** (persistent theme settings)

## Data model and database rules

The `InvestNoteDb` database consists of five lookup tables and four related tables:

| Table | Description |
| --- | --- |
| `Brokers` | Brokerage firms and their full and short names. |
| `Currencies` | Supported account currencies. |
| `AssetTypes` | Financial instrument categories, such as stocks, ETFs, and commodities. |
| `CashOperationTypes` | Deposit and withdrawal types. |
| `TransactionTypes` | Buy and sell transaction types. |
| `BrokerageAccounts` | Brokerage accounts associated with a broker and currency. |
| `Instruments` | Financial instruments identified by ISIN and associated with an asset type. |
| `CashOperations` | Deposits and withdrawals associated with brokerage accounts. |
| `Transactions` | Investment transactions, including quantities, unit prices, and fees. |

Relationships:

- **Broker 1 → many BrokerageAccounts**
- **Currency 1 → many BrokerageAccounts**
- **AssetType 1 → many Instruments**
- **BrokerageAccount 1 → many CashOperations**
- **CashOperationType 1 → many CashOperations**
- **BrokerageAccount 1 → many Transactions**
- **Instrument 1 → many Transactions**
- **TransactionType 1 → many Transactions**

The database schema defines the following rules:

- Unique broker names, currency codes and names, lookup names, brokerage account names, and instrument ISIN values.
- Fixed-length currency codes (`CHAR(3)`) and ISIN values (`CHAR(12)`).
- Positive cash operation amounts, transaction quantities, and unit prices.
- Non-negative transaction fees, with a default value of zero.
- Fractional instrument quantities supported through `DECIMAL(18,6)`.
- Brokerage accounts are active by default.
- Operation and transaction directions restricted to `1` and `-1`, representing increases and decreases in available cash.
- Foreign key constraints without cascading deletes.

The database schema is managed through SQL scripts rather than EF Core migrations:

- `Database/Schema.sql` creates the database, tables, relationships, and constraints.
- `Database/Seed.sql` populates the five lookup tables with initial data.

## Project structure

```text
InvestNote/
├── InvestNote.slnx
├── README.md
├── Database/
│   ├── Schema.sql              # Database schema and constraints
│   └── Seed.sql                # Initial lookup data
└── InvestNote/
    ├── Data/
    │   └── InvestNoteDbContext.cs  # Scaffolded EF Core DbContext
    ├── Models/                 # Scaffolded database entities
    ├── Platforms/              # Platform-specific configuration
    ├── Properties/             # Launch settings
    ├── Resources/
    │   ├── AppIcon/            # Application icon assets
    │   ├── Fonts/              # Application fonts
    │   ├── Images/             # Logo and navigation icons
    │   ├── Raw/                # Raw assets
    │   ├── Splash/             # Splash screen assets
    │   └── Styles/             # Shared colors and styles
    ├── Views/                  # XAML pages and code-behind
    ├── App.xaml                # Application resources
    ├── App.xaml.cs             # Window creation and theme initialization
    ├── AppShell.xaml           # Sidebar and Shell navigation
    ├── AppShell.xaml.cs        # Theme switching
    ├── MauiProgram.cs          # DI and application setup
    └── InvestNote.csproj       # Project configuration
```

## Getting started

### Prerequisites

- Windows 10 or Windows 11
- .NET 10 SDK
- Visual Studio with .NET MAUI development support and the required workloads
- Microsoft SQL Server (e.g. SQL Server Express)
- SQL Server Management Studio (SSMS) or another SQL Server client

### Setup

1. Clone the repository and open `InvestNote.slnx` in Visual Studio.

2. Connect to your local SQL Server instance and execute the following scripts in order:

   - `Database/Schema.sql` — creates the `InvestNoteDb` database and its tables.
   - `Database/Seed.sql` — inserts initial lookup data.

   These scripts are intended for a fresh database and should be executed only once.

3. Configure the connection string in `InvestNote/MauiProgram.cs` to match your local SQL Server instance. For example, with SQL Server Express and Windows authentication:

   ```csharp
   var connectionString = @"Server=.\SQLEXPRESS;Database=InvestNoteDb;Trusted_Connection=True;TrustServerCertificate=True;";
   ```

   Ensure that your Windows account has access to the database. `TrustServerCertificate=True` is intended for local development.

4. Restore the NuGet packages and install any missing .NET MAUI workloads if prompted.

5. Select the Windows Machine target in Visual Studio, then build and run the application.

The application is intended for Windows. No EF Core migrations or additional scaffolding are required for initial setup because the database schema scripts and generated entity models are already included in the repository.

## Author

Wiktor Kościelak
