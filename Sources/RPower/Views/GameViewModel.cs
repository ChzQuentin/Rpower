using System.Windows.Input;
using RPower.Lib.Manager;
using RPower.Lib.Model;
using Microsoft.Maui.Controls;

namespace RPower.ViewModels;

/// Il manque les conditions de victoire/défaite l
/// les écrans de fin de partie, mais le reste est fonctionnel et permet de jouer une partie complète avec tous les événements
/// Manque aussi les binibles pour les scores, mais c'est pas a moi de le faire
public class GameViewModel : BindableObject
{
    //   BindableProperties  

    public static readonly BindableProperty Player1NameProperty =
        BindableProperty.Create(nameof(Player1Name), typeof(string), typeof(GameViewModel), "PLAYER 1");
    public string Player1Name
    {
        get => (string)GetValue(Player1NameProperty);
        set => SetValue(Player1NameProperty, value);
    }

    public static readonly BindableProperty Player2NameProperty =
        BindableProperty.Create(nameof(Player2Name), typeof(string), typeof(GameViewModel), "PLAYER 2");
    public string Player2Name
    {
        get => (string)GetValue(Player2NameProperty);
        set => SetValue(Player2NameProperty, value);
    }



    // Équivalent de "Turn of {e.CurrentPlayer.Name}" dans OnTurnChanged console
    public static readonly BindableProperty CurrentTurnLabelProperty =
        BindableProperty.Create(nameof(CurrentTurnLabel), typeof(string), typeof(GameViewModel), "");
    public string CurrentTurnLabel
    {
        get => (string)GetValue(CurrentTurnLabelProperty);
        set => SetValue(CurrentTurnLabelProperty, value);
    }

    public static readonly BindableProperty EventNameProperty =
        BindableProperty.Create(nameof(EventName), typeof(string), typeof(GameViewModel), "");
    public string EventName
    {
        get => (string)GetValue(EventNameProperty);
        set => SetValue(EventNameProperty, value);
    }

    public static readonly BindableProperty EventDescriptionProperty =
        BindableProperty.Create(nameof(EventDescription), typeof(string), typeof(GameViewModel), "");
    public string EventDescription
    {
        get => (string)GetValue(EventDescriptionProperty);
        set => SetValue(EventDescriptionProperty, value);
    }


    // Overlay event : bloque le jeu (équivalent du Console.ReadLine dans OnGameEventTriggered)
    public static readonly BindableProperty IsEventOverlayVisibleProperty =
        BindableProperty.Create(nameof(IsEventOverlayVisible), typeof(bool), typeof(GameViewModel), false);
    public bool IsEventOverlayVisible
    {
        get => (bool)GetValue(IsEventOverlayVisibleProperty);
        set => SetValue(IsEventOverlayVisibleProperty, value);
    }


    public static readonly BindableProperty DismissEventCommandProperty =
        BindableProperty.Create(nameof(DismissEventCommand), typeof(ICommand), typeof(GameViewModel), null);
    public ICommand DismissEventCommand
    {
        get => (ICommand)GetValue(DismissEventCommandProperty);
        private set => SetValue(DismissEventCommandProperty, value);
    }

    //   Grille 6×7      

    private static BindableProperty MakeCellProperty(string name) =>
        BindableProperty.Create(name, typeof(string), typeof(GameViewModel), "#0D2B6E");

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

    private static readonly BindableProperty[,] _cellProperties = new BindableProperty[6, 7]
    {
        { Cell00Property, Cell01Property, Cell02Property, Cell03Property, Cell04Property, Cell05Property, Cell06Property },
        { Cell10Property, Cell11Property, Cell12Property, Cell13Property, Cell14Property, Cell15Property, Cell16Property },
        { Cell20Property, Cell21Property, Cell22Property, Cell23Property, Cell24Property, Cell25Property, Cell26Property },
        { Cell30Property, Cell31Property, Cell32Property, Cell33Property, Cell34Property, Cell35Property, Cell36Property },
        { Cell40Property, Cell41Property, Cell42Property, Cell43Property, Cell44Property, Cell45Property, Cell46Property },
        { Cell50Property, Cell51Property, Cell52Property, Cell53Property, Cell54Property, Cell55Property, Cell56Property },
    };

    //   DropCommand      

    public static readonly BindableProperty DropCommandProperty =
        BindableProperty.Create(nameof(DropCommand), typeof(ICommand), typeof(GameViewModel), null);
    public ICommand DropCommand
    {
        get => (ICommand)GetValue(DropCommandProperty);
        private set => SetValue(DropCommandProperty, value);
    }

    //   Logique        

    private static readonly Random _rng = new Random();
    private readonly GameManager _gameMgr = new GameManager();
    private Game? _currentGame;
    private int _tourIndex = 0;

    public GameViewModel()
    {
        DropCommand = new Command<string>(OnDrop);
        DismissEventCommand = new Command(() => IsEventOverlayVisible = false);

        // Équivalent de OnTurnChanged console :
        // Console.Clear() + AfficherGrille() + "Turn of {name}" → CurrentTurnLabel
        _gameMgr.TurnChanged += (s, e) =>
        {
            CurrentTurnLabel = e.CurrentPlayer.Name.ToUpper();
        };

        // Équivalent de OnMoveMade console :
        // Console.Clear() + AfficherGrille() → SyncGridFromModel()
        _gameMgr.MoveMade += (s, e) =>
        {
            SyncGridFromModel();
        };

        // Équivalent de OnGameEventTriggered console :
        // affiche image + texte + bloque le jeu jusqu'au clic OK (comme Console.ReadLine)
        _gameMgr.EventManager.GameEventTriggered += (s, e) =>
        {
            (string nom, string effet) = GetEventInfo(e.EventName);
            string joueur = e.Player != null ? $" ({e.Player.Name})" : "";
            EventName = nom;
            EventDescription = effet;
            SyncGridFromModel();
            IsEventOverlayVisible = true;
        };

        // Grille modifiée sans MoveMade (resets, ship judgment)
        _gameMgr.SuddenDeathStarted += (s, e) => SyncGridFromModel();
        _gameMgr.PartialResetExecuted += (s, e) => SyncGridFromModel();
        _gameMgr.ShipJudgmentExecuted += (s, e) => SyncGridFromModel();
    }

    public void InitGame(string p1Name, string p2Name, bool p2IsBot = false)
    {
        Player1Name = p1Name.ToUpper();
        Player2Name = p2Name.ToUpper();
        _tourIndex = 0;

        ResetGrid();

        var p1 = new Player(p1Name, RPower.Lib.Model.Color.RED, false);
        var p2 = new Player(p2Name, RPower.Lib.Model.Color.YELLOW, p2IsBot);
        _currentGame = new Game(_rng.Next(1000, 9999), p1, p2);

        // Identique à Program.cs : ResetGrid() puis StartGame()
        _currentGame.ResetGrid();
        _gameMgr.StartGame(_currentGame);
    }

    // Équivalent de ChoisirColonne console :
    // vérifie IsColumnBlocked + IsColumnFull avant de jouer
    private void OnDrop(string colStr)
    {
        if (_currentGame == null) return;
        if (IsEventOverlayVisible) return;
        if (!int.TryParse(colStr, out int col)) return;

        // Colonne bloquée (SteamLeakEvent) → interdit comme dans la console
        if (_currentGame.IsColumnBlocked(col)) return;

        // Colonne pleine → interdit comme dans la console
        if (_currentGame.Grid.IsColumnFull(col)) return;



        try
        {
            _gameMgr.PlayTurn(_currentGame, col, _tourIndex);
            _tourIndex++;
        }
        catch { }
    }

    // Repris tel quel de GetEventInfo dans Program.cs
    private static (string nom, string effet) GetEventInfo(string eventName) => eventName switch
    {
        "RatPassageEvent" => ("Rat Scurry", "A rat crosses the grid and ejects 1 to 3 random pawns."),
        "SteamLeakEvent" => ("Steam Leak", "3 consecutive columns become inaccessible."),
        "InstableFloorEvent" => ("Unstable Floor", "A random column shakes: all its pawns move down one space (the bottom one is ejected)."),
        "StormEvent" => ("Storm", "An entire column is cleared."),
        "TremblingHandEvent" => ("Trembling Hand", "The active player might drop their pawn in a column adjacent to the intended one."),
        "AdrenalineEvent" => ("Adrenaline", "The player takes two consecutive turns."),
        "PanicEvent" => ("Panic", "The player cannot play in the central columns."),
        "FatigueEvent" => ("Fatigue", "The player skips their turn."),
        _ => (eventName, "Unknown effect.")
    };

    // Équivalent de AfficherGrille console :
    // lit chaque cellule de game.Grid et met à jour les BindableProperties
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
                    color = "#0D2B6E";
                else
                    color = pawn.Color == RPower.Lib.Model.Color.RED ? "#CC0000" : "#DDAA00";
                // row lib 0 = bas visuel (xamlRow 5), row lib 5 = haut visuel (xamlRow 0)
                SetValue(_cellProperties[5 - row, col], color);
            }
        }
    }


    private void ResetGrid()
    {
        for (int r = 0; r < 6; r++)
            for (int c = 0; c < 7; c++)
                SetValue(_cellProperties[r, c], "#0D2B6E");
    }
}