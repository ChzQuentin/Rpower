using RPower.Lib.Managers;
using RPower.Lib.Models;
using RPower.Lib.Persistence;

namespace RPower.Views;

public partial class SavedGamePage : ContentPage
{
    // Utilisation des interfaces et managers globaux injectés
    private readonly GameManager _gameMgr;
    private readonly ILoadManager _loadManager;

    private readonly Label[] _labels;
    private readonly Button[] _buttons;

    // Le constructeur reçoit automatiquement les instances par Injection de Dépendances
    public SavedGamePage(GameManager gameManager, ILoadManager loadManager)
    {
        InitializeComponent();

        _gameMgr = gameManager;
        _loadManager = loadManager;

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
        // On récupère toutes les parties sauvegardées
        Game[] games = _loadManager.ListGames();

        for (int i = 0; i < 5; i++)
        {
            int slotIndex = i; // 0 à 4 pour les slots du XmlLoadManager
            int displaySlotNumber = i + 1; // 1 à 5 pour l'affichage utilisateur

            // On cherche si une partie correspond à ce slot (généralement stocké dans match.Slot ou via l'index de liste)
            Game? match = games.FirstOrDefault(g => g.Slot == slotIndex || g.Slot == displaySlotNumber);

            if (match != null)
            {
                string p1 = match.Players[0].Name;
                string p2 = match.Players[1].Name;
                // Correction : match.Tour ou match.TurnCount (adapte selon ta propriété exacte de Game, souvent Tour ou TurnCount)
                _labels[i].Text = $"Slot {displaySlotNumber} : {p1} vs {p2}";
                _labels[i].TextColor = Colors.White;
                _buttons[i].IsEnabled = true;
            }
            else
            {
                _labels[i].Text = $"Slot {displaySlotNumber} : Empty";
                _labels[i].TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#A9A9A9");
                _buttons[i].IsEnabled = false;
            }
        }
    }

    private async void OnLoadClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        if (!int.TryParse(btn.CommandParameter?.ToString(), out int displaySlot)) return;

        // Conversion du slot d'affichage (1-5) vers l'index de stockage (0-4) si nécessaire
        int slotIndex = displaySlot - 1;

        Game game = _loadManager.LoadGame(slotIndex);

        if (game != null)
        {
            // IMPORTANT : On injecte la partie chargée dans le GameManager global
            // pour que la GamePage puisse la récupérer automatiquement à l'ouverture !
            _gameMgr.Game = game;

            // Détermination du mode de jeu selon la présence d'un Bot
            bool hasBot = game.Players.Any(p => p.IsBot);
            string mode = hasBot ? "BvH" : "HvH";

            // Navigation automatique vers la page de jeu avec le bon mode
            await Shell.Current.GoToAsync($"///{nameof(GamePage)}?mode={mode}");
        }
        else
        {
            await DisplayAlert("Error", "Unable to load this save slot.", "OK");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        // Utilisation de la navigation Shell pour retourner en arrière de façon fluide
        await Shell.Current.GoToAsync("..");
    }
}