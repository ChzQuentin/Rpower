using RPower.Lib.Events;
using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manages the overall game flow, including starting and ending games, processing player turns, checking for win conditions, and coordinating interactions between different managers (win, replay, grid, bot, event).
    /// Manage le flux global du jeu, y compris le démarrage et la fin des jeux, le traitement des tours des joueurs, la vérification des conditions de victoire et la coordination des interactions entre les différents gestionnaires (victoire, replay, grille, bot, événement).
    /// </summary>
    public class GameManager
    {
        // Probability of a random event occurring after a move is made (30% chance).
        public const float EVENT_PROBABILITY = 0.30f;
        // Random instance for determining if a random event should occur after a move.
        private static readonly Random random = new Random();
        // Managers for handling different aspects of the game.
        private readonly WinManager winManager = new WinManager();
        // Manager for recording and replaying game moves and states.
        private readonly ReplayManager replayManager = new ReplayManager();
        // Manager for handling the game grid and its state.
        private readonly GridManager gridManager = new GridManager();
        // Manager for handling bot decisions and strategies when playing against a bot opponent.
        private readonly BotManager botManager = new BotManager();
        // Manager for handling random game events that can affect the players or the game state.
        private readonly EventManager eventManager = new EventManager();
        // Events for notifying subscribers about game state changes, such as game start, turn changes, moves made, and game end.
        public event EventHandler<GameStartedEventArgs>? GameStarted;
        // Event triggered when the turn changes, providing details about the new current player.
        public event EventHandler<TurnChangedEventArgs>? TurnChanged;
        // Event triggered when a move is made, providing details about the move that was made.
        public event EventHandler<MoveMadeEventArgs>? MoveMade;
        // Event triggered when the game ends, providing details about the winner and loser (if applicable).
        public event EventHandler<GameEndedEventArgs>? GameEnded;

        // Public properties to access the different managers for external use if needed.
        public ReplayManager ReplayManager => replayManager;
        // Public property to access the GridManager for external use if needed.
        public BotManager BotManager => botManager;
        // Public property to access the EventManager for external use if needed.
        public EventManager EventManager => eventManager;
        // Public property to access the WinManager for external use if needed.
        public void StartGame(Game game)
        {
            replayManager.Reset();
            game.Tour = 0;

            GameStarted?.Invoke(this, new GameStartedEventArgs(
                new[] { game.Players[0].Name, game.Players[1].Name },
                game.Players[1].IsBot));

            TurnChanged?.Invoke(this, new TurnChangedEventArgs(game.Players[0]));
        }
        // Overloaded method to start a game by providing player names and whether the second player is a bot. It creates a new Game instance and starts it.
        public void StartGame(string[] playerNames, bool isBot = false)
        {
            Game game = new Game(playerNames, isBot);
            StartGame(game);
        }
        // Method to process a player's turn by placing a pawn in the chosen column, checking for win conditions, handling random events, and updating the game state accordingly.
        public void PlayTurn(Game game, int playerChoiceColumn)
        {
            Player currentPlayer = game.Players[game.Tour % 2];

            // Colonne hors limites ou bloquée : passe le tour
            if (playerChoiceColumn < 0 || playerChoiceColumn >= Grid.COLUMNS
                || game.BlockedColumns.ContainsKey(playerChoiceColumn))
            {
                DecrementBlockedColumns(game);
                game.Tour++;
                Player nextPlayer = game.Players[game.Tour % 2];
                game.CurrentPlayerName = nextPlayer.Name;
                TurnChanged?.Invoke(this, new TurnChangedEventArgs(nextPlayer));
                return;
            }

            if (game.Grid.IsColumnFull(playerChoiceColumn)) return;

            // Placement du pion
            int destinationRow = 0;
            while (destinationRow < Grid.ROWS && game.Grid.Get(playerChoiceColumn, destinationRow) != null)
                destinationRow++;

            game.Grid.Set(playerChoiceColumn, destinationRow, new Pawn(currentPlayer.Color));

            Move move = new Move(currentPlayer.Name, playerChoiceColumn);
            game.LastMoveColumn[game.Tour] = move;
            replayManager.RecordMove(move);

            MoveMade?.Invoke(this, new MoveMadeEventArgs(move));

            // Événement aléatoire
            if (random.NextDouble() < EVENT_PROBABILITY)
                eventManager.TryEvent(game);

            // Vérification victoire
            string winnerName = winManager.GetWinnerName(game);
            if (!string.IsNullOrEmpty(winnerName))
            {
                string loserName = string.Empty;
                foreach (Player p in game.Players)
                    if (p.Name != winnerName) { loserName = p.Name; break; }

                game.WinnerName = winnerName;
                GameEnded?.Invoke(this, new GameEndedEventArgs(winnerName, loserName));
                return;
            }

            // Grille pleine → match nul
            if (game.Grid.IsGridFull())
            {
                GameEnded?.Invoke(this, new GameEndedEventArgs(string.Empty, string.Empty));
                return;
            }

            DecrementBlockedColumns(game);
            game.Tour++;
            Player next = game.Players[game.Tour % 2];
            game.CurrentPlayerName = next.Name;
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(next));
        }
        // Method to check if the game is over by determining if there is a winner or if the grid is full (resulting in a draw).
        public bool IsGameOver(Game game)
        {
            return !string.IsNullOrEmpty(winManager.GetWinnerName(game)) || game.Grid.IsGridFull();
        }
        // Method to end the game, which can include saving the game state if desired. Currently, it simply returns whether the game should be saved.
        public bool EndGame(bool saveGame)
        {
            return saveGame;
        }
        // Helper method to decrement the counters for blocked columns in the game. If a column's counter reaches zero or below, it is removed from the blocked columns.
        private static void DecrementBlockedColumns(Game game)
        {
            List<int> keys = new List<int>(game.BlockedColumns.Keys);
            foreach (int col in keys)// On ne peut pas modifier un dictionnaire pendant l'itération, donc on itère sur une copie des clés
            {
                game.BlockedColumns[col]--;
                if (game.BlockedColumns[col] <= 0)
                    game.BlockedColumns.Remove(col);
            }
        }
    }
}
