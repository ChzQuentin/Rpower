namespace RPower.Lib.Model
{
    public class GameHistory
    {
        public const int HISTORY_SIZE = 50;

        public string? Winner { get; set; }
        public string? Loser { get; set; }
    }
}
