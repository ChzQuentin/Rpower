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
        /// Probability of a random event occurring after a move is made (20% chance).
        /// </summary>
        private static readonly double EVENT_PROBABILITY = 0.2;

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
        /// The real main game, contains all the game data.
        /// </summary>
        private Game? game;

        /// <summary>
        /// The public main game.
        /// </summary>
        public Game? Game
        {
            get { return game; }

            set { if(value != null) game = value; }
        }

        /// <summary>
        /// List of possible environmental events that can occur in the game.
        /// </summary>
        private static readonly GameEvent[] environmentalEvents =
        [
            new StormEvent(),
            new SteamLeakEvent(),
            new UnstableFloorEvent(),
            new RatPassageEvent()
        ];

        /// <summary>
        /// List of possible player events that can affect the current player in the game.
        /// </summary>
        private static readonly GameEvent[] playerEvents =
        [
            new PanicEvent(),
            new AdrenalineEvent(),
            new TremblingHandEvent(),
            new FatigueEvent()
        ];

        /// <summary>
        /// Event triggered when the turn changes, providing details about the new current player.
        /// </summary>
        public event EventHandler<TurnChangedEventArgs>? TurnChanged;

        public void StartGame(Game newGame)
        {
           game = newGame;
        }

        public void NewGame(string[] playerNames, bool isBot)
        {
            game = new Game(playerNames, isBot);
        }

        /// <summary>
        /// Method to process a player's turn by placing a pawn in the chosen column, checking for win conditions, handling random events, and updating the game state accordingly.
        /// </summary>
        /// <param name="playerChoiceColumn"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public void PlayTurn(int playerChoiceColumn)
        {
            ArgumentNullException.ThrowIfNull(Game);

            Player currentPlayer = (Game.Players[0].Name == Game.CurrentPlayerName) ? Game.Players[0] : Game.Players[1];

            // Pawn placement
            int destinationRow = 0;
            while (destinationRow < Grid.ROWS && Game.Grid.Pawns[playerChoiceColumn, destinationRow] != null) destinationRow++;

            Game.Grid.Pawns[playerChoiceColumn, destinationRow] = new Pawn(currentPlayer.Color);

            Game.Turn++;
            Move move = new Move(currentPlayer.Name, playerChoiceColumn);
            Game.AddMove(move);

            // If win, we exit
            if (IsGameOver()) return;

            // Événement aléatoire
            if (Random.Shared.NextDouble() < EVENT_PROBABILITY) EventManager.LaunchEvent(Game, environmentalEvents, playerEvents);

            Player next = Game.Players[Game.Turn % 2];
            Game.CurrentPlayerName = next.Name;
            TurnChanged?.Invoke(this, new TurnChangedEventArgs(next));
        }

        /// <summary>
        /// Method to check if the game is over by determining if there is a winner or if the grid is full (resulting in a draw).
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public bool IsGameOver()
        {
            ArgumentNullException.ThrowIfNull(Game);

            return WinManager.IsWinner(Game.Grid) || Game.Grid.IsGridFull();
        }
    }
}