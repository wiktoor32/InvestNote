using InvestNote.Data;
using InvestNote.Services;
using InvestNote.ViewModels;
using InvestNote.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InvestNote
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            var connectionString = @"Server=.\SQLEXPRESS;Database=InvestNoteDb;Trusted_Connection=True;TrustServerCertificate=True;";

            builder.Services.AddDbContextFactory<InvestNoteDbContext>(
                options => options.UseSqlServer(connectionString));

            builder.Services.AddSingleton<LookupService>();

            builder.Services.AddTransient<BrokerageAccountsViewModel>();
            builder.Services.AddTransient<BrokerageAccountsPage>();
            builder.Services.AddTransient<PortfolioViewModel>();
            builder.Services.AddTransient<PortfolioPage>();
            builder.Services.AddTransient<TransactionsViewModel>();
            builder.Services.AddTransient<TransactionsPage>();

            return builder.Build();
        }
    }
}
