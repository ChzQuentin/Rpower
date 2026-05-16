namespace RPower.Lib.Model
{
    /// <summary>
    /// Model représentant une partie de Puissance 4, contenant les informations sur les joueurs, la grille de jeu, les mouvements effectués, et les événements de la partie.
    /// </summary>
    public class Game
    {
        private static readonly Random random = new Random();

        public readonly int Id;
        public string CurrentPlayerName { get; set; }
        public Grid Grid { get; private set; }
        public Player[] Players { get; private set; }
        public Move LastMove { get; set; } = new Move(string.Empty, -1);
        public List<GameEvent> GameEvents { get; private set; }
        public int LastMoveColumn { get; set; }
        public Dictionary<int, int> BlockedColumns { get; private set; } = new Dictionary<int, int>();
        public int WinningCondition { get; set; } = 4;

        public Game(int gameId, string player1Name, string player2Name, string player1Color, string player2Color, bool p1IsBot = false, bool p2IsBot = false)
        {
            Id = gameId;
            Grid = new Grid();
            Players = new Player[2];
            Players[0] = new Player(player1Name, Enum.Parse<Color>(player1Color, true), p1IsBot);
            Players[1] = new Player(player2Name, Enum.Parse<Color>(player2Color, true), p2IsBot);
            CurrentPlayerName = player1Name;
        }

        public Game(int gameId, Player p1, Player p2)
        {
            Id = gameId;
            Grid = new Grid();
            Players = new Player[2] { p1, p2 };
            CurrentPlayerName = p1.Name;
        }

        public void ResetGrid()
        {
            Grid = new Grid();
        }

        public void DecrementBlockedColumns()
        {
            var keys = new List<int>(BlockedColumns.Keys);
            foreach (int col in keys)
            {
                BlockedColumns[col]--;
                if (BlockedColumns[col] <= 0)
                    BlockedColumns.Remove(col);
            }
        }

        public bool IsColumnBlocked(int col) => BlockedColumns.ContainsKey(col);

        public Player GetCurrentPlayerObject()
        {
            for (int i = 0; i < Players.Length; i++)
            {
                if (Players[i].Name == CurrentPlayerName)
                {
                    return Players[i];
                }
            }
            return null;
        }
    }
}