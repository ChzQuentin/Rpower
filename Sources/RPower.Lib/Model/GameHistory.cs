namespace RPower.Lib.Model
{
    /// <summary>
    /// Model pour représenter l'historique d'une partie, stockant les informations sur le gagnant et le perdant d'une partie donnée.
    /// </summary>
    public class GameHistory
    {
        public const int HISTORY_SIZE = 50;

        public string? Winner { get; set; }
        public string? Loser { get; set; }
    }
}
