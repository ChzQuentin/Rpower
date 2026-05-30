using RPower.Lib.Model;

namespace RPower.Lib.Persistance
{
    public interface IScoreManager
    {
        string GetPlayerRanking(GameHistory[] gameHistory);
        void AddGameToHistory(GameHistory[] gameHistory, string winner, string loser);
    }
}
