using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Interface for managing the bot's decision-making and strategy for playing the game, including checking for winning conditions and choosing moves.
    /// </summary>
    public interface IBotManager
    {
        // The bot works by first checking if it can win by placing a pawn, then if it can block the opponent, and finally by choosing an available random column.
        bool HasThreeInRow(Grid grid, Color botColor);// See if the bot already has 3 pawns lined up, which means it's one win away from winning.
        bool OpponentHasThreeInRow(Grid grid, Color botColor); // See if the opponent already has 3 pawns lined up, which means that he is one win away from winning.
        int ChooseColumn(Grid grid, Color botColor);// Chooses the best column for the bot based on the current grid state and bot color. Prioritize winning moves, then moves to block the opponent, and finally choose an available random column.
    }
}