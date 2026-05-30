namespace RPower.Lib.Model
{
    public class GameHistory
    {
        public static readonly int HISTORY_SIZE = 50;

        public int Id { get; set; }
        public string Winner { get; set; }
        public string Loser { get; set; }

        public GameHistory(int id, string winner, string loser)
        {
            Id = id;
            Winner = winner;
            Loser = loser;
        }
    }
}
