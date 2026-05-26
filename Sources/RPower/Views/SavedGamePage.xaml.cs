namespace RPower.Views;

public partial class SavedGamePage : ContentPage
{
    public SavedGamePage()
    {
        InitializeComponent();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
