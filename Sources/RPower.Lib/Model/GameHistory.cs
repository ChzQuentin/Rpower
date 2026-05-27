namespace RPower.Lib.Model
{
    /// <summary>
    /// Model pour représenter l'historique d'une partie, stockant les informations sur le gagnant et le perdant d'une partie donnée.
    /// </summary>
    public class GameHistory
    {
        public const int HISTORY_SIZE = 50;

        public required string? [] Winner { get; set; }
        public required string?  [] Loser { get; set; }
    }
}
