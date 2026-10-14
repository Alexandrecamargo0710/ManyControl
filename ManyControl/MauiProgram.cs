using ManyControl.Data;
using ManyControl.Services;
using ManyControl.ViewModels;
using ManyControl.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ManyControl;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
#if DEBUG
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "manycontrol-teste.db");
#else
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "manycontrol-sync.db");
#endif

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton(dbPath);
        builder.Services.AddDbContextFactory<FinanceDbContext>((serviceProvider, options) =>
        {
            var path = serviceProvider.GetRequiredService<string>();
            options.UseSqlite($"Data Source={path}");
        });
        builder.Services.AddSingleton<IDialogService, DialogService>();
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<FinanceService>();
        builder.Services.AddSingleton<GoogleDriveService>();
        builder.Services.AddSingleton<SyncService>();
        builder.Services.AddSingleton<UpdateService>();
        builder.Services.AddSingleton<ChangelogService>();

        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>();
        builder.Services.AddSingleton<ExtratoViewModel>();
        builder.Services.AddSingleton<ExtratoPage>();
        builder.Services.AddSingleton<ConfiguracoesViewModel>();
        builder.Services.AddSingleton<ConfiguracoesPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();

        using var scope = app.Services.CreateScope();
        var databaseService = scope.ServiceProvider.GetRequiredService<DatabaseService>();
        databaseService.InitializeAsync().GetAwaiter().GetResult();

        return app;
    }
}
