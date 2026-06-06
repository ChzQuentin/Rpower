namespace RPower
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.GamePage), typeof(Views.GamePage));
            Routing.RegisterRoute(nameof(Views.CreditPage), typeof(Views.CreditPage));
            Routing.RegisterRoute(nameof(Views.ScorePage), typeof(Views.ScorePage));
            Routing.RegisterRoute(nameof(Views.RulesPage), typeof(Views.RulesPage));
            Routing.RegisterRoute(nameof(Views.GameModePage), typeof(Views.GameModePage));

        }
    }
}