namespace RPower.Lib.Model
{
    /// <summary>
    ///modele d'événement pour représenter le passage d'un rat dans la grille, qui peut manger des pions et laisser des cicatrices sur les cases où il est passé.
    /// </summary>
    public class RatPassageEvent : GameEvent
    {
        private static readonly Random random = new Random();

        public RatPassageEvent() : base(14,7) { }

        public override void Execute(Game game)
        {
            Grid g = game.Grid;

            int nbToEat = random.Next(1, 4);
            int eaten = 0;
            int maxTries = 30;
            int tries = 0;
            while (eaten < nbToEat && tries < maxTries)
            {
                int col = random.Next(0, Grid.COLS);
                int row = random.Next(0, Grid.ROWS);
                if (g.Get(col, row) != null)
                {
                    g.Set(col, row, null);
                    g.SetScarred(col, row);
                    eaten++;
                }
                tries++;
            }
        }
    }
}
