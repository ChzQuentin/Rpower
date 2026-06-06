namespace RPower.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private async void OnCreditClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(CreditPage));
        }
        private async void OnScoreClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(ScorePage));
        }
        private async void OnRulesClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(RulesPage));
        }
        private async void OnPlayClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(GameModePage));
        }
    }
}