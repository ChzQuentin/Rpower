namespace RPower.Lib.Model
{
    public class GameHistory
    {
        public static readonly int HISTORY_SIZE = 50;

        public int Id { get; set; }
        public string?[] WinnerNames { get; set; }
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
