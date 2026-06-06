namespace RPower.Views;

public partial class CreditPage : ContentPage
{
    public CreditPage()
    {
        InitializeComponent();
    }

    private async void OnExitClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MainPage));
    }
}