namespace RPowerApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("ScorePage", typeof(RPowerApp.Views.ScorePage));
    }
}