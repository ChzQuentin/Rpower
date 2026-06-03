namespace RPower.Lib.Models
{
    public class PanicEvent : GameEvent
    {
        /// <summary>
        /// Event that causes the player to panic, forcing them to move their last placed pawn from the central column to a random non-central column if they placed it in the central column. This event adds an element of unpredictability and can disrupt the player's strategy if they rely on controlling the central column.
        /// </summary>
        public PanicEvent() : base("Panic", 10) {}

        public override void Execute(Game game)
        {
            if (game.Turn < 0 || game.Turn >= game.Moves.Length) return;

            int col = game.Moves[game.Turn].YAxis;

            const int centralColumn = 3;

            if (col != centralColumn) return;

            // Find the highest occupied row in the center column
            int currentRow = -1;
            for (int row = Grid.ROWS - 1; row >= 0; row--)
            {
                if (game.Grid.Pawns[col, row] != null)
                {
                    currentRow = row;
                    break;
                }
            }
            if (currentRow < 0) return;

            Pawn? pawn = game.Grid.Pawns[col, currentRow];
            if (pawn == null) return;

            for (int targetColumn = 0; targetColumn < Grid.COLUMNS; targetColumn++)
            {
                if (targetColumn == centralColumn) continue;
                if (game.Grid.IsColumnFull(targetColumn)) continue;

                game.Grid.Pawns[col, currentRow] = null;

                int destinationRow = 0;
                while (destinationRow < Grid.ROWS && game.Grid.Pawns[targetColumn, destinationRow] != null)
                    destinationRow++;

                game.Grid.Pawns[targetColumn, destinationRow] = pawn;
                game.Moves[game.Turn] = new Move(game.Moves[game.Turn].PlayerName, targetColumn);
                return;
            }
        }
    }
}