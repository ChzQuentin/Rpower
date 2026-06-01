using System.Runtime.Serialization;

namespace RPower.Lib.Model
{
    /// <summary>
    /// Class representing the history of a game, including the winner and loser names, allowing for the storage of game results for future reference and analysis.
    /// Classe représentant l'historique d'un jeu, y compris les noms du gagnant et du perdant, permettant le stockage des résultats de jeu pour référence future et analyse.
    /// </summary>
    [DataContract(Name = "gameHistory")]
    public class GameHistory
    {
        public static readonly int HISTORY_SIZE = 50;

        [DataMember(Name = "id", Order = 0)]
        public int Id { get; set; }

        [DataMember(Name = "winnerNames", Order = 1)]
        public string?[] WinnerNames { get; set; }

        [DataMember(Name = "loserNames", Order = 2)]
        public string?[] LoserNames { get; set; }

        public GameHistory(int id, string winner, string loser)
        {
            Id = id;
            WinnerNames = new string?[HISTORY_SIZE];
            LoserNames = new string?[HISTORY_SIZE];
            WinnerNames[0] = winner;
            LoserNames[0] = loser;
        }
    }
}
