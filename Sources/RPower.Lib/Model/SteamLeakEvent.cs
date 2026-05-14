namespace RPower.Lib.Model
{
    public class SteamLeakEvent : GameEvent
    {
        private static readonly Random Random = new Random();

        public SteamLeakEvent() : base(12) { }


        public override void Execute(Game game)
        {
            Grid g = game.Grid;

            int nbToRemove = Random.Next(1, 4);
            int removed = 0;
            int maxTries = 5;
            int tries = 0;

            while (removed < nbToRemove && tries < maxTries)
            {
                int col = Random.Next(0, Grid.COLS);
                int row = Random.Next(0, Grid.ROWS);

                if (g.Get(col, row) != null)
                {
                    g.Set(col, row, null);
                    removed++;
                }
                tries++;
            }
        }
    }
}