namespace RPower.Lib.Models
{
    public class StormEvent : GameEvent
    {
        /// <summary>
        /// Random instance for selecting a random column to strike with the storm event, ensuring that the same random sequence is used across all instances of the StormEvent class.
        /// </summary>
        public StormEvent() : base("Storm", 12) {}

        public override void Execute(Game game)
        {
            int targetColumn = Random.Shared.Next(0, Grid.COLUMNS);

            for (int row = 0; row < Grid.ROWS; row++)
            {
                if (game.Grid.Pawns[targetColumn, row] != null)
                {
                    game.Grid.Pawns[targetColumn, row] = null;
                    game.Grid.ScarredPawns[targetColumn, row] = true;
                }
            }
        }
    }
}