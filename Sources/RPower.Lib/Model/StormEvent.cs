namespace RPower.Lib.Model
{
    /// <summary>
    /// Model pour représenter un événement de tempête dans le jeu,
    /// </summary>
    public class StormEvent : GameEvent
    {
        public StormEvent() : base(12,4) { }
        private static readonly Random Random = new Random();
        public override void Execute(Game game)
        {
            Grid g = game.Grid;

            int targetCol = Random.Next(0, Grid.COLS);

            for (int r = 0; r < Grid.ROWS; r++)
            {
                if (g.Get(targetCol, r) != null)
                {
                    g.Set(targetCol, r, null);
                    g.SetScarred(targetCol, r);
                }
            }
        }
    }
}
