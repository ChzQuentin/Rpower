using RPower.Lib.Events;
using RPower.Lib.Model;
using RPower.Lib.Manager;

namespace RPower.Lib.Manager
{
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
            int column = playerChoiceColumn;

            if (random.NextDouble() < EVENT_PROBABILITY)
                _eventManager.TryEvent(game, column, t);

            int row = _gridManager.FindFirstEmptyRow(game.Grid, column);
            Pawn pawn = new Pawn(currentPlayer.Color);
            game.Grid.Set(column, row, pawn);

            Move move = new Move(currentPlayer.Name, t, column);
            _replayManager.RecordMove(move);
            MoveMade?.Invoke(this, new MoveMadeEventArgs(currentPlayer, column, row));

            Player? winner = _winManager.GetWinner(game);
            if (winner != null)
            {
                GameEnded?.Invoke(this, new GameEndedEventArgs(winner));
                return;
            }

            if (game.Grid.IsGridFull())
            {
                GameEnded?.Invoke(this, new GameEndedEventArgs(null));
                return;
            }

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
    }
}