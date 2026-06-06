using RPower.Lib.Models;

namespace RPower.Lib.Persistence
{
    public interface IScoreManager
    {
        PlayerScore[] GetScores();

        void AddResult(string winnerName, string loserName, bool isDraw);
    }
}