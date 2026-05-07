// IWinChecker.cs
using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface IWinChecker
    {
        IPlayer? CheckWin(Grid g);
        bool IsGameFull(Grid g);
    }
}