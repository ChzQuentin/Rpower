using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public class ScoreManager : IScoreManager
    {
        public string GetPlayerRanking(GameHistory[] gameHistory)
        {
            var wins = new Dictionary<string, int>();
            foreach (var h in gameHistory)
            {
                if (h.Winner == null) continue;
                if (!wins.ContainsKey(h.Winner)) wins[h.Winner] = 0;
                wins[h.Winner]++;
            }
            var sorted = wins.OrderByDescending(kv => kv.Value);
            return string.Join("\n", sorted.Select((kv, i) => $"{i + 1}. {kv.Key} — {kv.Value} win(s)"));
        }

        public void AddGameToHistory(GameHistory[] gameHistory, string winner, string loser)
        {
            for (int i = 0; i < gameHistory.Length; i++)
            {
                if (gameHistory[i] == null)
                {
                    gameHistory[i] = new GameHistory { Winner = winner, Loser = loser };
                    return;
                }
            }
        }
    }
}
