using Microsoft.Maui.Controls.Shapes;
using RPower.Lib.EventArgs;
using RPower.Lib.Managers;
using RPower.Lib.Models;
using RPower.Lib.Persistence;
using System.Windows.Input;
using GameGrid = RPower.Lib.Models.Grid;
using ModelColor = RPower.Lib.Models.Color;

namespace RPower.Views;

[QueryProperty(nameof(Mode), "mode")]
public partial class GamePage : ContentPage
{
    public string Mode { get; set; } = "HvH";

    private readonly GameManager _gameMgr;
    private readonly ISaveManager _saveManager;
    private Game? _currentGame;

    private bool _currentPlayerIsBot = false;
    private bool _partieTerminee = false;
    private bool _botPlaying = false;
    private ModelColor _botColor = ModelColor.YELLOW;
    private readonly bool[] _localBlocked = new bool[7];

    // Matrice pour suivre l'état de la grille et savoir où ajouter un nouveau pion
    private readonly string[,] _previousColors = new string[6, 7];

    // ── Propriétés bindables ─────────────────────────────────────────────────

    public static readonly BindableProperty Player1NameProperty =
        BindableProperty.Create(nameof(Player1Name), typeof(string), typeof(GamePage), "PLAYER 1");
    public string Player1Name
    {
        get => (string)GetValue(Player1NameProperty);
        set => SetValue(Player1NameProperty, value);
    }

    public static readonly BindableProperty Player2NameProperty =
        BindableProperty.Create(nameof(Player2Name), typeof(string), typeof(GamePage), "PLAYER 2");
    public string Player2Name
    {
        get => (string)GetValue(Player2NameProperty);
        set => SetValue(Player2NameProperty, value);
    }

    public static readonly BindableProperty CurrentTurnLabelProperty =
        BindableProperty.Create(nameof(CurrentTurnLabel), typeof(string), typeof(GamePage), "");
    public string CurrentTurnLabel
    {
        get => (string)GetValue(CurrentTurnLabelProperty);
        set => SetValue(CurrentTurnLabelProperty, value);
    }

    public static readonly BindableProperty EventNameProperty =
        BindableProperty.Create(nameof(EventName), typeof(string), typeof(GamePage), "");
    public string EventName
    {
        get => (string)GetValue(EventNameProperty);
        set => SetValue(EventNameProperty, value);
    }

    public static readonly BindableProperty EventDescriptionProperty =
        BindableProperty.Create(nameof(EventDescription), typeof(string), typeof(GamePage), "");
    public string EventDescription
    {
        get => (string)GetValue(EventDescriptionProperty);
        set => SetValue(EventDescriptionProperty, value);
    }

    public static readonly BindableProperty IsEventOverlayVisibleProperty =
        BindableProperty.Create(nameof(IsEventOverlayVisible), typeof(bool), typeof(GamePage), false);
    public bool IsEventOverlayVisible
    {
        get => (bool)GetValue(IsEventOverlayVisibleProperty);
        set => SetValue(IsEventOverlayVisibleProperty, value);
    }

    public static readonly BindableProperty IsGameOverVisibleProperty =
        BindableProperty.Create(nameof(IsGameOverVisible), typeof(bool), typeof(GamePage), false);
    public bool IsGameOverVisible
    {
        get => (bool)GetValue(IsGameOverVisibleProperty);
        set => SetValue(IsGameOverVisibleProperty, value);
    }

    public static readonly BindableProperty GameOverMessageProperty =
        BindableProperty.Create(nameof(GameOverMessage), typeof(string), typeof(GamePage), "");
    public string GameOverMessage
    {
        get => (string)GetValue(GameOverMessageProperty);
        set => SetValue(GameOverMessageProperty, value);
    }

    // ── Colonnes bloquées ────────────────────────────────────────────────────

    private static BindableProperty MakeBlockedProp(string name) =>
        BindableProperty.Create(name, typeof(bool), typeof(GamePage), false);

    public static readonly BindableProperty Col0BlockedProperty = MakeBlockedProp(nameof(Col0Blocked));
    public static readonly BindableProperty Col1BlockedProperty = MakeBlockedProp(nameof(Col1Blocked));
    public static readonly BindableProperty Col2BlockedProperty = MakeBlockedProp(nameof(Col2Blocked));
    public static readonly BindableProperty Col3BlockedProperty = MakeBlockedProp(nameof(Col3Blocked));
    public static readonly BindableProperty Col4BlockedProperty = MakeBlockedProp(nameof(Col4Blocked));
    public static readonly BindableProperty Col5BlockedProperty = MakeBlockedProp(nameof(Col5Blocked));
    public static readonly BindableProperty Col6BlockedProperty = MakeBlockedProp(nameof(Col6Blocked));

    public bool Col0Blocked { get => (bool)GetValue(Col0BlockedProperty); set => SetValue(Col0BlockedProperty, value); }
    public bool Col1Blocked { get => (bool)GetValue(Col1BlockedProperty); set => SetValue(Col1BlockedProperty, value); }
    public bool Col2Blocked { get => (bool)GetValue(Col2BlockedProperty); set => SetValue(Col2BlockedProperty, value); }
    public bool Col3Blocked { get => (bool)GetValue(Col3BlockedProperty); set => SetValue(Col3BlockedProperty, value); }
    public bool Col4Blocked { get => (bool)GetValue(Col4BlockedProperty); set => SetValue(Col4BlockedProperty, value); }
    public bool Col5Blocked { get => (bool)GetValue(Col5BlockedProperty); set => SetValue(Col5BlockedProperty, value); }
    public bool Col6Blocked { get => (bool)GetValue(Col6BlockedProperty); set => SetValue(Col6BlockedProperty, value); }

    private static readonly BindableProperty[] _blockedProperties =
    {
        Col0BlockedProperty, Col1BlockedProperty, Col2BlockedProperty,
        Col3BlockedProperty, Col4BlockedProperty, Col5BlockedProperty,
        Col6BlockedProperty
    };

    // ── Commandes ────────────────────────────────────────────────────────────

    public static readonly BindableProperty DropCommandProperty =
        BindableProperty.Create(nameof(DropCommand), typeof(ICommand), typeof(GamePage), null);
    public ICommand DropCommand
    {
        get => (ICommand)GetValue(DropCommandProperty);
        private set => SetValue(DropCommandProperty, value);
    }

    public static readonly BindableProperty DismissEventCommandProperty =
        BindableProperty.Create(nameof(DismissEventCommand), typeof(ICommand), typeof(GamePage), null);
    public ICommand DismissEventCommand
    {
        get => (ICommand)GetValue(DismissEventCommandProperty);
        private set => SetValue(DismissEventCommandProperty, value);
    }

    public static readonly BindableProperty DismissGameOverCommandProperty =
        BindableProperty.Create(nameof(DismissGameOverCommand), typeof(ICommand), typeof(GamePage), null);
    public ICommand DismissGameOverCommand
    {
        get => (ICommand)GetValue(DismissGameOverCommandProperty);
        private set => SetValue(DismissGameOverCommandProperty, value);
    }

    // ── Constructeur ─────────────────────────────────────────────────────────

    public GamePage(GameManager gameManager, ISaveManager saveManager)
    {
        InitializeComponent();

        _gameMgr = gameManager;
        _saveManager = saveManager;

        BindingContext = this;

        DropCommand = new Command<string>(OnDrop);
        DismissEventCommand = new Command(OnDismissEvent);
        DismissGameOverCommand = new Command(OnDismissGameOver);

        InitializePreviousColors();
        AbonnerEvenements();
    }

    private void InitializePreviousColors()
    {
        for (int r = 0; r < 6; r++)
            for (int c = 0; c < 7; c++)
                _previousColors[r, c] = "#0D2B6E";
    }

    // ── Abonnements aux événements (vrais événements du backend) ──────────────

    private void AbonnerEvenements()
    {
        _gameMgr.TurnChanged += OnTurnChanged;
        _gameMgr.EventManager.GameEventPlayed += OnGameEventPlayed;
    }

    // ── Handlers ────────────────────────────────────────────────────────────

    private void OnTurnChanged(object? sender, TurnChangedEventArgs e)
    {
        _currentPlayerIsBot = e.CurrentPlayer.IsBot;
        if (e.CurrentPlayer.IsBot)
            _botColor = e.CurrentPlayer.Color;

        CurrentTurnLabel = e.CurrentPlayer.Name.ToUpper();

        // Rafraîchir l'affichage visuel du plateau à chaque changement de tour
        SyncGrille();
        SyncColonnesBloquees();

        // Vérification de fin de partie via le WinManager du moteur de jeu
        VerifierFinDePartie();

        if (!_partieTerminee)
        {
            _ = TriggerBotSiNecessaire();
        }
    }

    private void OnGameEventPlayed(object? sender, GameEventPlayedEventArgs e)
    {
        (string nom, string effet) = GetEventInfo(e.Name);
        EventName = nom;
        EventDescription = e.Player != null
            ? $"{effet}\nAffected: {e.Player.Name}"
            : effet;

        SyncGrille();
        SyncColonnesBloquees();
        IsEventOverlayVisible = true;
    }

    private void VerifierFinDePartie()
    {
        if (_gameMgr.Game == null) return;

        if (_gameMgr.IsGameOver())
        {
            _partieTerminee = true;

            string? winnerName = _gameMgr.WinManager.GetWinnerName(_gameMgr.Game);
            bool isWin = _gameMgr.WinManager.IsWinner(_gameMgr.Game.Grid);

            if (isWin && !string.IsNullOrEmpty(winnerName))
            {
                GameOverMessage = $"{winnerName.ToUpper()} WINS!";
            }
            else
            {
                GameOverMessage = "NO WINNER (DRAW)!";
            }

            IsGameOverVisible = true;
        }
    }

    // ── Synchronisation visuelle & Animation de chute ────────────────────────

    private void SyncGrille()
    {
        if (_gameMgr.Game == null) return;

        var elementsAEnlever = BoardGrid.Children.OfType<Border>().ToList();
        foreach (var item in elementsAEnlever)
        {
            BoardGrid.Children.Remove(item);
        }

        for (int col = 0; col < GameGrid.COLUMNS; col++)
        {
            for (int row = 0; row < GameGrid.ROWS; row++)
            {
                // Correction : Utilisation des tableaux directs .Pawns et .ScarredPawns du backend
                Pawn? pawn = _gameMgr.Game.Grid.Pawns[col, row];
                string couleur;

                if (pawn == null)
                    couleur = _gameMgr.Game.Grid.ScarredPawns[col, row] ? "#660066" : "#0D2B6E";
                else
                    couleur = pawn.Color == ModelColor.RED ? "#CC0000" : "#DDAA00";

                int ligneVisuelle = (GameGrid.ROWS - 1) - row;

                if (_previousColors[ligneVisuelle, col] == "#0D2B6E" && (couleur == "#CC0000" || couleur == "#DDAA00"))
                {
                    AnimerChutePion(ligneVisuelle, col, couleur);
                }
                else if (couleur != "#0D2B6E")
                {
                    CreerPionFixeImmediat(ligneVisuelle, col, couleur);
                }

                _previousColors[ligneVisuelle, col] = couleur;
            }
        }
    }

    private void CreerPionFixeImmediat(int row, int col, string colorHex)
    {
        var staticPawn = GenereVisuelPion(colorHex);
        Microsoft.Maui.Controls.Grid.SetRow(staticPawn, row);
        Microsoft.Maui.Controls.Grid.SetColumn(staticPawn, col);
        BoardGrid.Children.Add(staticPawn);
    }

    private async void AnimerChutePion(int row, int col, string colorHex)
    {
        var fallingPawn = GenereVisuelPion(colorHex);

        Microsoft.Maui.Controls.Grid.SetRow(fallingPawn, 0);
        Microsoft.Maui.Controls.Grid.SetColumn(fallingPawn, col);

        fallingPawn.TranslationY = -400;
        BoardGrid.Children.Add(fallingPawn);

        double distanceParLigne = 50 + BoardGrid.RowSpacing;
        double targetTranslationY = row * distanceParLigne;

        await fallingPawn.TranslateTo(0, targetTranslationY, 400, Easing.BounceOut);

        fallingPawn.TranslationY = 0;
        Microsoft.Maui.Controls.Grid.SetRow(fallingPawn, row);
    }

    private Border GenereVisuelPion(string colorHex)
    {
        return new Border
        {
            WidthRequest = 50,
            HeightRequest = 50,
            BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb(colorHex),
            Stroke = Microsoft.Maui.Graphics.Color.FromArgb("#1E5FCC"),
            StrokeThickness = 2,
            StrokeShape = new RoundRectangle { CornerRadius = 30 },
            InputTransparent = true,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center
        };
    }

    private void SyncColonnesBloquees()
    {
        if (_gameMgr.Game == null) return;

        // Correction : Le moteur vérifie si la colonne est bloquée via IsColumnBlocked(i)
        for (int i = 0; i < GameGrid.COLUMNS; i++)
            _localBlocked[i] = _gameMgr.Game.Grid.IsColumnBlocked(i);

        AppliquerColonnesBloquees();
    }

    private void AppliquerColonnesBloquees()
    {
        for (int i = 0; i < GameGrid.COLUMNS; i++)
            SetValue(_blockedProperties[i], _localBlocked[i]);
    }

    // ── Commandes utilisateur ────────────────────────────────────────────────

    private void OnDrop(string colStr)
    {
        if (_gameMgr.Game == null || _partieTerminee) return;
        if (IsEventOverlayVisible) return;
        if (_currentPlayerIsBot) return;
        if (!int.TryParse(colStr, out int col)) return;

        // Correction : PlayTurn ne prend que l'index de la colonne dans ton GameManager
        _gameMgr.PlayTurn(col);
    }

    private void OnDismissEvent()
    {
        IsEventOverlayVisible = false;
        _ = TriggerBotSiNecessaire();
    }

    private void OnDismissGameOver()
    {
        IsGameOverVisible = false;
    }

    private async Task TriggerBotSiNecessaire()
    {
        if (_gameMgr.Game == null || _partieTerminee) return;
        if (IsEventOverlayVisible) return;
        if (!_currentPlayerIsBot) return;
        if (_botPlaying) return;

        _botPlaying = true;
        try
        {
            await Task.Delay(1500);
            int col = _gameMgr.BotManager.ChooseColumn(_gameMgr.Game.Grid, _botColor);

            if (_localBlocked[col])
            {
                col = -1;
                for (int i = 0; i < GameGrid.COLUMNS; i++)
                {
                    if (!_localBlocked[i]) { col = i; break; }
                }
                if (col == -1) return;
            }

            // Correction : Appel conforme à ton GameManager d'origine
            _gameMgr.PlayTurn(col);
        }
        finally
        {
            _botPlaying = false;
        }
    }

    // ── Quitter et sauvegarder avec ISaveManager injecté ──────────────────────

    private async void OnQuitClicked(object sender, EventArgs e)
    {
        if (_gameMgr.Game == null || _partieTerminee)
        {
            await Shell.Current.GoToAsync("//MainPage");
            return;
        }

        string action = await DisplayActionSheet(
            "Save before quitting?",
            "Cancel",
            null,
            "Slot 1", "Slot 2", "Slot 3", "Slot 4", "Slot 5");

        if (action == "Cancel" || action == null) return;

        int slot = action switch
        {
            "Slot 1" => 0, // Les index commencent généralement à 0 dans ton XmlSaveManager (Slot 1 = index 0)
            "Slot 2" => 1,
            "Slot 3" => 2,
            "Slot 4" => 3,
            "Slot 5" => 4,
            _ => -1
        };

        if (slot == -1) return;

        _saveManager.SaveGame(slot, _gameMgr.Game);
        await Shell.Current.GoToAsync("//MainPage");
    }

    // ── Démarrage de la partie ───────────────────────────────────────────────

    protected override void OnAppearing()
    {
        base.OnAppearing();
        bool isBotMode = Mode == "BvH";
        Player2Label.Text = isBotMode ? "Player 2 (BOT - YELLOW)" : "Player 2 (YELLOW)";
        Player2NameEntry.Text = isBotMode ? "BOT" : "Player 2";
        Player2NameEntry.IsEnabled = !isBotMode;

        // Si une partie est déjà pré-chargée (via le menu charger), on synchronise immédiatement
        if (_gameMgr.Game != null)
        {
            _partieTerminee = _gameMgr.IsGameOver();
            Player1Name = _gameMgr.Game.Players[0].Name.ToUpper();
            Player2Name = _gameMgr.Game.Players[1].Name.ToUpper();
            NameInputOverlay.IsVisible = false;
            SyncGrille();
            SyncColonnesBloquees();
        }
    }

    private void OnStartGameClicked(object sender, EventArgs e)
    {
        string p1 = string.IsNullOrWhiteSpace(Player1NameEntry.Text) ? "Player 1" : Player1NameEntry.Text.Trim();
        string p2 = string.IsNullOrWhiteSpace(Player2NameEntry.Text) ? "Player 2" : Player2NameEntry.Text.Trim();

        _partieTerminee = false;
        _currentPlayerIsBot = false;
        _botPlaying = false;
        IsGameOverVisible = false;
        IsEventOverlayVisible = false;

        InitializePreviousColors();

        var elementsAEnlever = BoardGrid.Children.OfType<Border>().ToList();
        foreach (var item in elementsAEnlever)
        {
            BoardGrid.Children.Remove(item);
        }

        for (int i = 0; i < GameGrid.COLUMNS; i++)
        {
            _localBlocked[i] = false;
            SetValue(_blockedProperties[i], false);
        }

        string[] players = { p1, p2 };
        bool isBot = Mode == "BvH";

        // Alignement exact avec la méthode NewGame(string[] players, bool isBot) de ton GameManager console
        _gameMgr.NewGame(players, isBot);

        Player1Name = p1.ToUpper();
        Player2Name = p2.ToUpper();
        NameInputOverlay.IsVisible = false;
    }

    private async void OnMenuClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }

    // ── Descriptions des événements ──────────────────────────────────────────

    private static (string nom, string effet) GetEventInfo(string eventName) => eventName switch
    {
        nameof(RatPassageEvent) => ("Rat Scurry", "A rat crosses the grid and ejects 1 to 3 random pawns."),
        nameof(SteamLeakEvent) => ("Steam Leak", "3 consecutive columns become inaccessible."),
        nameof(UnstableFloorEvent) => ("Unstable Floor", "A random column shakes: all its pawns move down one space."),
        nameof(StormEvent) => ("Storm", "An entire column is cleared."),
        nameof(TremblingHandEvent) => ("Trembling Hand", "The active player's pawn may fall in an adjacent column."),
        nameof(AdrenalineEvent) => ("Adrenaline", "The player takes two consecutive turns."),
        nameof(PanicEvent) => ("Panic", "The player cannot play in the central column."),
        nameof(FatigueEvent) => ("Fatigue", "The player skips their turn."),
        _ => (eventName, "Unknown effect.")
    };
}