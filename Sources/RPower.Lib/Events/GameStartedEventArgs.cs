using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    /// <summary>
    /// Event arguments for when a game has been loaded, containing the loaded game information.
    /// Evenement d'arguments pour lorsqu'une partie a été chargée, contenant les informations sur la partie chargée.
    /// </summary>
    public class GameStartedEventArgs : EventArgs
    {
        // The loaded game information.
        public Game Game { get; }
        /// Initializes a new instance of the GameLoadedEventArgs class with the specified loaded game information.
        public GameStartedEventArgs(Game game)
        {
            Game = game;
        }
    }
}
