using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    /// <summary>
    /// Event arguments for when the turn has changed, containing the current player whose turn it is.
    /// </summary>
    public class TurnChangedEventArgs : EventArgs
    {
        // The current player whose turn it is.
        public Player CurrentPlayer { get; }
        /// Initializes a new instance of the TurnChangedEventArgs class with the specified current player.
        public TurnChangedEventArgs(Player player)
        {
            CurrentPlayer = player;
        }
    }
}