namespace RPower.Lib.Models
{
    public class UnstableFloorEvent : GameEvent
    {
        /// <summary>
        /// Random instance for selecting a random column to affect with the unstable floor event, which causes the pieces in that column to shift down and the top piece to be removed, simulating an unstable floor effect in the game.
        /// </summary>
        public UnstableFloorEvent() : base("Unstable Floor", 14) {}

        public override void Execute(Game game)
        {
            int targetColumn = Random.Shared.Next(0, Grid.COLUMNS);

            if (game.Grid.Pawns[targetColumn, 0] != null) game.Grid.ScarredPawns[targetColumn, 0] = true;

            for (int row = 0; row < Grid.ROWS - 1; row++)
                game.Grid.Pawns[targetColumn, row] = game.Grid.Pawns[targetColumn, row + 1];

            game.Grid.Pawns[targetColumn, Grid.ROWS - 1] = null;
        }
    }
}