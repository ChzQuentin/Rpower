using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    /// <summary>
    /// Event arguments for when a move has been made, containing the move that was made.
    /// Evenement d'arguments pour lorsqu'un mouvement a été effectué, contenant le mouvement qui a été effectué.
    /// </summary>
    public class MoveMadeEventArgs : EventArgs
    {
        // The move that was made.
        public Move Move { get; }
        /// Initializes a new instance of the MoveMadeEventArgs class with the specified move.
        public MoveMadeEventArgs(Move move)
        {
            Move = move;
        }
    }
}
