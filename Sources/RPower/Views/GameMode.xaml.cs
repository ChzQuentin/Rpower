namespace RPower.Views;

public partial class GameModePage : ContentPage
{
    public GameModePage()
    {
        InitializeComponent();
    }

    private async void OnHumanVsHumanClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(GamePage)}?mode=HvH");
    }

    private async void OnBotVsHumanClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(GamePage)}?mode=BvH");
    }

    private async void OnSavedGameClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SavedGamePage));
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MainPage));
    }
}