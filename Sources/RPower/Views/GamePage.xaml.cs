using Microsoft.Maui.Controls.Shapes;
using RPower.Lib.EventArgs;
using RPower.Lib.Managers;
using RPower.Lib.Models;
using RPower.Lib.Persistence;
using System.Security.Cryptography;
using System.Windows.Input;
using GameGrid = RPower.Lib.Models.Grid;
using ModelColor = RPower.Lib.Models.Color;

namespace RPower.Views;

[QueryProperty(nameof(Mode), "mode")]
public partial class GamePage : ContentPage
{
    // --- AJOUT DE LA PROPRIÉTÉ MANQUANTE POUR CORRIGER LES ERREURS ---
    public static readonly BindableProperty TagProperty =
        BindableProperty.CreateAttached("Tag", typeof(string), typeof(GamePage), string.Empty);
    // ------------------------------------------------------------------

    public string Mode { get; set; } = "HvH";

    private readonly GameManager gameManager = App.Current.GameManager;
    private readonly ISaveManager saveManager = App.Current.SaveManager;
    private readonly IScoreManager scoreManager = App.Current.ScoreManager;

    private bool currentPlayerIsBot = false;
    private bool partieTerminee = false;
    private bool botPlaying = false;
    private ModelColor botColor = ModelColor.YELLOW;
    private bool isColorblind = false;

    private bool _isProcessingDrop = false;

    private readonly string[,] previousColors = new string[6, 7];
    private string[,]? snapshotAvantEvent = null;
    private string _dernierEvent = "";

    // --- VARIABLES AUDIO PRÉCHARGÉES ---
    private Plugin.Maui.Audio.IAudioPlayer? _pawnPlayer;
    private Plugin.Maui.Audio.IAudioPlayer? _victoirePlayer;
    // -----------------------------------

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

    public static readonly BindableProperty GameOverSubtitleProperty =
        BindableProperty.Create(nameof(GameOverSubtitle), typeof(string), typeof(GamePage), "");
    public string GameOverSubtitle
    {
        get => (string)GetValue(GameOverSubtitleProperty);
        set => SetValue(GameOverSubtitleProperty, value);
    }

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

    public GamePage()
    {
        InitializeComponent();
        BindingContext = this;

        DropCommand = new Command<string>(OnDrop);
        DismissEventCommand = new Command(OnDismissEvent);
        DismissGameOverCommand = new Command(OnDismissGameOver);

        InitializePreviousColors();
        SubscribeEvents();
        BuildEmptyBoard();
    }

    private void InitializePreviousColors()
    {
        for (int r = 0; r < 6; r++)
            for (int c = 0; c < 7; c++)
                previousColors[r, c] = "empty";
    }

    private void BuildEmptyBoard()
    {
        BoardGrid.Children.Clear();

        for (int row = 0; row < 6; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                var container = new Microsoft.Maui.Controls.Grid
                {
                    WidthRequest = 50,
                    HeightRequest = 50,
                    InputTransparent = true,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                };

                var cell = new Border
                {
                    BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#0D2B6E"),
                    StrokeThickness = 0,
                    StrokeShape = new RoundRectangle { CornerRadius = 30 },
                    InputTransparent = true,
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Fill
                };
                cell.SetValue(TagProperty, "cell");

                var emojiLabel = new Label
                {
                    Text = "",
                    FontSize = 20,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    InputTransparent = true,
                    IsVisible = false
                };
                emojiLabel.SetValue(TagProperty, "emoji");

                container.Add(cell);
                container.Add(emojiLabel);

                Microsoft.Maui.Controls.Grid.SetRow(container, row);
                Microsoft.Maui.Controls.Grid.SetColumn(container, col);
                BoardGrid.Children.Add(container);
            }
        }
    }

    private Microsoft.Maui.Controls.Grid? GetContainer(int row, int col)
        => BoardGrid.Children
            .OfType<Microsoft.Maui.Controls.Grid>()
            .FirstOrDefault(g =>
                Microsoft.Maui.Controls.Grid.GetRow(g) == row &&
                Microsoft.Maui.Controls.Grid.GetColumn(g) == col);

    private Border? GetCellBorder(Microsoft.Maui.Controls.Grid container)
        => container.Children.OfType<Border>()
            .FirstOrDefault(b => (string?)b.GetValue(TagProperty) == "cell");

    private Label? GetEmojiLabel(Microsoft.Maui.Controls.Grid container)
        => container.Children.OfType<Label>()
            .FirstOrDefault(l => (string?)l.GetValue(TagProperty) == "emoji");

    private void SetEmoji(int visualRow, int col, string emoji)
    {
        var container = GetContainer(visualRow, col);
        if (container == null) return;
        var label = GetEmojiLabel(container);
        if (label == null) return;
        label.Text = emoji;
        label.IsVisible = true;
    }

    private void ClearEmoji(int visualRow, int col)
    {
        var container = GetContainer(visualRow, col);
        if (container == null) return;
        var label = GetEmojiLabel(container);
        if (label == null) return;
        label.Text = "";
        label.IsVisible = false;
    }

    private void SyncEmojis()
    {
        if (gameManager.Game == null) return;

        for (int col = 0; col < GameGrid.COLUMNS; col++)
        {
            bool isBlocked = false;
            try { isBlocked = gameManager.Game.Grid.IsColumnBlocked(col); } catch { }

            for (int row = 0; row < GameGrid.ROWS; row++)
            {
                int lv = (GameGrid.ROWS - 1) - row;

                if (isBlocked)
                {
                    Pawn? pawn = null;
                    try { pawn = gameManager.Game.Grid.Pawns[col, row]; } catch { }
                    if (pawn == null)
                        SetEmoji(lv, col, "🚫");
                }
                else
                {
                    var container = GetContainer(lv, col);
                    if (container == null) continue;
                    var label = GetEmojiLabel(container);
                    if (label != null && label.Text == "🚫")
                    {
                        label.Text = "";
                        label.IsVisible = false;
                    }
                }
            }
        }
    }

    private void AppliquerEmojiEvent(string eventName)
    {
        if (gameManager.Game == null || snapshotAvantEvent == null) return;

        string emoji = eventName switch
        {
            nameof(StormEvent) => "🌪️",
            nameof(RatPassageEvent) => "🐀",
            nameof(UnstableFloorEvent) => "⚠️",
            _ => ""
        };

        if (string.IsNullOrEmpty(emoji)) return;

        for (int col = 0; col < GameGrid.COLUMNS; col++)
        {
            for (int visualRow = 0; visualRow < GameGrid.ROWS; visualRow++)
            {
                string avant = snapshotAvantEvent[visualRow, col];
                string apres = previousColors[visualRow, col];

                bool etaitPion = avant == "red" || avant == "yellow";
                bool estVideMaintenant = apres == "empty" || apres == "scarred";

                if (etaitPion && estVideMaintenant)
                    SetEmoji(visualRow, col, emoji);
            }
        }
    }

    private void SubscribeEvents()
    {
        gameManager.TurnChanged += OnTurnChanged;
        gameManager.EventManager.GameEventPlayed += OnGameEventPlayed;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        gameManager.TurnChanged -= OnTurnChanged;
        gameManager.EventManager.GameEventPlayed -= OnGameEventPlayed;
    }

    private void OnTurnChanged(object? sender, TurnChangedEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            currentPlayerIsBot = e.CurrentPlayer.IsBot;
            if (e.CurrentPlayer.IsBot)
                botColor = e.CurrentPlayer.Color;

            CurrentTurnLabel = $"► {e.CurrentPlayer.Name.ToUpper()}";

            SyncGrille();
            SyncEmojis();
            HighlightActivePlayer(e.CurrentPlayer.Color);
            VerifierFinDePartie();

            if (!partieTerminee)
                _ = TriggerBotSiNecessaire();
        });
    }

    private void OnGameEventPlayed(object? sender, GameEventPlayedEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            (string nom, string effet) = GetEventInfo(e.Name);
            EventName = nom;
            EventDescription = e.Player != null
                ? $"{effet}\nAffected: {e.Player.Name}"
                : effet;

            snapshotAvantEvent = (string[,])previousColors.Clone();
            _dernierEvent = e.Name;

            SyncGrille();
            AppliquerEmojiEvent(e.Name);
            SyncEmojis();

            snapshotAvantEvent = null;
            IsEventOverlayVisible = true;
        });
    }

    private void HighlightActivePlayer(ModelColor color)
    {
        bool p1Active = color == ModelColor.RED;
        Player1Card.Stroke = p1Active
            ? Microsoft.Maui.Graphics.Color.FromArgb("#CC0000")
            : Microsoft.Maui.Graphics.Color.FromArgb("#4A3C2A");
        Player2Card.Stroke = !p1Active
            ? Microsoft.Maui.Graphics.Color.FromArgb("#DDAA00")
            : Microsoft.Maui.Graphics.Color.FromArgb("#4A3C2A");
        Player1Card.StrokeThickness = p1Active ? 4 : 3;
        Player2Card.StrokeThickness = !p1Active ? 4 : 3;
    }

    private void VerifierFinDePartie()
    {
        if (gameManager.Game == null) return;

        try
        {
            if (!gameManager.IsGameOver()) return;

            partieTerminee = true;

            string? winnerName = null;
            bool isWin = false;

            try
            {
                winnerName = gameManager.WinManager.GetWinnerName(gameManager.Game);
                isWin = gameManager.WinManager.IsWinner(gameManager.Game.Grid);
            }
            catch { }

            if (isWin && !string.IsNullOrEmpty(winnerName))
            {
                PlaySound("victoire.mp3"); // --- APPEL AUDIO VICTOIRE ---

                string loserName = gameManager.Game.Players
                    .FirstOrDefault(p => p.Name != winnerName)?.Name ?? "";

                try { scoreManager.AddResult(winnerName, loserName, isDraw: false); } catch { }

                GameOverMessage = winnerName.ToUpper();
                GameOverSubtitle = "YOU WIN!";
            }
            else
            {
                string p1 = gameManager.Game.Players[0].Name;
                string p2 = gameManager.Game.Players[1].Name;

                try { scoreManager.AddResult(p1, p2, isDraw: true); } catch { }

                GameOverMessage = "DRAW!";
                GameOverSubtitle = "";
            }

            MainThread.BeginInvokeOnMainThread(() => { IsGameOverVisible = true; });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Anti-Crash] Erreur VerifierFinDePartie : {ex.Message}");
        }
    }

    private void SyncGrille()
    {
        if (gameManager.Game == null) return;

        for (int col = 0; col < GameGrid.COLUMNS; col++)
        {
            for (int row = 0; row < GameGrid.ROWS; row++)
            {
                Pawn? pawn = null;
                bool isScarred = false;

                try
                {
                    pawn = gameManager.Game.Grid.Pawns[col, row];
                    isScarred = gameManager.Game.Grid.ScarredPawns[col, row];
                }
                catch { continue; }

                string couleur;
                if (pawn == null)
                    couleur = isScarred ? "scarred" : "empty";
                else
                    couleur = pawn.Color == ModelColor.RED ? "red" : "yellow";

                int lv = (GameGrid.ROWS - 1) - row;

                if (previousColors[lv, col] == couleur) continue;

                previousColors[lv, col] = couleur;
                UpdateCell(lv, col, couleur);
            }
        }
    }

    private void UpdateCell(int visualRow, int col, string couleur)
    {
        var container = GetContainer(visualRow, col);
        if (container == null) return;
        var cell = GetCellBorder(container);
        if (cell == null) return;

        string hexColor = couleur switch
        {
            "red" => isColorblind ? "#E69F00" : "#CC0000",
            "yellow" => isColorblind ? "#56B4E9" : "#DDAA00",
            "scarred" => "#660066",
            _ => "#0D2B6E"
        };

        if (couleur == "red" || couleur == "yellow")
        {
            ClearEmoji(visualRow, col);
            AnimerChutePion(cell, visualRow, col, hexColor);
        }
        else
        {
            cell.BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb(hexColor);
        }
    }

    private async void AnimerChutePion(Border cell, int targetRow, int col, string colorHex)
    {
        cell.BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb(colorHex);
        cell.TranslationY = -(targetRow * 55);
        await cell.TranslateToAsync(0, 0, 400, Easing.BounceOut);
    }

    private async void OnDrop(string colStr)
    {
        if (_isProcessingDrop) return;
        if (gameManager.Game == null || partieTerminee) return;
        if (IsEventOverlayVisible) return;
        if (currentPlayerIsBot) return;
        if (!int.TryParse(colStr, out int col)) return;
        if (gameManager.Game.Grid.IsColumnBlocked(col)) return;

        _isProcessingDrop = true;
        try
        {
            PlaySound("pawn.mp3"); // --- APPEL AUDIO PION (JOUEUR) ---

            await Task.Run(() => gameManager.PlayTurn(col));

            if (gameManager.Game != null && gameManager.IsGameOver())
                partieTerminee = true;

            await Task.Delay(400);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Anti-Crash] Erreur PlayTurn Joueur : {ex.Message}");
            SyncGrille();
        }
        finally
        {
            _isProcessingDrop = false;
        }
    }

    private void OnDismissEvent()
    {
        IsEventOverlayVisible = false;
        _ = TriggerBotSiNecessaire();
    }

    private async void OnDismissGameOver()
    {
        IsGameOverVisible = false;
        gameManager.ResetGame();
        await Shell.Current.GoToAsync("///MainPage");
    }

    private async Task TriggerBotSiNecessaire()
    {
        if (gameManager.Game == null || partieTerminee) return;
        if (IsEventOverlayVisible) return;
        if (!currentPlayerIsBot) return;
        if (botPlaying) return;

        botPlaying = true;
        try
        {
            await Task.Delay(1200);
            if (gameManager.Game == null || partieTerminee) return;

            int col = -1;
            try
            {
                col = gameManager.BotManager.ChooseColumn(gameManager.Game.Grid, botColor);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Anti-Crash] L'I.A. a planté au calcul : {ex.Message}");
                for (int i = 0; i < GameGrid.COLUMNS; i++)
                    if (!gameManager.Game.Grid.IsColumnBlocked(i)) { col = i; break; }
            }

            if (col != -1)
            {
                if (gameManager.Game.Grid.IsColumnBlocked(col))
                {
                    col = -1;
                    for (int i = 0; i < GameGrid.COLUMNS; i++)
                        if (!gameManager.Game.Grid.IsColumnBlocked(i)) { col = i; break; }
                }

                if (col != -1)
                {
                    try
                    {
                        PlaySound("pawn.mp3"); // --- APPEL AUDIO PION (BOT) ---

                        await Task.Run(() => gameManager.PlayTurn(col));
                        if (gameManager.Game != null && gameManager.IsGameOver())
                            partieTerminee = true;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[Anti-Crash] Erreur PlayTurn I.A. : {ex.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Anti-Crash] Erreur générale Bot : {ex.Message}");
        }
        finally
        {
            botPlaying = false;
        }
    }

    private async void OnQuitClicked(object? sender, EventArgs e)
    {
        if (gameManager.Game == null || partieTerminee)
        {
            await Shell.Current.GoToAsync("///MainPage");
            return;
        }

        string? action = await DisplayActionSheetAsync(
            "Save before quitting?", "Cancel", null,
            "Slot 1", "Slot 2", "Slot 3", "Slot 4", "Slot 5");

        if (action == null || action == "Cancel") return;

        int slot = action switch
        {
            "Slot 1" => 0,
            "Slot 2" => 1,
            "Slot 3" => 2,
            "Slot 4" => 3,
            "Slot 5" => 4,
            _ => -1
        };

        if (slot == -1) return;

        try { saveManager.SaveGame(slot, gameManager.Game); } catch { }
        await Shell.Current.GoToAsync("///MainPage");
    }

    protected override async void OnAppearing() // MODIFIÉ ICI POUR ASYNC
    {
        base.OnAppearing();

        gameManager.TurnChanged -= OnTurnChanged;
        gameManager.EventManager.GameEventPlayed -= OnGameEventPlayed;
        gameManager.TurnChanged += OnTurnChanged;
        gameManager.EventManager.GameEventPlayed += OnGameEventPlayed;

        bool isBotMode = Mode == "BvH";
        Player2Label.Text = isBotMode ? "Player 2 (BOT - YELLOW)" : "Player 2 (YELLOW)";
        Player2NameEntry.Text = isBotMode ? "BOT" : "Player 2";
        Player2NameEntry.IsEnabled = !isBotMode;

        if (gameManager.Game != null)
        {
            try
            {
                partieTerminee = gameManager.IsGameOver();
                Player1Name = gameManager.Game.Players[0].Name.ToUpper();
                Player2Name = gameManager.Game.Players[1].Name.ToUpper();
            }
            catch { }
            NameInputOverlay.IsVisible = false;
            InitializePreviousColors();
            BuildEmptyBoard();
            SyncGrilleComplete();
            SyncEmojis();
        }

        await InitAudio(); // --- APPEL DU CHARGEMENT AUDIO ---
    }

    private void SyncGrilleComplete()
    {
        if (gameManager.Game == null) return;

        for (int col = 0; col < GameGrid.COLUMNS; col++)
        {
            for (int row = 0; row < GameGrid.ROWS; row++)
            {
                Pawn? pawn = null;
                bool isScarred = false;
                try
                {
                    pawn = gameManager.Game.Grid.Pawns[col, row];
                    isScarred = gameManager.Game.Grid.ScarredPawns[col, row];
                }
                catch { continue; }

                string couleur = pawn == null
                    ? (isScarred ? "scarred" : "empty")
                    : (pawn.Color == ModelColor.RED ? "red" : "yellow");

                int lv = (GameGrid.ROWS - 1) - row;
                previousColors[lv, col] = couleur;

                string hexColor = couleur switch
                {
                    "red" => isColorblind ? "#E69F00" : "#CC0000",
                    "yellow" => isColorblind ? "#56B4E9" : "#DDAA00",
                    "scarred" => "#660066",
                    _ => "#0D2B6E"
                };

                var container = GetContainer(lv, col);
                if (container == null) continue;
                var cell = GetCellBorder(container);
                if (cell != null)
                    cell.BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb(hexColor);
            }
        }
    }

    private void OnStartGameClicked(object? sender, EventArgs e)
    {
        string p1 = string.IsNullOrWhiteSpace(Player1NameEntry.Text) ? "Player 1" : Player1NameEntry.Text.Trim();
        string p2 = string.IsNullOrWhiteSpace(Player2NameEntry.Text) ? "Player 2" : Player2NameEntry.Text.Trim();

        partieTerminee = false;
        currentPlayerIsBot = false;
        botPlaying = false;
        IsGameOverVisible = false;
        IsEventOverlayVisible = false;
        CurrentTurnLabel = "";

        InitializePreviousColors();
        BuildEmptyBoard();

        try { gameManager.NewGame([p1, p2], Mode == "BvH"); } catch { }

        Player1Name = p1.ToUpper();
        Player2Name = p2.ToUpper();
        NameInputOverlay.IsVisible = false;
    }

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

    // --- NOUVELLES MÉTHODES AUDIO SÉCURISÉES ---
    private async Task InitAudio()
    {
        try
        {
            var pawnStream = await FileSystem.OpenAppPackageFileAsync("pawn.mp3");
            _pawnPlayer = Plugin.Maui.Audio.AudioManager.Current.CreatePlayer(pawnStream);

            var victoireStream = await FileSystem.OpenAppPackageFileAsync("victoire.mp3");
            _victoirePlayer = Plugin.Maui.Audio.AudioManager.Current.CreatePlayer(victoireStream);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Audio Init Error] Impossible de charger les sons : {ex.Message}");
        }
    }

    private void PlaySound(string fileName)
    {
        try
        {
            if (fileName == "pawn.mp3" && _pawnPlayer != null)
            {
                _pawnPlayer.Seek(0);
                _pawnPlayer.Play();
            }
            else if (fileName == "victoire.mp3" && _victoirePlayer != null)
            {
                _victoirePlayer.Seek(0);
                _victoirePlayer.Play();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Audio Play Error] : {ex.Message}");
        }
    }
}
