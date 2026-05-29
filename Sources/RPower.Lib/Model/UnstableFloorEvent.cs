namespace RPower.Lib.Model
{
    public class UnstableFloorEvent : GameEvent
    {
        private static readonly Random random = new Random();

        public UnstableFloorEvent() : base(6, 14) { }

        public override void Execute(Game game)
        {
            int targetColumn = random.Next(0, Grid.COLUMNS);

            if (game.Grid.Get(targetColumn, 0) != null)
                game.Grid.SetScarred(targetColumn, 0);

            for (int row = 0; row < Grid.ROWS - 1; row++)
                game.Grid.Set(targetColumn, row, game.Grid.Get(targetColumn, row + 1));

            game.Grid.Set(targetColumn, Grid.ROWS - 1, null);
        }
    }
}
