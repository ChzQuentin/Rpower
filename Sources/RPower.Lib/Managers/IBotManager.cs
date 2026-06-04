using RPower.Lib.Models;

namespace RPower.Lib.Managers
{
    /// <summary>
    /// Interface for managing the bot's decision-making and strategy for playing the game, including checking for winning conditions and choosing moves.
    /// </summary>
    public interface IBotManager
    {
        /// <summary>
        /// The bot works by first checking if it can win by placing a pawn, then if it can block the opponent, and finally by choosing an available random column.
        /// See if the bot already has 3 pawns lined up, which means it's one win away from winning.
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="botColor"></param>
        /// <returns></returns>
        bool HasThreeInRow(Grid grid, Color botColor);

        /// <summary>
        /// See if the opponent already has 3 pawns lined up, which means that he is one win away from winning.
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="botColor"></param>
        /// <returns></returns>
        bool OpponentHasThreeInRow(Grid grid, Color botColor);

        /// <summary>
        /// Chooses the best column for the bot based on the current grid state and bot color. Prioritize winning moves, then moves to block the opponent, and finally choose an available random column.
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="botColor"></param>
        /// <returns></returns>
        int ChooseColumn(Grid grid, Color botColor);
    }
}