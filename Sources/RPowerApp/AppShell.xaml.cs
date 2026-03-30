namespace RPowerApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("ScorePage", typeof(RPowerApp.Views.ScorePage));
        Routing.RegisterRoute("GameRules", typeof(RPowerApp.Views.GameRules));

    }

}