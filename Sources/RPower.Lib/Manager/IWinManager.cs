using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Interface for managing the logic to determine if a player has won the game, including checking the grid for winning conditions and retrieving the winner's name based on the game state.
    /// </summary>
    public interface IWinManager
    {
        bool IsWinner(Grid grid);
        string GetWinnerName(Game game);
    }
}