namespace RPower.Views;

public partial class RulesPage : ContentPage
{
    public RulesPage()
    {
        InitializeComponent();
    }

    private void Toggle(Border content, Label arrow)
    {
        content.IsVisible = !content.IsVisible;
        arrow.Text = content.IsVisible ? "▼" : "▶";
    }

    private void OnRule1Tapped(object? sender, EventArgs e) => Toggle(Rule1Content, Arrow1);
    private void OnRule2Tapped(object? sender, EventArgs e) => Toggle(Rule2Content, Arrow2);
    private void OnRule3Tapped(object? sender, EventArgs e) => Toggle(Rule3Content, Arrow3);
    private void OnRule4Tapped(object? sender, EventArgs e) => Toggle(Rule4Content, Arrow4);

    private async void OnExitClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MainPage));
    }
}