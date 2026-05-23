using System.Windows.Input;
using GameGrid = RPower.Lib.Model.Grid;
using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;
using Microsoft.Maui.Controls;

namespace RPower.ViewModels;

/// <summary>
/// ViewModel principal du jeu RPower pour MAUI. Orchestre la logique de jeu en s'abonnant
/// aux événements du GameManager et en exposant les propriétés bindables à la vue.
/// </summary>
public class Program : BindableObject
{
    /// <summary>Nom du joueur 1 affiché dans l'interface.</summary>
    public static readonly BindableProperty Player1NameProperty =
        BindableProperty.Create(nameof(Player1Name), typeof(string), typeof(Program), "PLAYER 1");
    public string Player1Name
    {
        get => (string)GetValue(Player1NameProperty);
        set => SetValue(Player1NameProperty, value);
    }

    /// <summary>Nom du joueur 2 affiché dans l'interface.</summary>
    public static readonly BindableProperty Player2NameProperty =
        BindableProperty.Create(nameof(Player2Name), typeof(string), typeof(Program), "PLAYER 2");
    public string Player2Name
    {
        get => (string)GetValue(Player2NameProperty);
        set => SetValue(Player2NameProperty, value);
    }

    /// <summary>Nom du joueur dont c'est le tour, mis à jour à chaque TurnChanged.</summary>
    public static readonly BindableProperty CurrentTurnLabelProperty =
        BindableProperty.Create(nameof(CurrentTurnLabel), typeof(string), typeof(Program), "");
    public string CurrentTurnLabel
    {
        get => (string)GetValue(CurrentTurnLabelProperty);
        set => SetValue(CurrentTurnLabelProperty, value);
    }

    /// <summary>Nom lisible de l'événement aléatoire en cours, affiché dans l'overlay.</summary>
    public static readonly BindableProperty EventNameProperty =
        BindableProperty.Create(nameof(EventName), typeof(string), typeof(Program), "");
    public string EventName
    {
        get => (string)GetValue(EventNameProperty);
        set => SetValue(EventNameProperty, value);
    }

    /// <summary>Description de l'effet de l'événement aléatoire, affiché dans l'overlay.</summary>
    public static readonly BindableProperty EventDescriptionProperty =
        BindableProperty.Create(nameof(EventDescription), typeof(string), typeof(Program), "");
    public string EventDescription
    {
        get => (string)GetValue(EventDescriptionProperty);
        set => SetValue(EventDescriptionProperty, value);
    }

    /// <summary>
    /// Indique si l'overlay d'événement est visible. Bloque les interactions de jeu
    /// tant que le joueur n'a pas confirmé (équivalent du Console.ReadLine dans OnGameEventTriggered).
    /// </summary>
    public static readonly BindableProperty IsEventOverlayVisibleProperty =
        BindableProperty.Create(nameof(IsEventOverlayVisible), typeof(bool), typeof(Program), false);
    public bool IsEventOverlayVisible
    {
        get => (bool)GetValue(IsEventOverlayVisibleProperty);
        set => SetValue(IsEventOverlayVisibleProperty, value);
    }

    /// <summary>Indique si l'écran de fin de partie est visible.</summary>
    public static readonly BindableProperty IsGameOverVisibleProperty =
        BindableProperty.Create(nameof(IsGameOverVisible), typeof(bool), typeof(Program), false);
    public bool IsGameOverVisible
    {
        get => (bool)GetValue(IsGameOverVisibleProperty);
        set => SetValue(IsGameOverVisibleProperty, value);
    }

    /// <summary>Message de fin de partie : nom du gagnant ou annonce de match nul.</summary>
    public static readonly BindableProperty GameOverMessageProperty =
        BindableProperty.Create(nameof(GameOverMessage), typeof(string), typeof(Program), "");
    public string GameOverMessage
    {
        get => (string)GetValue(GameOverMessageProperty);
        set => SetValue(GameOverMessageProperty, value);
    }

    /// <summary>Commande permettant de fermer l'écran de fin de partie.</summary>
    public static readonly BindableProperty DismissGameOverCommandProperty =
        BindableProperty.Create(nameof(DismissGameOverCommand), typeof(ICommand), typeof(Program), null);
    public ICommand DismissGameOverCommand
    {
        get => (ICommand)GetValue(DismissGameOverCommandProperty);
        private set => SetValue(DismissGameOverCommandProperty, value);
    }

    /// <summary>Crée une BindableProperty booléenne pour l'état bloqué d'une colonne.</summary>
    private static BindableProperty MakeBlockedProperty(string name) =>
        BindableProperty.Create(name, typeof(bool), typeof(Program), false);

    /// <summary>Indique si la colonne 0 est bloquée par un événement SteamLeak.</summary>
    public static readonly BindableProperty Col0BlockedProperty = MakeBlockedProperty(nameof(Col0Blocked));
    /// <summary>Indique si la colonne 1 est bloquée par un événement SteamLeak.</summary>
    public static readonly BindableProperty Col1BlockedProperty = MakeBlockedProperty(nameof(Col1Blocked));
    /// <summary>Indique si la colonne 2 est bloquée par un événement SteamLeak.</summary>
    public static readonly BindableProperty Col2BlockedProperty = MakeBlockedProperty(nameof(Col2Blocked));
    /// <summary>Indique si la colonne 3 est bloquée par un événement SteamLeak.</summary>
    public static readonly BindableProperty Col3BlockedProperty = MakeBlockedProperty(nameof(Col3Blocked));
    /// <summary>Indique si la colonne 4 est bloquée par un événement SteamLeak.</summary>
    public static readonly BindableProperty Col4BlockedProperty = MakeBlockedProperty(nameof(Col4Blocked));
    /// <summary>Indique si la colonne 5 est bloquée par un événement SteamLeak.</summary>
    public static readonly BindableProperty Col5BlockedProperty = MakeBlockedProperty(nameof(Col5Blocked));
    /// <summary>Indique si la colonne 6 est bloquée par un événement SteamLeak.</summary>
    public static readonly BindableProperty Col6BlockedProperty = MakeBlockedProperty(nameof(Col6Blocked));

    public bool Col0Blocked { get => (bool)GetValue(Col0BlockedProperty); set => SetValue(Col0BlockedProperty, value); }
    public bool Col1Blocked { get => (bool)GetValue(Col1BlockedProperty); set => SetValue(Col1BlockedProperty, value); }
    public bool Col2Blocked { get => (bool)GetValue(Col2BlockedProperty); set => SetValue(Col2BlockedProperty, value); }
    public bool Col3Blocked { get => (bool)GetValue(Col3BlockedProperty); set => SetValue(Col3BlockedProperty, value); }
    public bool Col4Blocked { get => (bool)GetValue(Col4BlockedProperty); set => SetValue(Col4BlockedProperty, value); }
    public bool Col5Blocked { get => (bool)GetValue(Col5BlockedProperty); set => SetValue(Col5BlockedProperty, value); }
    public bool Col6Blocked { get => (bool)GetValue(Col6BlockedProperty); set => SetValue(Col6BlockedProperty, value); }

    /// <summary>Tableau indexé des propriétés de colonnes bloquées, utilisé pour les mises à jour en boucle.</summary>
    private static readonly BindableProperty[] _blockedProperties =
    {
        Col0BlockedProperty, Col1BlockedProperty, Col2BlockedProperty,
        Col3BlockedProperty, Col4BlockedProperty, Col5BlockedProperty,
        Col6BlockedProperty
    };

    /// <summary>Crée une BindableProperty string pour la couleur d'une cellule de la grille.</summary>
    private static BindableProperty MakeCellProperty(string name) =>
        BindableProperty.Create(name, typeof(string), typeof(Program), "#0D2B6E");

    public static readonly BindableProperty Cell00Property = MakeCellProperty(nameof(Cell00));
    public static readonly BindableProperty Cell01Property = MakeCellProperty(nameof(Cell01));
    public static readonly BindableProperty Cell02Property = MakeCellProperty(nameof(Cell02));
    public static readonly BindableProperty Cell03Property = MakeCellProperty(nameof(Cell03));
    public static readonly BindableProperty Cell04Property = MakeCellProperty(nameof(Cell04));
    public static readonly BindableProperty Cell05Property = MakeCellProperty(nameof(Cell05));
    public static readonly BindableProperty Cell06Property = MakeCellProperty(nameof(Cell06));
    public static readonly BindableProperty Cell10Property = MakeCellProperty(nameof(Cell10));
    public static readonly BindableProperty Cell11Property = MakeCellProperty(nameof(Cell11));
    public static readonly BindableProperty Cell12Property = MakeCellProperty(nameof(Cell12));
    public static readonly BindableProperty Cell13Property = MakeCellProperty(nameof(Cell13));
    public static readonly BindableProperty Cell14Property = MakeCellProperty(nameof(Cell14));
    public static readonly BindableProperty Cell15Property = MakeCellProperty(nameof(Cell15));
    public static readonly BindableProperty Cell16Property = MakeCellProperty(nameof(Cell16));
    public static readonly BindableProperty Cell20Property = MakeCellProperty(nameof(Cell20));
    public static readonly BindableProperty Cell21Property = MakeCellProperty(nameof(Cell21));
    public static readonly BindableProperty Cell22Property = MakeCellProperty(nameof(Cell22));
    public static readonly BindableProperty Cell23Property = MakeCellProperty(nameof(Cell23));
    public static readonly BindableProperty Cell24Property = MakeCellProperty(nameof(Cell24));
    public static readonly BindableProperty Cell25Property = MakeCellProperty(nameof(Cell25));
    public static readonly BindableProperty Cell26Property = MakeCellProperty(nameof(Cell26));
    public static readonly BindableProperty Cell30Property = MakeCellProperty(nameof(Cell30));
    public static readonly BindableProperty Cell31Property = MakeCellProperty(nameof(Cell31));
    public static readonly BindableProperty Cell32Property = MakeCellProperty(nameof(Cell32));
    public static readonly BindableProperty Cell33Property = MakeCellProperty(nameof(Cell33));
    public static readonly BindableProperty Cell34Property = MakeCellProperty(nameof(Cell34));
    public static readonly BindableProperty Cell35Property = MakeCellProperty(nameof(Cell35));
    public static readonly BindableProperty Cell36Property = MakeCellProperty(nameof(Cell36));
    public static readonly BindableProperty Cell40Property = MakeCellProperty(nameof(Cell40));
    public static readonly BindableProperty Cell41Property = MakeCellProperty(nameof(Cell41));
    public static readonly BindableProperty Cell42Property = MakeCellProperty(nameof(Cell42));
    public static readonly BindableProperty Cell43Property = MakeCellProperty(nameof(Cell43));
    public static readonly BindableProperty Cell44Property = MakeCellProperty(nameof(Cell44));
    public static readonly BindableProperty Cell45Property = MakeCellProperty(nameof(Cell45));
    public static readonly BindableProperty Cell46Property = MakeCellProperty(nameof(Cell46));
    public static readonly BindableProperty Cell50Property = MakeCellProperty(nameof(Cell50));
    public static readonly BindableProperty Cell51Property = MakeCellProperty(nameof(Cell51));
    public static readonly BindableProperty Cell52Property = MakeCellProperty(nameof(Cell52));
    public static readonly BindableProperty Cell53Property = MakeCellProperty(nameof(Cell53));
    public static readonly BindableProperty Cell54Property = MakeCellProperty(nameof(Cell54));
    public static readonly BindableProperty Cell55Property = MakeCellProperty(nameof(Cell55));
    public static readonly BindableProperty Cell56Property = MakeCellProperty(nameof(Cell56));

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

    /// <summary>
    /// Tableau 2D des propriétés de cellules indexé [ligne XAML, colonne].
    /// La ligne XAML 0 correspond à la rangée du haut visuellement (row lib 5).
    /// </summary>
    private static readonly BindableProperty[,] _cellProperties = new BindableProperty[6, 7]
    {
        { Cell00Property, Cell01Property, Cell02Property, Cell03Property, Cell04Property, Cell05Property, Cell06Property },
        { Cell10Property, Cell11Property, Cell12Property, Cell13Property, Cell14Property, Cell15Property, Cell16Property },
        { Cell20Property, Cell21Property, Cell22Property, Cell23Property, Cell24Property, Cell25Property, Cell26Property },
        { Cell30Property, Cell31Property, Cell32Property, Cell33Property, Cell34Property, Cell35Property, Cell36Property },
        { Cell40Property, Cell41Property, Cell42Property, Cell43Property, Cell44Property, Cell45Property, Cell46Property },
        { Cell50Property, Cell51Property, Cell52Property, Cell53Property, Cell54Property, Cell55Property, Cell56Property },
    };

    /// <summary>Commande déclenchée par la vue lorsqu'un joueur humain clique sur une colonne.</summary>
    public static readonly BindableProperty DropCommandProperty =
        BindableProperty.Create(nameof(DropCommand), typeof(ICommand), typeof(Program), null);
    public ICommand DropCommand
    {
        get => (ICommand)GetValue(DropCommandProperty);
        private set => SetValue(DropCommandProperty, value);
    }

    /// <summary>Commande permettant de fermer l'overlay d'événement et de reprendre le jeu.</summary>
    public static readonly BindableProperty DismissEventCommandProperty =
        BindableProperty.Create(nameof(DismissEventCommand), typeof(ICommand), typeof(Program), null);
    public ICommand DismissEventCommand
    {
        get => (ICommand)GetValue(DismissEventCommandProperty);
        private set => SetValue(DismissEventCommandProperty, value);
    }

    private static readonly Random _rng = new Random();
    private readonly GameManager _gameMgr = new GameManager();
    private Game? _currentGame;
    private int _tourIndex = 0;
    private bool _partieTerminee = false;

    /// <summary>
    /// Joueur courant tel que déterminé par le dernier TurnChanged du GameManager.
    /// Source de vérité pour savoir qui doit jouer — remplace _tourIndex % 2
    /// afin de gérer correctement les événements qui modifient le flux de tours
    /// (Fatigue saute un tour, Adrenaline rejoue, TremblingHand dévie la colonne).
    /// </summary>
    private Player? _currentPlayer;

    /// <summary>
    /// Initialise les commandes et s'abonne à tous les événements du GameManager.
    /// Équivalent des abonnements dans Main() de la console.
    /// </summary>
    public Program()
    {
        DropCommand = new Command<string>(OnDrop);
        DismissEventCommand = new Command(OnDismissEvent);
        DismissGameOverCommand = new Command(OnDismissGameOver);

        _gameMgr.GameStarted += (s, e) =>
        {
            Player1Name = e.Player1.Name.ToUpper();
            Player2Name = e.Player2.Name.ToUpper();
        };

        _gameMgr.TurnChanged += (s, e) =>
        {
            _currentPlayer = e.CurrentPlayer;
            CurrentTurnLabel = e.CurrentPlayer.Name.ToUpper();
            SyncBlockedColumns();
            TriggerBotTurnIfNeeded();
        };

        _gameMgr.MoveMade += (s, e) =>
        {
            SyncGridFromModel();
        };

        _gameMgr.GameEnded += (s, e) =>
        {
            _partieTerminee = true;
            GameOverMessage = e.IsDraw ? "No winner (Draw)!" : $"{e.Winner!.Name} Wins!";
            SyncGridFromModel();
            IsGameOverVisible = true;
        };

        _gameMgr.EventManager.GameEventTriggered += (s, e) =>
        {
            (string nom, string effet) = GetEventInfo(e.EventName);
            EventName = nom;
            EventDescription = e.Player != null
                ? $"{effet}\nAffected: {e.Player.Name}"
                : effet;
            SyncGridFromModel();
            SyncBlockedColumns();
            IsEventOverlayVisible = true;
        };

        _gameMgr.SuddenDeathStarted += (s, e) => SyncGridFromModel();
        _gameMgr.PartialResetExecuted += (s, e) => SyncGridFromModel();
        _gameMgr.ShipJudgmentExecuted += (s, e) => SyncGridFromModel();
    }

    /// <summary>
    /// Initialise et démarre une nouvelle partie avec les noms et le mode fournis.
    /// Réinitialise l'état interne, la grille et les colonnes bloquées avant d'appeler StartGame.
    /// </summary>
    /// <param name="p1Name">Nom du joueur 1.</param>
    /// <param name="p2Name">Nom du joueur 2 ou du bot.</param>
    /// <param name="p2IsBot">Vrai si le joueur 2 est contrôlé par le BotManager.</param>
    public void InitGame(string p1Name, string p2Name, bool p2IsBot = false)
    {
        _tourIndex = 0;
        _partieTerminee = false;
        _currentPlayer = null;
        IsGameOverVisible = false;

        ResetGrid();
        ResetBlockedColumns();

        var p1 = new Player(p1Name, RPower.Lib.Model.Color.RED, false);
        var p2 = new Player(p2Name, RPower.Lib.Model.Color.YELLOW, p2IsBot);
        _currentGame = new Game(_rng.Next(1000, 9999), p1, p2);
        _currentGame.ResetGrid();
        _gameMgr.StartGame(_currentGame);
    }

    /// <summary>
    /// Gère le clic d'un joueur humain sur une colonne. Ignore les appels si la partie est
    /// terminée, si un overlay est visible, si le joueur courant est un bot, ou si la colonne
    /// est bloquée ou pleine. Équivalent de ChoisirColonne dans la console.
    /// </summary>
    /// <param name="colStr">Index de colonne en base 0 sous forme de chaîne, transmis par la commande XAML.</param>
    private void OnDrop(string colStr)
    {
        if (_currentGame == null || _partieTerminee) return;
        if (IsEventOverlayVisible) return;
        if (!int.TryParse(colStr, out int col)) return;
        if (_currentPlayer == null || _currentPlayer.IsBot) return;
        if (_currentGame.IsColumnBlocked(col)) return;
        if (_currentGame.Grid.IsColumnFull(col)) return;

        ExecutePlay(col);
    }

    /// <summary>
    /// Ferme l'overlay d'événement et déclenche le tour du bot si c'est son tour.
    /// Équivalent du Console.ReadLine de OnGameEventTriggered dans la console.
    /// </summary>
    private void OnDismissEvent()
    {
        IsEventOverlayVisible = false;
        TriggerBotTurnIfNeeded();
    }

    /// <summary>Ferme l'écran de fin de partie.</summary>
    private void OnDismissGameOver()
    {
        IsGameOverVisible = false;
    }

    /// <summary>
    /// Déclenche automatiquement le coup du bot si le joueur courant (selon _currentPlayer,
    /// source de vérité issue de TurnChanged) est un bot et que le jeu n'est pas bloqué.
    /// Équivalent de ChoisirColonnePourBot dans la console.
    /// </summary>
    private void TriggerBotTurnIfNeeded()
    {
        if (_currentGame == null || _partieTerminee) return;
        if (IsEventOverlayVisible) return;
        if (_currentPlayer == null || !_currentPlayer.IsBot) return;

        int col = _gameMgr.BotManager.ChooseColumn(_currentGame.Grid, _currentPlayer.Color);

        if (_currentGame.IsColumnBlocked(col))
        {
            for (int i = 0; i < GameGrid.COLS; i++)
            {
                if (!_currentGame.IsColumnBlocked(i) && !_currentGame.Grid.IsColumnFull(i))
                {
                    col = i;
                    break;
                }
            }
        }

        ExecutePlay(col);
    }

    /// <summary>
    /// Appelle PlayTurn sur le GameManager et incrémente le compteur de tours.
    /// _tourIndex sert uniquement d'identifiant de tour pour l'historique/replay —
    /// il ne détermine plus qui joue (rôle délégué à _currentPlayer).
    /// </summary>
    /// <param name="col">Index de colonne en base 0 où jouer le pion.</param>
    private void ExecutePlay(int col)
    {
        try
        {
            _gameMgr.PlayTurn(_currentGame!, col, _tourIndex);
            _tourIndex++;
        }
        catch { }
    }

    /// <summary>
    /// Synchronise les couleurs de toutes les cellules bindables depuis l'état du modèle.
    /// Équivalent de AfficherGrille dans la console. Gère les cases vides, scarred et les pions
    /// rouges et jaunes. La ligne lib 0 (bas physique) correspond à la ligne XAML 5 (bas visuel).
    /// </summary>
    private void SyncGridFromModel()
    {
        if (_currentGame == null) return;
        for (int col = 0; col < 7; col++)
        {
            for (int row = 0; row < 6; row++)
            {
                Pawn? pawn = _currentGame.Grid.Get(col, row);
                string color;
                if (pawn == null)
                    color = _currentGame.Grid.IsScarred(col, row) ? "#660066" : "#0D2B6E";
                else
                    color = pawn.Color == RPower.Lib.Model.Color.RED ? "#CC0000" : "#DDAA00";
                SetValue(_cellProperties[5 - row, col], color);
            }
        }
    }

    /// <summary>
    /// Met à jour les 7 propriétés booléennes de colonnes bloquées depuis l'état du modèle.
    /// Appelée à chaque TurnChanged et GameEventTriggered.
    /// </summary>
    private void SyncBlockedColumns()
    {
        if (_currentGame == null) return;
        for (int i = 0; i < GameGrid.COLS; i++)
            SetValue(_blockedProperties[i], _currentGame.IsColumnBlocked(i));
    }

    /// <summary>Remet toutes les cellules de la grille à la couleur vide par défaut.</summary>
    private void ResetGrid()
    {
        for (int r = 0; r < 6; r++)
            for (int c = 0; c < 7; c++)
                SetValue(_cellProperties[r, c], "#0D2B6E");
    }

    /// <summary>Remet toutes les colonnes à l'état non bloqué.</summary>
    private void ResetBlockedColumns()
    {
        for (int i = 0; i < GameGrid.COLS; i++)
            SetValue(_blockedProperties[i], false);
    }

    /// <summary>
    /// Retourne le nom lisible et la description de l'effet associés à un nom d'événement.
    /// Utilise nameof pour garantir la cohérence avec les types d'événements du domaine.
    /// </summary>
    /// <param name="eventName">Nom du type d'événement, généralement obtenu via nameof.</param>
    /// <returns>Tuple (nom lisible, description de l'effet). Retourne le nom brut si inconnu.</returns>
    private static (string nom, string effet) GetEventInfo(string eventName) => eventName switch
    {
        nameof(RatPassageEvent) => ("Rat Scurry", "A rat crosses the grid and ejects 1 to 3 random pawns."),
        nameof(SteamLeakEvent) => ("Steam Leak", "3 consecutive columns become inaccessible."),
        nameof(InstableFloorEvent) => ("Unstable Floor", "A random column shakes: all its pawns move down one space (the bottom one is ejected)."),
        nameof(StormEvent) => ("Storm", "An entire column is cleared."),
        nameof(TremblingHandEvent) => ("Trembling Hand", "The active player might drop their pawn in a column adjacent to the intended one."),
        nameof(AdrenalineEvent) => ("Adrenaline", "The player takes two consecutive turns."),
        nameof(PanicEvent) => ("Panic", "The player cannot play in the central columns."),
        nameof(FatigueEvent) => ("Fatigue", "The player skips their turn."),
        _ => (eventName, "Unknown effect.")
    };
}