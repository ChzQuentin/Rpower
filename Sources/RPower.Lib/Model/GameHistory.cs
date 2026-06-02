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
        public int Id { get; private set; }

        [DataMember(Name = "winnerName", Order = 1)]
        public string WinnerName { get; private set; }

        [DataMember(Name = "loserName", Order = 2)]
        public string LoserName { get; private set; }

        public GameHistory(int id, string winner, string loser)
        {
            Id = id;
            WinnerName = winner;
            LoserName = loser;
        }
    }
}
