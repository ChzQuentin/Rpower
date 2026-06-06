using Microsoft.Extensions.Logging;
using RPower.Views;
using RPower.Lib.Managers;
using RPower.Lib.Persistence;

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
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // ── 1. SERVICES & BACKEND SINGLETONS ──────────────────────────────────
        builder.Services.AddSingleton<GameManager>();

        // Liaison explicite avec ton autre projet RPower.Xml pour ILoadManager et ISaveManager
        builder.Services.AddSingleton<ILoadManager, RPower.Xml.XmlLoadManager>();
        builder.Services.AddSingleton<ISaveManager, RPower.Xml.XmlSaveManager>();

        // ── 2. PAGES MAUI ────────────────────────────────────────────────────
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<GameModePage>();
        builder.Services.AddTransient<GamePage>();
        builder.Services.AddTransient<SavedGamePage>();
        builder.Services.AddTransient<ScorePage>();
        builder.Services.AddTransient<RulesPage>();
        builder.Services.AddTransient<CreditPage>();

        var app = builder.Build();

        // ── 3. ENREGISTREMENT DES ROUTES DE NAVIGATION ────────────────────────
        Routing.RegisterRoute(nameof(GameModePage), typeof(GameModePage));
        Routing.RegisterRoute(nameof(GamePage), typeof(GamePage));
        Routing.RegisterRoute(nameof(SavedGamePage), typeof(SavedGamePage));
        Routing.RegisterRoute(nameof(ScorePage), typeof(ScorePage));
        Routing.RegisterRoute(nameof(RulesPage), typeof(RulesPage));
        Routing.RegisterRoute(nameof(CreditPage), typeof(CreditPage));

        return app;
    }
}