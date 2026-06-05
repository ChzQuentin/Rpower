namespace RPower.Lib.Models
{
    public class RatPassageEvent : GameEvent
    {
        /// <summary>
        /// Random instance for selecting random grid positions to be affected by the rat passage event, which can eat pawns and scar the grid. This instance is shared across all instances of RatPassageEvent to ensure randomness and avoid issues with multiple instances creating their own Random objects.
        /// </summary>
        public RatPassageEvent() : base("Rat Passage", 14) {}

        private static readonly int MAX = 20;

        public override void Execute(Game game)
        {
            int pawnsToEat = Random.Shared.Next(1, 3);
            int pawnsEaten = 0;
            int attempts = 0;

            while (pawnsEaten < pawnsToEat && attempts < MAX)
            {
                int col = Random.Shared.Next(0, Grid.COLUMNS);
                int row = Random.Shared.Next(0, Grid.ROWS);

                if (game.Grid.Pawns[col, row] != null)
                {
                    game.Grid.Pawns[col, row] = null;
                    game.Grid.ScarredPawns[col, row] = true;
                    pawnsEaten++;
                }
                attempts++;
            }
        }
    }
}