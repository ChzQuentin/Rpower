using RPower.Lib.Manager;
using RPower.Lib.Model;

namespace RPower.Views;

public partial class SavedGamePage : ContentPage
{
    private readonly PersistenceManager _persistence = new PersistenceManager();

    private readonly Label[] _labels;
    private readonly Button[] _buttons;

    public SavedGamePage()
    {
        InitializeComponent();
        _labels = [SlotLabel1, SlotLabel2, SlotLabel3, SlotLabel4, SlotLabel5];
        _buttons = [SlotButton1, SlotButton2, SlotButton3, SlotButton4, SlotButton5];
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshSlots();
    }

    private void RefreshSlots()
    {
        List<Game> games = _persistence.ListGames();

        for (int i = 0; i < 5; i++)
        {
            int slot = i + 1;
            Game? match = games.FirstOrDefault(g => g.Slot == slot);

            if (match != null)
            {
                string p1 = match.Players[0].Name;
                string p2 = match.Players[1].Name;
                _labels[i].Text = $"Slot {slot} : {p1} vs {p2} — Tour {match.Tour}";
                _labels[i].TextColor = Colors.White;
                _buttons[i].IsEnabled = true;
            }
            else
            {
                _labels[i].Text = $"Slot {slot} : Empty";
                _labels[i].TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#A9A9A9");
                _buttons[i].IsEnabled = false;
            }
        }
    }

    private async void OnLoadClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        if (!int.TryParse(btn.CommandParameter?.ToString(), out int slot)) return;

        Game game = _persistence.LoadGame(slot);
        // Navigation vers la page de jeu avec la partie chargée
        // À adapter selon ta page de jeu et son constructeur
        // await Navigation.PushAsync(new GamePage(game));
        await DisplayAlert("Chargé", $"Slot {slot} chargé — Tour {game.Tour}", "OK");
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}