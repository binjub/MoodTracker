using Microsoft.Extensions.Logging;
using MoodTracker.Config;
using MoodTracker.Application.Services;
using MoodTracker.Domain.Repositories;
using MoodTracker.Infrastructure.Repositories;

namespace MoodTracker;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => { fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular"); });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // Register database configuration
        builder.Services.AddSingleton<DatabaseConfig>();

        // Register repositories (Infrastructure Layer)
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IJournalRepository, JournalRepository>();

        // Register application services (Application Layer)
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IJournalService, JournalService>();
        builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
        builder.Services.AddScoped<IPdfExportService, PdfExportService>();
        builder.Services.AddSingleton<IThemeService, ThemeService>();

        return builder.Build();
    }
}