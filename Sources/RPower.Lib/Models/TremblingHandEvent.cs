namespace RPower.Lib.Models
{
    public class TremblingHandEvent : GameEvent
    {
        /// <summary>
        /// Random instance used to determine the direction of the trembling hand effect, which can cause a player's last move to shift left or right on the grid, potentially altering the game state and strategy.
        /// </summary>
        public TremblingHandEvent() : base("Trembling Hand", 15) { }

        public override void Execute(Game game)
        {
            int col = game.Moves[game.Turn - 1].YAxis;

            // Highest occupied row in the original column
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

            Pawn? pawn = game.Grid.Pawns[col, currentRow]; // The pawn that was played
            if (pawn == null) return;

            int offset = Random.Shared.Next(0, 2) == 0 ? -1 : 1;
            int targetColumn = col + offset;

            if (targetColumn < 0 || targetColumn >= Grid.COLUMNS || game.Grid.IsColumnFull(targetColumn))
            {
                int alternativeColumn = FindAlternativeColumn(game, col);
                if (alternativeColumn == -1) return; // If no valid column is found, nothing is done
                targetColumn = alternativeColumn;
            }

            game.Grid.Pawns[col, currentRow] = null; // Remove the pawn from its original position

            int destinationRow = 0;
            while (destinationRow < Grid.ROWS && game.Grid.Pawns[targetColumn, destinationRow] != null) destinationRow++;

            game.Grid.Pawns[targetColumn, destinationRow] = pawn; // Place the pawn in the new column
            game.ChangeLastMove(new Move(game.Moves[game.Turn - 1].PlayerName, targetColumn)); // Update the last move played to reflect the new column
        }

        private static int FindAlternativeColumn(Game game, int originalCol)
        {
            int startIndex = Random.Shared.Next(0, Grid.COLUMNS);
            for (int i = 0; i < Grid.COLUMNS; i++)
            {
                int candidate = (startIndex + i) % Grid.COLUMNS;
                if (candidate != originalCol && !game.Grid.IsColumnFull(candidate))
                {
                    return candidate;
                }
            }
            return -1;
        }
    }
}