namespace RPower.Lib.Model
{
    public class RatPassageEvent : GameEvent
    {
        private static readonly Random random = new Random();

        public RatPassageEvent() : base(7, 14) { }

        public override void Execute(Game game)
        {
            int pawnsToEat = random.Next(1, 4);
            int pawnsEaten = 0;
            int maxAttempts = 30;
            int attempts = 0;

            while (pawnsEaten < pawnsToEat && attempts < maxAttempts)
            {
                int col = random.Next(0, Grid.COLUMNS);
                int row = random.Next(0, Grid.ROWS);

                if (game.Grid.Get(col, row) != null)
                {
                    game.Grid.Set(col, row, null);
                    game.Grid.SetScarred(col, row);
                    pawnsEaten++;
                }
                attempts++;
            }
        }
    }
}
