using RPower.Lib.Events;
using RPower.Lib.Model;
using RPower.Lib.Manager;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager central du jeu, responsable de la logique principale de déroulement d'une partie,
    /// de la gestion des tours, de l'interaction avec les autres managers (WinManager, ReplayManager, GridManager, BotManager, EventManager),
    /// et de la communication avec l'interface utilisateur via des événements. C'est le cœur du moteur de jeu qui orchestre tous les aspects du jeu
    /// pour assurer une expérience fluide et cohérente.
    /// </summary>
    public class GameManager
    {
        public const float EVENT_PROBABILITY = 0.30f;
        public const int SAVE_MAX_SLOTS = 5;

        private static readonly Random random = new Random();

        private readonly WinManager _winManager = new WinManager();
        private readonly ReplayManager _replayManager = new ReplayManager();
        private readonly GridManager _gridManager = new GridManager();
        private readonly BotManager _botManager = new BotManager();
        private readonly EventManager _eventManager = new EventManager();

        private int _columnChoice;

        public event EventHandler<GameStartedEventArgs>? GameStarted;
        public event EventHandler<TurnChangedEventArgs>? TurnChanged;
        public event EventHandler<MoveMadeEventArgs>? MoveMade;
        public event EventHandler<GameEndedEventArgs>? GameEnded;
        public event EventHandler<GameSaveRequestedEventArgs>? GameSaveRequested;
        public event EventHandler<GameLoadRequestedEventArgs>? GameLoadRequested;
        public event EventHandler<GameHistoryRequestedEventArgs>? GameHistoryRequested;
        public event EventHandler<PlayerRankingRequestedEventArgs>? PlayerRankingRequested;
        public event EventHandler<GameReplayRequestedEventArgs>? GameReplayRequested;
        public event EventHandler<SuddenDeathStartedEventArgs>? SuddenDeathStarted;
        public event EventHandler<ShipJudgmentExecutedEventArgs>? ShipJudgmentExecuted;
        public event EventHandler<PartialResetEventArgs>? PartialResetExecuted;

        public Game? CurrentGame { get; private set; }

        public void StartGame(Game game)
        {
            _replayManager.Reset();
            CurrentGame = game;
            GameStarted?.Invoke(this, new GameStartedEventArgs(game.Players[0], game.Players[1]));
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(game.Players[0]));
        }

        public void PlayTurn(Game game, int playerChoiceColumn, int t)
        {
            if (CurrentGame == null)
                throw new InvalidOperationException("No game in progress.");

            Player currentPlayer = game.Players[t % 2];
            game.LastMoveColumn = playerChoiceColumn;

            int column = game.LastMoveColumn;

            if (column < 0 || column >= Grid.COLS)
            {
                game.DecrementBlockedColumns();
                Player nextPlayer = game.Players[(t + 1) % 2];
                game.CurrentPlayerName = nextPlayer.Name;
                TurnChanged?.Invoke(this, new TurnChangedEventArgs(nextPlayer));
                return;
            }

            if (game.IsColumnBlocked(column))
            {
                // La colonne est bloquée par SteamLeak : on passe le tour sans planter
                game.DecrementBlockedColumns();
                Player nextPlayer = game.Players[(t + 1) % 2];
                game.CurrentPlayerName = nextPlayer.Name;
                TurnChanged?.Invoke(this, new TurnChangedEventArgs(nextPlayer));
                return;
            }

            int row = _gridManager.FindFirstEmptyRow(game.Grid, column);
            Pawn pawn = new Pawn(currentPlayer.Color);
            game.Grid.Set(column, row, pawn);

            Move move = new Move(currentPlayer.Name, column, t);
            game.LastMove = move;
            _replayManager.RecordMove(move);
            MoveMade?.Invoke(this, new MoveMadeEventArgs(currentPlayer, column, row));

            if (random.NextDouble() < EVENT_PROBABILITY)
                _eventManager.TryEvent(game, playerChoiceColumn, t);

            Player? winner = _winManager.GetWinner(game);
            if (winner != null)
            {
                GameEnded?.Invoke(this, new GameEndedEventArgs(winner));
                return;
            }

            if (game.Grid.IsGridFull())
            {
                int roll = random.Next(0, 3);
                if (roll == 0)
                {
                    // Mort subite : reset grille, condition victoire passe à 3
                    game.ResetGrid();
                    game.WinningCondition = 3;
                    SuddenDeathStarted?.Invoke(this, new SuddenDeathStartedEventArgs());
                }
                else if (roll == 1)
                {
                    // Jugement du navire : supprime des pions jusqu'à un gagnant
                    var removed = new List<(int, int)>();
                    int maxTries = Grid.COLS * Grid.ROWS * 2;
                    int tries = 0;
                    while (_winManager.GetWinner(game) == null && tries < maxTries)
                    {
                        int col = random.Next(0, Grid.COLS);
                        int r = random.Next(0, Grid.ROWS);
                        if (game.Grid.Get(col, r) != null)
                        {
                            game.Grid.Set(col, r, null);
                            removed.Add((col, r));
                        }
                        tries++;
                    }
                    Player? shipWinner = _winManager.GetWinner(game);
                    ShipJudgmentExecuted?.Invoke(this, new ShipJudgmentExecutedEventArgs(removed));
                    GameEnded?.Invoke(this, new GameEndedEventArgs(shipWinner));
                    return;
                }
                else
                {
                    // Reset partiel : vide la moitié haute (lignes 3 à 5) puis compacte
                    for (int x = 0; x < Grid.COLS; x++)
                        for (int y = Grid.ROWS / 2; y < Grid.ROWS; y++)
                            game.Grid.Set(x, y, null);
                    for (int x = 0; x < Grid.COLS; x++)
                        _gridManager.CompactColumn(game.Grid, x);
                    PartialResetExecuted?.Invoke(this, new PartialResetEventArgs(Grid.ROWS / 2));
                }
            }

            game.DecrementBlockedColumns();
            Player next = game.Players[(t + 1) % 2];
            game.CurrentPlayerName = next.Name;
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(next));
        }

        public bool IsGameOver(Game game)
            => _winManager.GetWinner(game) != null || game.Grid.IsGridFull();

        public bool FindGameSave(Game game)
        {
            GameSaveRequested?.Invoke(this, new GameSaveRequestedEventArgs(game));
            return true;
        }

        public ReplayManager ReplayManager => _replayManager;
        public BotManager BotManager => _botManager;

        public EventManager EventManager => _eventManager;
    }
}