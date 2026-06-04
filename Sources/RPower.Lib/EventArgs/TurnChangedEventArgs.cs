using RPower.Lib.Models;

namespace RPower.Lib.EventArgs
{
    /// <summary>
    /// Event arguments for when the turn has changed, containing the current player whose turn it is.
    /// </summary>
    public class TurnChangedEventArgs
    {
        /// <summary>
        /// The current player whose turn it is.
        /// </summary>
        public Player CurrentPlayer { get; }

        /// <summary>
        /// Initializes a new instance of the TurnChangedEventArgs class with the specified current player.
        /// </summary>
        /// <param name="player"></param>
        public TurnChangedEventArgs(Player player)
        {
            CurrentPlayer = player;
        }
    }
}