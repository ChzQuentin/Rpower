using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;
using System.Windows.Input;
using GameGrid = RPower.Lib.Model.Grid;
using ModelColor = RPower.Lib.Model.Color;

namespace RPower.Views;

[QueryProperty(nameof(Mode), "mode")]
public partial class GamePage : ContentPage
{
    public string Mode { get; set; } = "HvH";

    private readonly GameManager _gameMgr = new GameManager();
    private readonly PersistenceManager _persistence = new PersistenceManager();
    private Game? _currentGame;

    private bool _currentPlayerIsBot = false;
    private bool _partieTerminee = false;
    private bool _botPlaying = false;
    private ModelColor _botColor = ModelColor.YELLOW;
    private readonly bool[] _localBlocked = new bool[7];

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

    // ── Cellules de la grille ────────────────────────────────────────────────

    private static BindableProperty MakeCellProp(string name) =>
        BindableProperty.Create(name, typeof(string), typeof(GamePage), "#0D2B6E");

    public static readonly BindableProperty Cell00Property = MakeCellProp(nameof(Cell00));
    public static readonly BindableProperty Cell01Property = MakeCellProp(nameof(Cell01));
    public static readonly BindableProperty Cell02Property = MakeCellProp(nameof(Cell02));
    public static readonly BindableProperty Cell03Property = MakeCellProp(nameof(Cell03));
    public static readonly BindableProperty Cell04Property = MakeCellProp(nameof(Cell04));
    public static readonly BindableProperty Cell05Property = MakeCellProp(nameof(Cell05));
    public static readonly BindableProperty Cell06Property = MakeCellProp(nameof(Cell06));
    public static readonly BindableProperty Cell10Property = MakeCellProp(nameof(Cell10));
    public static readonly BindableProperty Cell11Property = MakeCellProp(nameof(Cell11));
    public static readonly BindableProperty Cell12Property = MakeCellProp(nameof(Cell12));
    public static readonly BindableProperty Cell13Property = MakeCellProp(nameof(Cell13));
    public static readonly BindableProperty Cell14Property = MakeCellProp(nameof(Cell14));
    public static readonly BindableProperty Cell15Property = MakeCellProp(nameof(Cell15));
    public static readonly BindableProperty Cell16Property = MakeCellProp(nameof(Cell16));
    public static readonly BindableProperty Cell20Property = MakeCellProp(nameof(Cell20));
    public static readonly BindableProperty Cell21Property = MakeCellProp(nameof(Cell21));
    public static readonly BindableProperty Cell22Property = MakeCellProp(nameof(Cell22));
    public static readonly BindableProperty Cell23Property = MakeCellProp(nameof(Cell23));
    public static readonly BindableProperty Cell24Property = MakeCellProp(nameof(Cell24));
    public static readonly BindableProperty Cell25Property = MakeCellProp(nameof(Cell25));
    public static readonly BindableProperty Cell26Property = MakeCellProp(nameof(Cell26));
    public static readonly BindableProperty Cell30Property = MakeCellProp(nameof(Cell30));
    public static readonly BindableProperty Cell31Property = MakeCellProp(nameof(Cell31));
    public static readonly BindableProperty Cell32Property = MakeCellProp(nameof(Cell32));
    public static readonly BindableProperty Cell33Property = MakeCellProp(nameof(Cell33));
    public static readonly BindableProperty Cell34Property = MakeCellProp(nameof(Cell34));
    public static readonly BindableProperty Cell35Property = MakeCellProp(nameof(Cell35));
    public static readonly BindableProperty Cell36Property = MakeCellProp(nameof(Cell36));
    public static readonly BindableProperty Cell40Property = MakeCellProp(nameof(Cell40));
    public static readonly BindableProperty Cell41Property = MakeCellProp(nameof(Cell41));
    public static readonly BindableProperty Cell42Property = MakeCellProp(nameof(Cell42));
    public static readonly BindableProperty Cell43Property = MakeCellProp(nameof(Cell43));
    public static readonly BindableProperty Cell44Property = MakeCellProp(nameof(Cell44));
    public static readonly BindableProperty Cell45Property = MakeCellProp(nameof(Cell45));
    public static readonly BindableProperty Cell46Property = MakeCellProp(nameof(Cell46));
    public static readonly BindableProperty Cell50Property = MakeCellProp(nameof(Cell50));
    public static readonly BindableProperty Cell51Property = MakeCellProp(nameof(Cell51));
    public static readonly BindableProperty Cell52Property = MakeCellProp(nameof(Cell52));
    public static readonly BindableProperty Cell53Property = MakeCellProp(nameof(Cell53));
    public static readonly BindableProperty Cell54Property = MakeCellProp(nameof(Cell54));
    public static readonly BindableProperty Cell55Property = MakeCellProp(nameof(Cell55));
    public static readonly BindableProperty Cell56Property = MakeCellProp(nameof(Cell56));

    public string Cell00 { get => (string)GetValue(Cell00Property); set => SetValue(Cell00Property, value); }
    public string Cell01 { get => (string)GetValue(Cell01Property); set => SetValue(Cell01Property, value); }
    public string Cell02 { get => (string)GetValue(Cell02Property); set => SetValue(Cell02Property, value); }
    public string Cell03 { get => (string)GetValue(Cell03Property); set => SetValue(Cell03Property, value); }
    public string Cell04 { get => (string)GetValue(Cell04Property); set => SetValue(Cell04Property, value); }
    public string Cell05 { get => (string)GetValue(Cell05Property); set => SetValue(Cell05Property, value); }
    public string Cell06 { get => (string)GetValue(Cell06Property); set => SetValue(Cell06Property, value); }
    public string Cell10 { get => (string)GetValue(Cell10Property); set => SetValue(Cell10Property, value); }
    public string Cell11 { get => (string)GetValue(Cell11Property); set => SetValue(Cell11Property, value); }
    public string Cell12 { get => (string)GetValue(Cell12Property); set => SetValue(Cell12Property, value); }
    public string Cell13 { get => (string)GetValue(Cell13Property); set => SetValue(Cell13Property, value); }
    public string Cell14 { get => (string)GetValue(Cell14Property); set => SetValue(Cell14Property, value); }
    public string Cell15 { get => (string)GetValue(Cell15Property); set => SetValue(Cell15Property, value); }
    public string Cell16 { get => (string)GetValue(Cell16Property); set => SetValue(Cell16Property, value); }
    public string Cell20 { get => (string)GetValue(Cell20Property); set => SetValue(Cell20Property, value); }
    public string Cell21 { get => (string)GetValue(Cell21Property); set => SetValue(Cell21Property, value); }
    public string Cell22 { get => (string)GetValue(Cell22Property); set => SetValue(Cell22Property, value); }
    public string Cell23 { get => (string)GetValue(Cell23Property); set => SetValue(Cell23Property, value); }
    public string Cell24 { get => (string)GetValue(Cell24Property); set => SetValue(Cell24Property, value); }
    public string Cell25 { get => (string)GetValue(Cell25Property); set => SetValue(Cell25Property, value); }
    public string Cell26 { get => (string)GetValue(Cell26Property); set => SetValue(Cell26Property, value); }
    public string Cell30 { get => (string)GetValue(Cell30Property); set => SetValue(Cell30Property, value); }
    public string Cell31 { get => (string)GetValue(Cell31Property); set => SetValue(Cell31Property, value); }
    public string Cell32 { get => (string)GetValue(Cell32Property); set => SetValue(Cell32Property, value); }
    public string Cell33 { get => (string)GetValue(Cell33Property); set => SetValue(Cell33Property, value); }
    public string Cell34 { get => (string)GetValue(Cell34Property); set => SetValue(Cell34Property, value); }
    public string Cell35 { get => (string)GetValue(Cell35Property); set => SetValue(Cell35Property, value); }
    public string Cell36 { get => (string)GetValue(Cell36Property); set => SetValue(Cell36Property, value); }
    public string Cell40 { get => (string)GetValue(Cell40Property); set => SetValue(Cell40Property, value); }
    public string Cell41 { get => (string)GetValue(Cell41Property); set => SetValue(Cell41Property, value); }
    public string Cell42 { get => (string)GetValue(Cell42Property); set => SetValue(Cell42Property, value); }
    public string Cell43 { get => (string)GetValue(Cell43Property); set => SetValue(Cell43Property, value); }
    public string Cell44 { get => (string)GetValue(Cell44Property); set => SetValue(Cell44Property, value); }
    public string Cell45 { get => (string)GetValue(Cell45Property); set => SetValue(Cell45Property, value); }
    public string Cell46 { get => (string)GetValue(Cell46Property); set => SetValue(Cell46Property, value); }
    public string Cell50 { get => (string)GetValue(Cell50Property); set => SetValue(Cell50Property, value); }
    public string Cell51 { get => (string)GetValue(Cell51Property); set => SetValue(Cell51Property, value); }
    public string Cell52 { get => (string)GetValue(Cell52Property); set => SetValue(Cell52Property, value); }
    public string Cell53 { get => (string)GetValue(Cell53Property); set => SetValue(Cell53Property, value); }
    public string Cell54 { get => (string)GetValue(Cell54Property); set => SetValue(Cell54Property, value); }
    public string Cell55 { get => (string)GetValue(Cell55Property); set => SetValue(Cell55Property, value); }
    public string Cell56 { get => (string)GetValue(Cell56Property); set => SetValue(Cell56Property, value); }

    private static readonly BindableProperty[,] _cellProperties = new BindableProperty[6, 7]
    {
        { Cell00Property, Cell01Property, Cell02Property, Cell03Property, Cell04Property, Cell05Property, Cell06Property },
        { Cell10Property, Cell11Property, Cell12Property, Cell13Property, Cell14Property, Cell15Property, Cell16Property },
        { Cell20Property, Cell21Property, Cell22Property, Cell23Property, Cell24Property, Cell25Property, Cell26Property },
        { Cell30Property, Cell31Property, Cell32Property, Cell33Property, Cell34Property, Cell35Property, Cell36Property },
        { Cell40Property, Cell41Property, Cell42Property, Cell43Property, Cell44Property, Cell45Property, Cell46Property },
        { Cell50Property, Cell51Property, Cell52Property, Cell53Property, Cell54Property, Cell55Property, Cell56Property },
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

    public GamePage()
    {
        InitializeComponent();
        BindingContext = this;

        DropCommand = new Command<string>(OnDrop);
        DismissEventCommand = new Command(OnDismissEvent);
        DismissGameOverCommand = new Command(OnDismissGameOver);

        AbonnerEvenements();
    }

    // ── Abonnements aux événements ───────────────────────────────────────────

    private void AbonnerEvenements()
    {
        _gameMgr.GameStarted += OnGameStarted;
        _gameMgr.TurnChanged += OnTurnChanged;
        _gameMgr.MoveMade += OnMoveMade;
        _gameMgr.GameEnded += OnGameEnded;
        _gameMgr.EventManager.GameEventTriggered += OnGameEventTriggered;
    }

    // ── Handlers ────────────────────────────────────────────────────────────

    private void OnGameStarted(object? sender, GameStartedEventArgs e)
    {
        Player1Name = e.PlayerNames[0].ToUpper();
        Player2Name = e.PlayerNames.Length > 1 ? e.PlayerNames[1].ToUpper() : "PLAYER 2";
    }

    private void OnTurnChanged(object? sender, TurnChangedEventArgs e)
    {
        _currentPlayerIsBot = e.CurrentPlayer.IsBot;
        if (e.CurrentPlayer.IsBot)
            _botColor = e.CurrentPlayer.Color;
        CurrentTurnLabel = e.CurrentPlayer.Name.ToUpper();
        AppliquerColonnesBloquees();
        TriggerBotSiNecessaire();
    }

    private void OnMoveMade(object? sender, MoveMadeEventArgs e)
    {
        SyncGrille();
    }

    private void OnGameEnded(object? sender, GameEndedEventArgs e)
    {
        _partieTerminee = true;
        GameOverMessage = string.IsNullOrEmpty(e.Winner)
            ? "No winner (Draw)!"
            : $"{e.Winner} Wins!";
        SyncGrille();
        IsGameOverVisible = true;
    }

    private void OnGameEventTriggered(object? sender, GameEventTriggeredEventArgs e)
    {
        (string nom, string effet) = GetEventInfo(e.EventName);
        EventName = nom;
        EventDescription = e.Player != null
            ? $"{effet}\nAffected: {e.Player.Name}"
            : effet;
        SyncGrille();
        SyncColonnesBloquees();
        IsEventOverlayVisible = true;
    }

    // ── Synchronisation visuelle ─────────────────────────────────────────────

    private void SyncGrille()
    {
        if (_currentGame == null) return;
        for (int col = 0; col < GameGrid.COLUMNS; col++)
        {
            for (int row = 0; row < GameGrid.ROWS; row++)
            {
                Pawn? pawn = _currentGame.Grid.Get(col, row);
                string couleur;
                if (pawn == null)
                    couleur = _currentGame.Grid.IsScarred(col, row) ? "#660066" : "#0D2B6E";
                else
                    couleur = pawn.Color == ModelColor.RED ? "#CC0000" : "#DDAA00";
                int ligneVisuelle = (GameGrid.ROWS - 1) - row;
                SetValue(_cellProperties[ligneVisuelle, col], couleur);
            }
        }
    }

    private void SyncColonnesBloquees()
    {
        if (_currentGame == null) return;
        for (int i = 0; i < GameGrid.COLUMNS; i++)
            _localBlocked[i] = _currentGame.BlockedColumns.ContainsKey(i);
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
        if (_currentGame == null || _partieTerminee) return;
        if (IsEventOverlayVisible) return;
        if (_currentPlayerIsBot) return;
        if (!int.TryParse(colStr, out int col)) return;
        _gameMgr.PlayTurn(_currentGame, col);
    }

    private void OnDismissEvent()
    {
        IsEventOverlayVisible = false;
        TriggerBotSiNecessaire();
    }

    private void OnDismissGameOver()
    {
        IsGameOverVisible = false;
    }

    private async Task TriggerBotSiNecessaire()
    {
        if (_currentGame == null || _partieTerminee) return;
        if (IsEventOverlayVisible) return;
        if (!_currentPlayerIsBot) return;
        if (_botPlaying) return;

        _botPlaying = true;
        try
        {
            await Task.Delay(1500);
            int col = _gameMgr.BotManager.ChooseColumn(_currentGame.Grid, _botColor);

            if (_localBlocked[col])
            {
                col = -1;
                for (int i = 0; i < GameGrid.COLUMNS; i++)
                {
                    if (!_localBlocked[i]) { col = i; break; }
                }
                if (col == -1) return;
            }
            _gameMgr.PlayTurn(_currentGame, col);
        }
        finally
        {
            _botPlaying = false;
        }
    }

    // ── Quitter et sauvegarder ───────────────────────────────────────────────

    private async void OnQuitClicked(object sender, EventArgs e)
    {
        if (_currentGame == null || _partieTerminee)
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
            "Slot 1" => 1,
            "Slot 2" => 2,
            "Slot 3" => 3,
            "Slot 4" => 4,
            "Slot 5" => 5,
            _ => -1
        };

        if (slot == -1) return;

        _persistence.SaveGame(slot, _currentGame);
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

        for (int r = 0; r < 6; r++)
            for (int c = 0; c < 7; c++)
                SetValue(_cellProperties[r, c], "#0D2B6E");

        for (int i = 0; i < GameGrid.COLUMNS; i++)
        {
            _localBlocked[i] = false;
            SetValue(_blockedProperties[i], false);
        }

        _currentGame = new Game(new[] { p1, p2 }, Mode == "BvH");
        _gameMgr.StartGame(_currentGame);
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
        nameof(InstableFloorEvent) => ("Unstable Floor", "A random column shakes: all its pawns move down one space."),
        nameof(StormEvent) => ("Storm", "An entire column is cleared."),
        nameof(TremblingHandEvent) => ("Trembling Hand", "The active player's pawn may fall in an adjacent column."),
        nameof(AdrenalineEvent) => ("Adrenaline", "The player takes two consecutive turns."),
        nameof(PanicEvent) => ("Panic", "The player cannot play in the central column."),
        nameof(FatigueEvent) => ("Fatigue", "The player skips their turn."),
        _ => (eventName, "Unknown effect.")
    };
}