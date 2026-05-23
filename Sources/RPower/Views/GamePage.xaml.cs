using RPower.ViewModels;

namespace RPower.Views;

[QueryProperty(nameof(Mode), "mode")]
public partial class GamePage : ContentPage
{
    public string Mode { get; set; } = "HvH";

    private readonly GameViewModel _vm = new GameViewModel();

    public GamePage()
    {
        InitializeComponent();
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        bool isBotMode = Mode == "BvH";
        Player2Label.Text = isBotMode ? "Player 2 (BOT - YELLOW)" : "Player 2 (YELLOW)";
        Player2NameEntry.Text = isBotMode ? "BOT" : "Player 2";
        Player2NameEntry.IsEnabled = !isBotMode;
    }

    private void OnStartGameClicked(object sender, EventArgs e)
    {
        string p1 = string.IsNullOrWhiteSpace(Player1NameEntry.Text) ? "Player 1" : Player1NameEntry.Text.Trim();
        string p2 = string.IsNullOrWhiteSpace(Player2NameEntry.Text) ? "Player 2" : Player2NameEntry.Text.Trim();

        _vm.InitGame(p1, p2, Mode == "BvH");
        NameInputOverlay.IsVisible = false;
    }

    private async void OnMenuClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }
}