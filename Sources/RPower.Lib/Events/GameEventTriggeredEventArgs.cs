using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    /// <summary>
    /// Event arguments for when a game event has been triggered, containing the name of the triggered event and the player who triggered it (if applicable).
    /// Evenement d'arguments pour lorsqu'un événement de jeu a été déclenché, contenant le nom de l'événement déclenché et le joueur qui l'a déclenché (le cas échéant).
    /// </summary>
    public class GameEventTriggeredEventArgs : EventArgs
    {
        // The name of the game event that was triggered.
        public string EventName { get; }
        // The player who triggered the event, or null if the event was triggered by the game itself.
        public Player? Player { get; }
        /// Initializes a new instance of the GameEventTriggeredEventArgs class with the specified event name and player.
        public GameEventTriggeredEventArgs(string eventName, Player? player)
        {
            EventName = eventName;
            Player = player;
        }
    }
}
