namespace RPower.Lib.Model
{
    public class TremblingHandEvent : GameEvent
    {
        private static readonly Random random = new Random();
        public override int Weight => 11;

        public override void Trigger(string s) { }

        public int Execute(Grid g, int playerChoiceColumn)
        {
            int start = random.Next(0, Grid.COLS);
            for (int i = 0; i < Grid.COLS; i++)
            {
                int c = (start + i) % Grid.COLS;
                if (g.Get(c, Grid.ROWS - 1) == null)
                    return c;
            }
            return playerChoiceColumn;
        }
    }
}
