using RPower.Lib.EventArgs;
using RPower.Lib.Models;

namespace RPower.Lib.Managers
{
    /// <summary>
    /// Manages the overall game flow, including starting and ending games, processing player turns, checking for win conditions, and coordinating interactions between different managers (win, replay, grid, bot, event).
    /// </summary>
    public class GameManager
    {
        // Verrou pour empêcher les accès concurrents lors du spam
        private readonly object _gameLock = new object();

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
            set { if (value != null) game = value; }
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

        public void ResetGame()
        {
            game = null;
        }

        /// <summary>
        /// Method to process a player's turn by placing a pawn in the chosen column, checking for win conditions, handling random events, and updating the game state accordingly.
        /// </summary>
        public void PlayTurn(int playerChoiceColumn)
        {
            ArgumentNullException.ThrowIfNull(Game);

            if (playerChoiceColumn < 0 || playerChoiceColumn >= Grid.COLUMNS)
            {
                throw new IndexOutOfRangeException();
            }

            System.Diagnostics.Debug.WriteLine($"[PlayTurn] ENTREE col={playerChoiceColumn} joueur={Game.CurrentPlayerName} turn={Game.Turn}");

            bool shouldFireEvent = false;
            bool isGameOver = false;
            Game? gameSnapshot = null;
            Player? currentPlayer = null;
            Player? nextPlayer = null;

            lock (_gameLock)
            {
                if (playerChoiceColumn < 0 || playerChoiceColumn >= Grid.COLUMNS)
                {
                    System.Diagnostics.Debug.WriteLine($"[PlayTurn] RETURN colonne invalide col={playerChoiceColumn}");
                    return;
                }
                if (Game.Grid.Pawns[playerChoiceColumn, Grid.ROWS - 1] != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[PlayTurn] RETURN colonne pleine col={playerChoiceColumn}");
                    return;
                }

                currentPlayer = (Game.Players[0].Name == Game.CurrentPlayerName) ? Game.Players[0] : Game.Players[1];

                int destinationRow = 0;
                while (destinationRow < Grid.ROWS && Game.Grid.Pawns[playerChoiceColumn, destinationRow] != null) destinationRow++;

                if (destinationRow >= Grid.ROWS)
                {
                    System.Diagnostics.Debug.WriteLine($"[PlayTurn] RETURN destinationRow hors limites row={destinationRow}");
                    return;
                }

                Game.Grid.Pawns[playerChoiceColumn, destinationRow] = new Pawn(currentPlayer.Color);
                System.Diagnostics.Debug.WriteLine($"[PlayTurn] PION POSE col={playerChoiceColumn} row={destinationRow} couleur={currentPlayer.Color} turn={Game.Turn}");

                Game.Turn++;
                Move move = new Move(currentPlayer.Name, playerChoiceColumn);
                Game.AddMove(move);

                // FIX : on note le game over mais on ne return pas tout de suite,
                // on sort du lock proprement pour pouvoir fire TurnChanged
                if (IsGameOver())
                {
                    System.Diagnostics.Debug.WriteLine($"[PlayTurn] GAME OVER détecté après placement");
                    isGameOver = true;
                }
                else
                {
                    shouldFireEvent = Random.Shared.NextDouble() < EVENT_PROBABILITY;
                    gameSnapshot = Game;
                    nextPlayer = Game.Players[Game.Turn % 2];
                    Game.CurrentPlayerName = nextPlayer.Name;
                    System.Diagnostics.Debug.WriteLine($"[PlayTurn] FIN LOCK nextPlayer={nextPlayer.Name} shouldFireEvent={shouldFireEvent}");
                }
            }
            // ← Sorti du lock : on peut fire les events sans risque de deadlock

            // FIX : on fire TurnChanged avec le joueur courant pour que l'UI
            // appelle SyncGrille() + VerifierFinDePartie() et affiche le 4ème pion + le popup
            if (isGameOver && currentPlayer != null)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayTurn] FIRE TurnChanged GAME OVER pour {currentPlayer.Name}");
                TurnChanged?.Invoke(this, new TurnChangedEventArgs(currentPlayer));
                return;
            }

            if (shouldFireEvent && gameSnapshot != null)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayTurn] FIRE EVENT");
                EventManager.LaunchEvent(gameSnapshot, environmentalEvents, playerEvents);
            }

            if (nextPlayer != null)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayTurn] FIRE TurnChanged pour {nextPlayer.Name}");
                TurnChanged?.Invoke(this, new TurnChangedEventArgs(nextPlayer));
            }
        }
        /// <summary>
        /// Method to check if the game is over by determining if there is a winner or if the grid is full (resulting in a draw).
        /// </summary>
        public bool IsGameOver()
        {
            ArgumentNullException.ThrowIfNull(Game);
            return WinManager.IsWinner(Game.Grid) || Game.Grid.IsGridFull();
        }
    }
}