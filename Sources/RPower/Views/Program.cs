using System.Windows.Input;
using GameGrid = RPower.Lib.Model.Grid;
using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;
using Microsoft.Maui.Controls;




// J'ai coder le data biding dans ce  fichier pour éviter de devoir faire du code-behind dans la page XAML
// et pour centraliser toute la logique de synchronisation entre le modèle de jeu et la vue dans un seul endroit
// Ici le data binding sert a synchroniser l'état de la partie (grille, colonnes bloquées, tour actuel, événements déclenchés, etc.)
// avec les éléments visuels de la page de jeu, en utilisant des propriétés bindables et des commandes pour réagir aux interactions de l'utilisateur
// Il fonctionne en écoutant les événements du GameManager
// pour mettre à jour les propriétés bindables en conséquence
// ce qui déclenche automatiquement la mise à jour de la vue grâce au data binding


namespace RPower.ViewModels;

/// <summary>
/// Programe principal de l'application, servant de ViewModel pour la page de jeu
/// Il gère l'état de la partie, les interactions avec le GameManager, et expose des propriétés bindables pour la vue
/// </summary>
public class Program : BindableObject
{
    public static readonly BindableProperty Player1NameProperty = BindableProperty.Create(nameof(Player1Name), typeof(string), typeof(Program), "PLAYER 1"); // Valeurs par défaut pour éviter les bindings cassés avant le début de la partie
    // Propriété bindable pour le nom du joueur 1, utilisée dans la vue pour afficher le nom du joueur
    public string Player1Name
    {
        get => (string)GetValue(Player1NameProperty);
        set => SetValue(Player1NameProperty, value);
    }

    // Propriété bindable pour le nom du joueur 2, utilisée dans la vue pour afficher le nom du joueur
    public static readonly BindableProperty Player2NameProperty = BindableProperty.Create(nameof(Player2Name), typeof(string), typeof(Program), "PLAYER 2");
    public string Player2Name
    {
        get => (string)GetValue(Player2NameProperty);
        set => SetValue(Player2NameProperty, value);
    }

    // Propriété bindable pour le label indiquant le joueur dont c'est le tour, utilisée dans la vue pour afficher le tour actuel
    public static readonly BindableProperty CurrentTurnLabelProperty = BindableProperty.Create(nameof(CurrentTurnLabel), typeof(string), typeof(Program), "");
    public string CurrentTurnLabel
    {
        get => (string)GetValue(CurrentTurnLabelProperty);
        set => SetValue(CurrentTurnLabelProperty, value);
    }

    // Propriété bindable pour le nom de l'événement en cours, utilisée dans la vue pour afficher le nom de l'événement déclenché
    public static readonly BindableProperty EventNameProperty =
        BindableProperty.Create(nameof(EventName), typeof(string), typeof(Program), "");
    public string EventName
    {
        get => (string)GetValue(EventNameProperty);
        set => SetValue(EventNameProperty, value);
    }

    // Propriété bindable pour la description de l'événement en cours, utilisée dans la vue pour afficher les détails de l'événement déclenché
    public static readonly BindableProperty EventDescriptionProperty =
        BindableProperty.Create(nameof(EventDescription), typeof(string), typeof(Program), "");
    public string EventDescription
    {
        get => (string)GetValue(EventDescriptionProperty);
        set => SetValue(EventDescriptionProperty, value);
    }

    // Propriété bindable pour indiquer si l'overlay d'événement est visible, utilisée dans la vue pour afficher ou masquer l'overlay d'événement
    public static readonly BindableProperty IsEventOverlayVisibleProperty =
        BindableProperty.Create(nameof(IsEventOverlayVisible), typeof(bool), typeof(Program), false);
    public bool IsEventOverlayVisible
    {
        get => (bool)GetValue(IsEventOverlayVisibleProperty);
        set => SetValue(IsEventOverlayVisibleProperty, value);
    }

    // Propriété bindable pour indiquer si l'overlay de fin de partie est visible, utilisée dans la vue pour afficher ou masquer l'overlay de fin de partie
    public static readonly BindableProperty IsGameOverVisibleProperty =
        BindableProperty.Create(nameof(IsGameOverVisible), typeof(bool), typeof(Program), false);
    public bool IsGameOverVisible
    {
        get => (bool)GetValue(IsGameOverVisibleProperty);
        set => SetValue(IsGameOverVisibleProperty, value);
    }

    // Propriété bindable pour le message de fin de partie, utilisée dans la vue pour afficher le message indiquant le résultat de la partie (gagnant ou match nul)
    public static readonly BindableProperty GameOverMessageProperty =
        BindableProperty.Create(nameof(GameOverMessage), typeof(string), typeof(Program), "");
    public string GameOverMessage
    {
        get => (string)GetValue(GameOverMessageProperty);
        set => SetValue(GameOverMessageProperty, value);
    }

    // Propriété bindable pour la commande de fermeture de l'overlay de fin de partie, utilisée dans la vue pour lier le bouton de fermeture à cette commande
    public static readonly BindableProperty DismissGameOverCommandProperty = BindableProperty.Create(nameof(DismissGameOverCommand), typeof(ICommand), typeof(Program), null);
    public ICommand DismissGameOverCommand
    {
        get => (ICommand)GetValue(DismissGameOverCommandProperty);
        private set => SetValue(DismissGameOverCommandProperty, value);
    }

    // Méthode utilitaire pour créer les propriétés bindables des colonnes bloquées, afin d'éviter la répétition de code( ancien beug : les propriétés étaient créées avec le même nom, ce qui causait des problèmes de binding)
    private static BindableProperty MakeBlockedProperty(string name) => BindableProperty.Create(name, typeof(bool), typeof(Program), false);

    public static readonly BindableProperty Col0BlockedProperty = MakeBlockedProperty(nameof(Col0Blocked));
    public static readonly BindableProperty Col1BlockedProperty = MakeBlockedProperty(nameof(Col1Blocked));
    public static readonly BindableProperty Col2BlockedProperty = MakeBlockedProperty(nameof(Col2Blocked));
    public static readonly BindableProperty Col3BlockedProperty = MakeBlockedProperty(nameof(Col3Blocked));
    public static readonly BindableProperty Col4BlockedProperty = MakeBlockedProperty(nameof(Col4Blocked));
    public static readonly BindableProperty Col5BlockedProperty = MakeBlockedProperty(nameof(Col5Blocked));
    public static readonly BindableProperty Col6BlockedProperty = MakeBlockedProperty(nameof(Col6Blocked));

    // Propriétés bindables pour indiquer si chaque colonne est bloquée, utilisées dans la vue pour désactiver les boutons de colonne bloquée
    public bool Col0Blocked { get => (bool)GetValue(Col0BlockedProperty); set => SetValue(Col0BlockedProperty, value); }
    public bool Col1Blocked { get => (bool)GetValue(Col1BlockedProperty); set => SetValue(Col1BlockedProperty, value); }
    public bool Col2Blocked { get => (bool)GetValue(Col2BlockedProperty); set => SetValue(Col2BlockedProperty, value); }
    public bool Col3Blocked { get => (bool)GetValue(Col3BlockedProperty); set => SetValue(Col3BlockedProperty, value); }
    public bool Col4Blocked { get => (bool)GetValue(Col4BlockedProperty); set => SetValue(Col4BlockedProperty, value); }
    public bool Col5Blocked { get => (bool)GetValue(Col5BlockedProperty); set => SetValue(Col5BlockedProperty, value); }
    public bool Col6Blocked { get => (bool)GetValue(Col6BlockedProperty); set => SetValue(Col6BlockedProperty, value); }

    // Tableau de propriétés bindables pour les colonnes bloquées, utilisé pour synchroniser l'état des colonnes bloquées depuis le modèle de jeu   
    private static readonly BindableProperty[] _blockedProperties =
    {
        Col0BlockedProperty, Col1BlockedProperty, Col2BlockedProperty,
        Col3BlockedProperty, Col4BlockedProperty, Col5BlockedProperty,
        Col6BlockedProperty
    };

    private static BindableProperty MakeCellProperty(string name) => BindableProperty.Create(name, typeof(string), typeof(Program), "#0D2B6E");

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
    public static readonly BindableProperty Cell56Property = MakeCellProperty(nameof(Cell56));//Toujours le preoblem de nom des cell (jle reglerai plus tard)

    // Propriétés bindables pour la couleur de chaque cellule de la grille, utilisées dans la vue pour afficher les pions et les cases vides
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

    // Tableau de propriétés bindables pour les cellules de la grille, utilisé pour synchroniser l'état de la grille depuis le modèle de jeu
    private static readonly BindableProperty[,] _cellProperties = new BindableProperty[6, 7]
    {
        { Cell00Property, Cell01Property, Cell02Property, Cell03Property, Cell04Property, Cell05Property, Cell06Property },
        { Cell10Property, Cell11Property, Cell12Property, Cell13Property, Cell14Property, Cell15Property, Cell16Property },
        { Cell20Property, Cell21Property, Cell22Property, Cell23Property, Cell24Property, Cell25Property, Cell26Property },
        { Cell30Property, Cell31Property, Cell32Property, Cell33Property, Cell34Property, Cell35Property, Cell36Property },
        { Cell40Property, Cell41Property, Cell42Property, Cell43Property, Cell44Property, Cell45Property, Cell46Property },
        { Cell50Property, Cell51Property, Cell52Property, Cell53Property, Cell54Property, Cell55Property, Cell56Property },
    };
    // Propriétés bindables pour la couleur de chaque cellule de la grille, utilisées dans la vue pour afficher les pions et les cases vides
    public static readonly BindableProperty DropCommandProperty = BindableProperty.Create(nameof(DropCommand), typeof(ICommand), typeof(Program), null);
    public ICommand DropCommand
    {
        get => (ICommand)GetValue(DropCommandProperty);
        private set => SetValue(DropCommandProperty, value);
    }

    public static readonly BindableProperty DismissEventCommandProperty = BindableProperty.Create(nameof(DismissEventCommand), typeof(ICommand), typeof(Program), null);
    public ICommand DismissEventCommand
    {
        get => (ICommand)GetValue(DismissEventCommandProperty);
        private set => SetValue(DismissEventCommandProperty, value);
    }

    // Commandes bindables pour les actions de la vue, utilisées pour lier les interactions de l'utilisateur (comme cliquer sur une colonne ou fermer un overlay) à des méthodes du ViewModel
    private static readonly Random _rng = new Random();
    private readonly GameManager _gameMgr = new GameManager();
    private Game? _currentGame;
    private int _tourIndex = 0;
    private bool _partieTerminee = false;
    private bool _botPlaying = false;
    private Player? _currentPlayer;

    // Constructeur du ViewModel, où sont initialisées les commandes et abonnés aux événements du GameManager pour synchroniser l'état de la partie avec la vue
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

    // Méthode pour initialiser une nouvelle partie, réinitialisant l'état du ViewModel et créant une nouvelle instance de Game avec les joueurs spécifiés
    public void InitGame(string p1Name, string p2Name, bool p2IsBot = false)
    {
        _tourIndex = 0;
        _partieTerminee = false;
        _currentPlayer = null;
        _botPlaying = false;
        IsGameOverVisible = false;

        ResetGrid();
        ResetBlockedColumns();

        var p1 = new Player(p1Name, RPower.Lib.Model.Color.RED, false);
        var p2 = new Player(p2Name, RPower.Lib.Model.Color.YELLOW, p2IsBot);
        _currentGame = new Game(_rng.Next(1000, 9999), p1, p2);
        _currentGame.ResetGrid();
        _gameMgr.StartGame(_currentGame);
    }

    // Méthode pour gérer le drop d'un pion dans une colonne, vérifiant les conditions de jeu avant d'exécuter le coup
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

    // Méthode pour gérer la fermeture de l'overlay d'événement, masquant l'overlay et déclenchant le tour du bot si nécessaire
    private void OnDismissEvent()
    {
        IsEventOverlayVisible = false;
        TriggerBotTurnIfNeeded();
    }

    // Méthode pour gérer la fermeture de l'overlay de fin de partie, masquant l'overlay et permettant de recommencer une nouvelle partie
    private void OnDismissGameOver()
    {
        IsGameOverVisible = false;
    }

    // Méthode pour déclencher le tour du bot si les conditions sont remplies (partie en cours, pas d'overlay visible, joueur actuel est un bot, etc.)
    private void TriggerBotTurnIfNeeded()
    {
        if (_currentGame == null || _partieTerminee) return; // On vérifie d'abord si la partie est terminée pour éviter que le bot joue après la fin de la partie
        if (IsEventOverlayVisible) return;
        if (_currentPlayer == null || !_currentPlayer.IsBot) return;
        if (_botPlaying) return;

        _botPlaying = true;
        try //  On utilise un try pour s'assurer que _botPlaying est remis à false même en cas d'exception, pour éviter de bloquer le bot indéfiniment
        {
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
        finally
        {
            _botPlaying = false;
        }
    }

    // Méthode pour exécuter un coup dans une colonne donnée, en appelant la méthode PlayTurn du GameManager et en gérant les exceptions potentielles
    private void ExecutePlay(int col)
    {
        /// Note : on ne vérifie pas les conditions de jeu ici, elles doivent être vérifiées avant d'appeler cette méthode
        try
        {
            _gameMgr.PlayTurn(_currentGame!, col, _tourIndex);
            _tourIndex++;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ExecutePlay] {ex}");
        }
    }

    // Méthode pour synchroniser l'état de la grille dans le ViewModel avec le modèle de jeu, en mettant à jour les couleurs des cellules en fonction des pions présents et des cases scarifiées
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

    // Méthode pour synchroniser l'état des colonnes bloquées dans le ViewModel avec le modèle de jeu, en mettant à jour les propriétés bindables correspondantes
    private void SyncBlockedColumns()
    {
        if (_currentGame == null) return;
        for (int i = 0; i < GameGrid.COLS; i++)
            SetValue(_blockedProperties[i], _currentGame.IsColumnBlocked(i));
    }

    // Méthode pour réinitialiser la grille dans le ViewModel, en remettant toutes les cellules à la couleur de fond par défaut
    private void ResetGrid()
    {
        for (int r = 0; r < 6; r++)
            for (int c = 0; c < 7; c++)
                SetValue(_cellProperties[r, c], "#0D2B6E");
    }

    // Méthode pour réinitialiser les colonnes bloquées dans le ViewModel, en mettant toutes les propriétés bindables de colonnes bloquées à false
    private void ResetBlockedColumns()
    {
        for (int i = 0; i < GameGrid.COLS; i++)
            SetValue(_blockedProperties[i], false);
    }

    // Méthode utilitaire pour obtenir le nom et la description d'un événement à partir de son nom de classe, utilisée pour afficher les informations de l'événement déclenché dans l'overlay d'événement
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
        _ => (eventName, "Unknown effect.") // Cas par défaut pour éviter les erreurs si un événement n'est pas reconnu (devrait pas arriver normalement mais bon on sait jamais)
    };
}