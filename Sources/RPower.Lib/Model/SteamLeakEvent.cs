namespace RPower.Lib.Model
{
    /// <summary>
    /// model pour représenter un événement de fuite de vapeur dans le jeu, qui bloque temporairement certaines colonnes de la grille,
    /// </summary>
    public class SteamLeakEvent : GameEvent
    {
        private static readonly Random Random = new Random();

        public SteamLeakEvent() : base(12,5) { }

        public override void Execute(Game game)
        {
            int startCol = Random.Next(0, Grid.COLS);
            int duration = Random.Next(1, 6);

            for (int i = 0; i < 3; i++)
            {
                int col = (startCol + i) % Grid.COLS;
                game.BlockedColumns[col] = duration;
            }
        }
    }
}