using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface IWinManager
    {
        bool IsWinner(Grid grid);
        string GetWinnerName(Game game);
    }
}
