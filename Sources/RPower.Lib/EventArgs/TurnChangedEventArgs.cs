using RPower.Lib.Models;

namespace RPower.Lib.EventArgs
{
    /// <summary>
    /// Event arguments for when the turn has changed, containing the current player whose turn it is.
    /// </summary>
    public class TurnChangedEventArgs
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