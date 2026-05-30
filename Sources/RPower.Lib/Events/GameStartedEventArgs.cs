namespace RPower.Lib.Events
{
    /// <summary>
    /// Event arguments for when a game has started, containing the player names and whether the game is against a bot.
    /// Evenement d'arguments pour le début d'une partie, contenant les noms des joueurs et si la partie est contre un bot.
    /// </summary>
    public class GameStartedEventArgs : EventArgs
    {
        // The names of the players in the game.
        public string[] PlayerNames { get; }
        // Whether the game is against a bot.
        public bool IsBot { get; }
        /// Initializes a new instance of the GameStartedEventArgs class with the specified player names and bot status.
        public GameStartedEventArgs(string[] playerNames, bool isBot)
        {
            PlayerNames = playerNames;
            IsBot = isBot;
        }
    }
}
