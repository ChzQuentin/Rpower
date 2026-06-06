using Microsoft.Extensions.Logging;
using Plugin.Maui.Audio; // <-- 1. AJOUT ICI
using RPower.Views;

namespace RPower;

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
                fonts.AddFont("Mosart.ttf", "Mosart");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // --- 2. AJOUT DE L'AUDIO ICI ---
        builder.Services.AddSingleton(AudioManager.Current);
        // -------------------------------

        // MAUI views
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<GameModePage>();
        builder.Services.AddTransient<GamePage>();
        builder.Services.AddTransient<SavedGamePage>();
        builder.Services.AddTransient<ScorePage>();
        builder.Services.AddTransient<RulesPage>();
        builder.Services.AddTransient<CreditPage>();

        var app = builder.Build();

        // Navigation routes
        Routing.RegisterRoute(nameof(GameModePage), typeof(GameModePage));
        Routing.RegisterRoute(nameof(GamePage), typeof(GamePage));
        Routing.RegisterRoute(nameof(SavedGamePage), typeof(SavedGamePage));
        Routing.RegisterRoute(nameof(ScorePage), typeof(ScorePage));
        Routing.RegisterRoute(nameof(RulesPage), typeof(RulesPage));
        Routing.RegisterRoute(nameof(CreditPage), typeof(CreditPage));

        return app;
    }
}