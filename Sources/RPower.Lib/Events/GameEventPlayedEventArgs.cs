namespace RPower.Lib.Events
{
    /// <summary>
    /// Event arguments for when a game event has been played, containing the ID of the played event.
    /// Evenement d'arguments pour lorsqu'un événement de jeu a été joué, contenant l'ID de l'événement joué.
    /// </summary>
    public class GameEventPlayedEventArgs : EventArgs
    {
        // The ID of the game event that was played.
        public int GameEventId { get; }
        /// Initializes a new instance of the GameEventPlayedEventArgs class with the specified game event ID.
        public GameEventPlayedEventArgs(int gameEventId)
        {
            GameEventId = gameEventId;
        }
    }
}
