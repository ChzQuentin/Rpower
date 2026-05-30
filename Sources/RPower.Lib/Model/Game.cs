namespace RPower.Lib.Model
{
    public class Game
    {
        public int Slot { get; set; }
        public int Tour { get; set; }
        public string CurrentPlayerName { get; set; }
        public string WinnerName { get; set; } = string.Empty;
        public Grid Grid { get; private set; }
        public Player[] Players { get; private set; }

        // Clé = numéro de tour, Valeur = mouvement joué ce tour
        public Dictionary<int, Move> LastMoveColumn { get; private set; }

        // Clé = colonne, Valeur = nombre de tours restants de blocage (ajouté pour SteamLeakEvent)
        public Dictionary<int, int> BlockedColumns { get; private set; }

        public Game(string[] playerNames, bool isBot = false)
        {
            Grid = new Grid();
            LastMoveColumn = new Dictionary<int, Move>();
            BlockedColumns = new Dictionary<int, int>();
            Players = new Player[2];
            Players[0] = new Player(playerNames[0], Color.RED, false);
            Players[1] = new Player(
                playerNames.Length > 1 ? playerNames[1] : "Player 2",
                Color.YELLOW,
                isBot);
            CurrentPlayerName = Players[0].Name;
        }
    }
}
