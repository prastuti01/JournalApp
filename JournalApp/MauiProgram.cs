using Microsoft.Extensions.Logging;
using JournalApp.Data;
using JournalApp.Services;

namespace JournalApp;

public static class MauiProgram
{
    // Configure and build the MAUI application
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            // Register custom fonts
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        // Register Blazor WebView for hybrid app
        builder.Services.AddMauiBlazorWebView();
        
        // Register authentication state as singleton for app-wide access
        builder.Services.AddSingleton<AuthState>();
        
        // Register theme service for managing light/dark mode
        builder.Services.AddScoped<ThemeService>();
        
        // Register authentication service for login/register operations
        builder.Services.AddScoped<AuthenticationService>();
        
#if DEBUG
        // Add developer tools and debug logging in debug builds
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif
        
        // Register database context
        builder.Services.AddDbContext<AppDbContext>();
        
        // Register PDF export service
        builder.Services.AddScoped<PdfExportService>();
        
        var app = builder.Build();
        
        // Initialize database and restore user session
        using (var scope = app.Services.CreateScope())
        {
            // Ensure database is created
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
            
            // Restore previous session if user was logged in
            var authState = scope.ServiceProvider.GetRequiredService<AuthState>();
            authState.RestoreSession();
        }
        
        return app;
    }
}