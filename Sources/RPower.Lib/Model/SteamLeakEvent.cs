namespace RPower.Lib.Model
{
    public class SteamLeakEvent : GameEvent
    {
        private static readonly Random random = new Random();
        public override int Weight => 10;

        public override void Trigger(string s) { }

        public void Execute(Grid g)
        {
            int nbToRemove = random.Next(1, 4);
            int removed = 0;
            int maxTries = 5;
            int tries = 0;
            while (removed < nbToRemove && tries < maxTries)
            {
                int col = random.Next(0, Grid.COLS);
                int row = random.Next(0, Grid.ROWS);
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