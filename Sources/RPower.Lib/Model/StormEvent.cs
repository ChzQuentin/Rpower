namespace RPower.Lib.Model
{
    public class StormEvent : GameEvent
    {
        private static readonly Random random = new Random();

        public StormEvent() : base(4, 12) { }

        public override void Execute(Game game)
        {
            int targetColumn = random.Next(0, Grid.COLUMNS);

            for (int row = 0; row < Grid.ROWS; row++)
            {
                if (game.Grid.Get(targetColumn, row) != null)
                {
                    game.Grid.Set(targetColumn, row, null);
                    game.Grid.SetScarred(targetColumn, row);
                }
            }
        }
    }
}
