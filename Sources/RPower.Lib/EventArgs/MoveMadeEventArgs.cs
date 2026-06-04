using RPower.Lib.Models;

namespace RPower.Lib.EventArgs
{
    /// <summary>
    /// Event arguments for when a move has been made, containing the move that was made.
    /// </summary>
    public class MoveMadeEventArgs
    {
        /// <summary>
        /// The move that was made.
        /// </summary>
        public Move Move { get; }

        /// <summary>
        /// Initializes a new instance of the MoveMadeEventArgs class with the specified move.
        /// </summary>
        /// <param name="move"></param>
        public MoveMadeEventArgs(Move move)
        {
            Move = move;
        }
    }
}