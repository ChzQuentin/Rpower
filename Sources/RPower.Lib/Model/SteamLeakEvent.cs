namespace RPower.Lib.Model
{
    public class SteamLeakEvent : GameEvent
    {
        private static readonly Random random = new Random();

        public SteamLeakEvent() : base(5, 12) { }

        public override void Execute(Game game)
        {
            int startColumn = random.Next(0, Grid.COLUMNS);
            int blockDuration = random.Next(1, 6);

            for (int offset = 0; offset < 3; offset++)
            {
                int blockedColumn = (startColumn + offset) % Grid.COLUMNS;
                game.BlockedColumns[blockedColumn] = blockDuration;
            }
        }
    }
}
