namespace RPower.Lib.Model
{
    public class RatPassageEvent : GameEvent
    {
        private static readonly Random random = new Random();
        public override int Weight => 14;

        public override void Trigger(string s) { }

        public void Execute(Grid g)
        {
            int nbToEat = random.Next(1, 4);
            int eaten = 0;
            int maxTries = 5;
            int tries = 0;
            while (eaten < nbToEat && tries < maxTries)
            {
                int col = random.Next(0, Grid.COLS);
                int row = random.Next(0, Grid.ROWS);
                if (g.Get(col, row) != null)
                {
                    g.Set(col, row, null);
                    eaten++;
                }
                tries++;
            }
        }
    }
}