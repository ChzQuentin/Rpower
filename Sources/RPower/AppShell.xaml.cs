using RPower.Views;

namespace RPower
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(CreditPage), typeof(CreditPage));
            Routing.RegisterRoute(nameof(ScorePage), typeof(ScorePage));
            Routing.RegisterRoute(nameof(RulesPage), typeof(RulesPage));
        }
    }
}
