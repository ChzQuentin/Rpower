namespace RPower.Lib.Model
{
    /// <summary>
    /// Model for representing an unstable floor event in the game
    /// Model pour représenter un événement de sol instable dans le jeu
    /// </summary>
    public class InstableFloorEvent : GameEvent
    {
        private static readonly Random random = new Random();

        public InstableFloorEvent() : base(14,6) { }

        public override void Execute(Game game)
        {
            Grid g = game.Grid;
            int targetCol = random.Next(0, Grid.COLUMNS);

            if (g.Pawns[targetCol, 0] != null)
                g.SetScarred(targetCol, 0);

            for (int r = 0; r < Grid.ROWS - 1; r++)
            {
                g.Pawns[targetCol, r] = g.Pawns[targetCol, r + 1];
            }
            g.Pawns[targetCol, Grid.ROWS - 1] = null;
        }
    }
}
