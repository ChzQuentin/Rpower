using RPower.Lib.Models;

namespace RPower.Lib.EventArgs
{
    /// <summary>
    /// Event arguments for when a game event has been triggered, containing the name of the triggered event and the player who triggered it (if applicable).
    /// </summary>
    public class GameEventPlayedEventArgs
    {
        /// <summary>
        /// The name of the game event that was triggered.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// The player who triggered the event, or null if the event was triggered by the game itself.
        /// </summary>
        public Player? Player { get; }

        /// <summary>
        /// Initializes a new instance of the GameEventTriggeredEventArgs class with the specified event name and player.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="player"></param>
        public GameEventPlayedEventArgs(string name, Player? player)
        {
            Name = name;
            Player = player;
        }
    }
}