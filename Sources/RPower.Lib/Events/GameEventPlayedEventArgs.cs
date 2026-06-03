using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    /// <summary>
    /// Event arguments for when a game event has been triggered, containing the name of the triggered event and the player who triggered it (if applicable).
    /// </summary>
    public class GameEventPlayedEventArgs : EventArgs
    {
        // The name of the game event that was triggered.
        public string Name { get; }

        // The player who triggered the event, or null if the event was triggered by the game itself.
        public Player? Player { get; }

        /// Initializes a new instance of the GameEventTriggeredEventArgs class with the specified event name and player.
        public GameEventPlayedEventArgs(string name, Player? player)
        {
            Name = name;
            Player = player;
        }
    }
}