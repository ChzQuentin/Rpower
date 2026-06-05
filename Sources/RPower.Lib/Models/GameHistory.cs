using System.Runtime.Serialization;

namespace RPower.Lib.Models
{
    /// <summary>
    /// Class representing the history of a game, including the winner and loser names, allowing for the storage of game results for future reference and analysis.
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

        [DataMember(Name = "isWin", Order = 2)]
        public bool IsWin {  get; private set; }

        public GameHistory(int id, string winner, string loser, bool isWin)
        {
            Id = id;
            WinnerName = winner;
            LoserName = loser;
            IsWin = isWin;
        }
    }
}