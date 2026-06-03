namespace RPower.Lib.Model
{
    public class PanicEvent : GameEvent
    {
        /// <summary>
        /// Event that causes the player to panic, forcing them to move their last placed pawn from the central column to a random non-central column if they placed it in the central column. This event adds an element of unpredictability and can disrupt the player's strategy if they rely on controlling the central column.
        /// </summary>
        public PanicEvent() : base("Panic", 10) {}

        public override void Execute(Game game)
        {
            if (!game.Moves.TryGetValue(game.Tour, out Move? lastMove)) return;
            int chosenColumn = lastMove.YAxis;
            const int centralColumn = 3;

            if (chosenColumn != centralColumn) return;

            // Find the highest occupied row in the center column
            int currentRow = -1;
            for (int row = Grid.ROWS - 1; row >= 0; row--)
            {
                if (game.Grid.Pawns[chosenColumn, row] != null)
                {
                    currentRow = row;
                    break;
                }
            }
            if (currentRow < 0) return;

            Pawn? pawn = game.Grid.Pawns[chosenColumn, currentRow];
            if (pawn == null) return;

            for (int targetColumn = 0; targetColumn < Grid.COLUMNS; targetColumn++)
            {
                if (targetColumn == centralColumn) continue;
                if (game.Grid.IsColumnFull(targetColumn)) continue;

                game.Grid.Pawns[chosenColumn, currentRow] = null;

                int destinationRow = 0;
                while (destinationRow < Grid.ROWS && game.Grid.Pawns[targetColumn, destinationRow] != null)
                    destinationRow++;

                game.Grid.Pawns[targetColumn, destinationRow] = pawn;
                game.Moves[game.Tour] = new Move(lastMove.PlayerName, targetColumn);
                return;
            }
        }
    }
}