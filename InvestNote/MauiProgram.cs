using InvestNote.Data;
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

            builder.Services.AddDbContext<InvestNoteDbContext>(
                options => options.UseSqlServer(connectionString));
            return builder.Build();
        }
    }
}
