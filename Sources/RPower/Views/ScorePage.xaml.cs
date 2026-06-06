namespace RPower.Views;

public partial class ScorePage : ContentPage
{
    public ScorePage()
    {
        InitializeComponent();
    }

    private async void OnExitClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MainPage));
    }
}