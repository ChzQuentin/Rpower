namespace RPower.Lib.Model
{
    public class StormEvent : GameEvent
    {
        public override int Weight => 6;

        public override void Trigger(string s) { }

        public void Execute(Grid g)
        {
            var random = new Random();
            int col = random.Next(0, Grid.COLS);
            for (int r = 0; r < Grid.ROWS - 1; r++)
                g.Set(col, r, g.Get(col, r + 1));
            g.Set(col, Grid.ROWS - 1, null);
        }
    }
}