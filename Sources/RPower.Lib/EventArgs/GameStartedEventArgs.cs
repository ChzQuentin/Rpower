using RPower.Lib.Models;

namespace RPower.Lib.EventArgs
{
    /// <summary>
    /// Event arguments for when a game has been loaded, containing the loaded game information.
    /// </summary>
    public class GameStartedEventArgs
    {
        /// <summary>
        /// The loaded game information.
        /// </summary>
        public Game Game { get; }

        /// <summary>
        /// Initializes a new instance of the GameLoadedEventArgs class with the specified loaded game information.
        /// </summary>
        /// <param name="game"></param>
        public GameStartedEventArgs(Game game)
        {
            Game = game;
        }
    }
}