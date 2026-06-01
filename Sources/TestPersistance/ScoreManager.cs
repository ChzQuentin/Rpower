using RPower.Lib.Manager;
using RPower.Lib.Model;

namespace RPower.Lib.Persistance
{
    /// <summary>
    /// Manager pour gérer la logique de gestion des scores et du classement des joueurs,
    /// permettant de suivre les performances des joueurs au fil du temps et de déterminer leur position dans un classement basé sur leurs victoires et défaites.
    /// Ce manager est responsable de fournir des méthodes pour ajouter les résultats d'une partie à l'historique des jeux,
    /// de calculer le classement actuel des joueurs en fonction de cet historique, et de fournir une représentation du classement qui peut être affichée aux joueurs.
    /// Il peut également inclure des fonctionnalités pour réinitialiser l'historique des jeux ou pour gérer plusieurs classements (par exemple, un classement global et un classement local).
    /// </summary>

    public class ScoreManager
    {
        public Game LoadGame(int slot)
        {
            string path = SlotPath(slot);

            using Stream s = File.OpenRead(path);
            return (GameSerializer.ReadObject(s) as Game)!;
        }

        public string GetPlayerRanking(GameHistory[] gameHistory)
        {
            var wins = new Dictionary<string, int>();
            foreach (var h in gameHistory)
            {
                if (h == null) continue;
                foreach (var winner in h.WinnerNames)
                {
                    if (winner == null) continue;
                    if (!wins.ContainsKey(winner)) wins[winner] = 0;
                    wins[winner]++;
                }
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
                    gameHistory[i] = new GameHistory(i, winner, loser);
                    return;
                }
            }
        }
    }
}
