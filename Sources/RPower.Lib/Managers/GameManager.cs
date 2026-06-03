using RPower.Lib.EventArgs;
using RPower.Lib.Models;

namespace RPower.Lib.Managers
{
    /// <summary>
    /// Manages the overall game flow, including starting and ending games, processing player turns, checking for win conditions, and coordinating interactions between different managers (win, replay, grid, bot, event).
    /// </summary>
    public class GameManager
    {
        /// <summary>
        /// Probability of a random event occurring after a move is made (30% chance).
        /// </summary>
        public const float EVENT_PROBABILITY = 0.30f;

        /// <summary>
        /// Managers for handling different aspects of the game.
        /// </summary>
        public readonly IWinManager WinManager = new WinManager();

        /// <summary>
        /// Manager for handling bot decisions and strategies when playing against a bot opponent.
        /// </summary>
        public readonly IBotManager BotManager = new BotManager();

        /// <summary>
        /// Manager for handling random game events that can affect the players or the game state.
        /// </summary>
        public readonly IEventManager EventManager = new EventManager();

        /// <summary>
        /// The main game.
        /// </summary>
        public Game? Game;

        /// <summary>
        /// Events for notifying subscribers about game state changes, such as game start, turn changes, moves made, and game end.
        /// </summary>
        public event EventHandler<GameStartedEventArgs>? GameStarted;

        /// <summary>
        /// Event triggered when the turn changes, providing details about the new current player.
        /// </summary>
        public event EventHandler<TurnChangedEventArgs>? TurnChanged;

        /// <summary>
        /// Event triggered when a move is made, providing details about the move that was made.
        /// </summary>
        public event EventHandler<MoveMadeEventArgs>? MoveMade;

        public void StartGame(string[] playerNames, bool isBot)
        {
            Game = new Game(playerNames, isBot);

            GameStarted?.Invoke(this, new GameStartedEventArgs(Game));
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(Game.Players[0]));
        }

        public void StartGame()
        {
            if (Game == null) throw new NullReferenceException(nameof(Game));

            GameStarted?.Invoke(this, new GameStartedEventArgs(Game));
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(Game.Players[0]));
        }

        /// <summary>
        /// Method to process a player's turn by placing a pawn in the chosen column, checking for win conditions, handling random events, and updating the game state accordingly.
        /// </summary>
        /// <param name="playerChoiceColumn"></param>
        /// <exception cref="NullReferenceException"></exception>
        public void PlayTurn(int playerChoiceColumn)
        {
            if (Game == null) throw new NullReferenceException(nameof(Game));

            Player currentPlayer = (Game.Players[0].Name == Game.CurrentPlayerName) ? Game.Players[0] : Game.Players[1];

            // Pawn placement
            int destinationRow = 0;
            while(destinationRow < Grid.ROWS && Game.Grid.Pawns[playerChoiceColumn, destinationRow] != null) destinationRow++;

            Game.Grid.Pawns[playerChoiceColumn, destinationRow] = new Pawn(currentPlayer.Color);

            Move move = new Move(currentPlayer.Name, playerChoiceColumn);
            Game.Moves[Game.Turn] = move;

            MoveMade?.Invoke(this, new MoveMadeEventArgs(move));

            // If win, we exit
            if (IsGameOver()) return;

            // Événement aléatoire
            if (Random.Shared.NextDouble() < EVENT_PROBABILITY) EventManager.TryEvent(Game);

            Game.Turn++;
            Player next = Game.Players[Game.Turn % 2];
            Game.CurrentPlayerName = next.Name;
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(next));
        }

        /// <summary>
        /// Method to check if the game is over by determining if there is a winner or if the grid is full (resulting in a draw).
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NullReferenceException"></exception>
        public bool IsGameOver()
        {
            if (Game == null) throw new NullReferenceException(nameof(Game));
            return WinManager.IsWinner(Game.Grid) || Game.Grid.IsGridFull();
        }
    }
}