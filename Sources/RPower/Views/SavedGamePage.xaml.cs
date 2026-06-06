using RPower.Lib.Managers;
using RPower.Lib.Models;
using RPower.Lib.Persistence;

namespace RPower.Views;

public partial class SavedGamePage : ContentPage
{
    private readonly GameManager gameManager = App.Current.GameManager;

    private readonly ILoadManager loadManager = App.Current.LoadManager;

    private readonly Label[] labels;

    private readonly Button[] buttons;

    public SavedGamePage()
    {
        InitializeComponent();

        labels = [SlotLabel1, SlotLabel2, SlotLabel3, SlotLabel4, SlotLabel5];
        buttons = [SlotButton1, SlotButton2, SlotButton3, SlotButton4, SlotButton5];
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshSlots();
    }

    private void RefreshSlots()
    {
        Game[]? games = loadManager.ListGames();

        for (int i = 0; i < 5; i++)
        {
            int slotIndex = i;
            int displaySlotNumber = i + 1;

            Game? match = games!.FirstOrDefault(g => g.Slot == slotIndex || g.Slot == displaySlotNumber);

            if (match != null)
            {
                string p1 = match.Players[0].Name;
                string p2 = match.Players[1].Name;
                labels[i].Text = $"Slot {displaySlotNumber} : {p1} vs {p2}";
                labels[i].TextColor = Colors.White;
                buttons[i].IsEnabled = true;
            }
            else
            {
                labels[i].Text = $"Slot {displaySlotNumber} : Empty";
                labels[i].TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#A9A9A9");
                buttons[i].IsEnabled = false;
            }
        }
    }

    private async void OnLoadClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        if (!int.TryParse(btn.CommandParameter?.ToString(), out int displaySlot)) return;

        int slotIndex = displaySlot - 1;

        Game? game = loadManager.LoadGame(slotIndex);

        if (game != null)
        {
            gameManager.Game = game;

            bool hasBot = game.Players.Any(p => p.IsBot);
            string mode = hasBot ? "BvH" : "HvH";

            await Shell.Current.GoToAsync($"{nameof(GamePage)}?mode={mode}");
        }
        else
        {
            await DisplayAlertAsync("Error", "Unable to load this save slot.", "OK");
        }
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}