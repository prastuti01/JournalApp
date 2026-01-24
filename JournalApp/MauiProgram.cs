using Microsoft.Extensions.Logging;
using JournalApp.Data;
using JournalApp.Services;

namespace JournalApp;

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
            });

        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddSingleton<AuthState>();
        builder.Services.AddScoped<ThemeService>();
        builder.Services.AddScoped<AuthenticationService>();
        
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif
        builder.Services.AddDbContext<AppDbContext>();
        builder.Services.AddScoped<PdfExportService>();
        
        var app = builder.Build();
        
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
            
            // Restore session if exists
            var authState = scope.ServiceProvider.GetRequiredService<AuthState>();
            authState.RestoreSession();
        }
        
        return app;
    }
}
