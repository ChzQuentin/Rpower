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
        public static readonly Random random = new Random();

        // Managers for handling different aspects of the game.
        public readonly WinManager winManager = new WinManager();

        // Manager for recording and replaying game moves and states.
        public readonly ReplayManager replayManager = new ReplayManager();

        // Manager for handling bot decisions and strategies when playing against a bot opponent.
        public readonly BotManager botManager = new BotManager();

        // Manager for handling random game events that can affect the players or the game state.
        public readonly EventManager eventManager = new EventManager();

        // The main game.
        public Game? Game;

        // Events for notifying subscribers about game state changes, such as game start, turn changes, moves made, and game end.
        public event EventHandler<GameStartedEventArgs>? GameStarted;

        // Event triggered when the turn changes, providing details about the new current player.
        public event EventHandler<TurnChangedEventArgs>? TurnChanged;

        // Event triggered when a move is made, providing details about the move that was made.
        public event EventHandler<MoveMadeEventArgs>? MoveMade;

        // Event triggered when the game ends, providing details about the winner and loser (if applicable).
        public event EventHandler<GameEndedEventArgs>? GameEnded;

        // Event triggered when a game event is played (like a rat passage event).
        public event EventHandler<GameEventPlayedEventArgs>? GameEventPlayed;

        // Public properties to access the different managers for external use if needed.
        public ReplayManager ReplayManager => replayManager;

        // Public property to access the GridManager for external use if needed.
        public BotManager BotManager => botManager;

        // Public property to access the EventManager for external use if needed.
        public EventManager EventManager => eventManager;

        public void StartGame(string[] playerNames, bool isBot)
        {
            Game = new Game(playerNames, isBot);

            replayManager.Reset();
            Game.Tour = 0;

            GameStarted?.Invoke(this, new GameStartedEventArgs(Game));
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(Game.Players[0]));
        }

        public void StartGame()
        {
            if (Game == null) throw new NullReferenceException(nameof(Game));

            replayManager.Reset();
            Game.Tour = 0;

            GameStarted?.Invoke(this, new GameStartedEventArgs(Game));
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(Game.Players[0]));
        }

        // Method to process a player's turn by placing a pawn in the chosen column, checking for win conditions, handling random events, and updating the game state accordingly.
        public void PlayTurn(int playerChoiceColumn)
        {
            if (Game == null) throw new NullReferenceException(nameof(Game));

            Player currentPlayer = Game.Players[Game.Tour % 2];

            // Colonne hors limites ou bloquée : passe le tour
            if (playerChoiceColumn < 0 || playerChoiceColumn >= Grid.COLUMNS
                || Game.BlockedColumns.ContainsKey(playerChoiceColumn))
            {
                DecrementBlockedColumns();
                Game.Tour++;
                Player nextPlayer = Game.Players[Game.Tour % 2];
                Game.CurrentPlayerName = nextPlayer.Name;
                TurnChanged?.Invoke(this, new TurnChangedEventArgs(nextPlayer));
                return;
            }

            if (Game.Grid.IsColumnFull(playerChoiceColumn)) return;

            // Placement du pion
            int destinationRow = 0;
            while (destinationRow < Grid.ROWS && Game.Grid.Pawns[playerChoiceColumn, destinationRow] != null)
                destinationRow++;

            Game.Grid.Pawns[playerChoiceColumn, destinationRow] = new Pawn(currentPlayer.Color);

            Move move = new Move(currentPlayer.Name, playerChoiceColumn);
            Game.Moves[Game.Tour] = move;
            replayManager.RecordMove(move);

            MoveMade?.Invoke(this, new MoveMadeEventArgs(move));

            // Événement aléatoire
            if (random.NextDouble() < EVENT_PROBABILITY)
                eventManager.TryEvent(Game);

            // Vérification victoire
            string winnerName = winManager.GetWinnerName(Game);
            if (!string.IsNullOrEmpty(winnerName))
            {
                string loserName = string.Empty;
                foreach (Player p in Game.Players)
                    if (p.Name != winnerName) { loserName = p.Name; break; }

                Game.WinnerName = winnerName;
                GameEnded?.Invoke(this, new GameEndedEventArgs(winnerName, loserName));
                return;
            }

            DecrementBlockedColumns();
            Game.Tour++;
            Player next = Game.Players[Game.Tour % 2];
            Game.CurrentPlayerName = next.Name;
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(next));
        }

        // Method to check if the game is over by determining if there is a winner or if the grid is full (resulting in a draw).
        public bool IsGameOver()
        {
            if (Game == null) throw new NullReferenceException(nameof(Game));
            return winManager.IsWinner(Game.Grid) || Game.Grid.IsGridFull();
        }

        // Method to end the game, which can include saving the game state if desired. Currently, it simply returns whether the game should be saved.
        public bool EndGame(bool saveGame)
        {
            return saveGame;
        }

        // Helper method to decrement the counters for blocked columns in the game. If a column's counter reaches zero or below, it is removed from the blocked columns.
        private void DecrementBlockedColumns()
        {
            if (Game == null) throw new NullReferenceException(nameof(Game));

            List<int> keys = new List<int>(Game.BlockedColumns.Keys);
            foreach (int col in keys)// On ne peut pas modifier un dictionnaire pendant l'itération, donc on itère sur une copie des clés
            {
                Game.BlockedColumns[col]--;
                if (Game.BlockedColumns[col] <= 0)
                    Game.BlockedColumns.Remove(col);
            }
        }
    }
}
