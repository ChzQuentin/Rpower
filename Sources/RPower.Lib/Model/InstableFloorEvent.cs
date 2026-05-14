namespace RPower.Lib.Model
{
    public class InstableFloorEvent : GameEvent
    {
        private static readonly Random random = new Random();

        public InstableFloorEvent() : base(14) { }




        public override void Execute(Game game)
        {
            Grid g = game.Grid;
            int targetCol = random.Next(0, Grid.COLS);
            for (int r = 0; r < Grid.ROWS - 1; r++)
            {
                g.Set(targetCol, r, g.Get(targetCol, r + 1));
            }
            g.Set(targetCol, Grid.ROWS - 1, null);
        }
    }
}
