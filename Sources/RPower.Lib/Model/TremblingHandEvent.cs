namespace RPower.Lib.Model
{
    public class TremblingHandEvent : GameEvent
    {
        /// <summary>
        /// Random instance used to determine the direction of the trembling hand effect, which can cause a player's last move to shift left or right on the grid, potentially altering the game state and strategy.
        /// </summary>
        public TremblingHandEvent() : base("Trembling Hand", 15) {}

        public override void Execute(Game game)
        {
            if (!game.Moves.TryGetValue(game.Tour, out Move? lastMove)) return; // If no move has been made this round, nothing is done
            int originalColumn = lastMove.YAxis;

            // Highest occupied row in the original column
            int currentRow = -1;
            for (int row = Grid.ROWS - 1; row >= 0; row--)
            {
                if (game.Grid.Pawns[originalColumn, row] != null)
                {
                    currentRow = row;
                    break;
                }
            }
            if (currentRow < 0) return;

            Pawn? pawn = game.Grid.Pawns[originalColumn, currentRow];// The pawn that was played
            if (pawn == null) return;

            int offset = Random.Shared.Next(0, 2) == 0 ? -1 : 1;
            int targetColumn = originalColumn + offset;

            if (targetColumn < 0 || targetColumn >= Grid.COLUMNS || game.Grid.IsColumnFull(targetColumn))
            {
                int startIndex = Random.Shared.Next(0, Grid.COLUMNS);
                bool found = false;
                for (int i = 0; i < Grid.COLUMNS; i++)
                {
                    int candidate = (startIndex + i) % Grid.COLUMNS;
                    if (candidate != originalColumn && !game.Grid.IsColumnFull(candidate))
                    {
                        targetColumn = candidate;
                        found = true;
                        break;
                    }
                }
                if (!found) return;// If no valid column is found, nothing is done
            }

            game.Grid.Pawns[originalColumn, currentRow] = null;// Remove the pawn from its original position

            int destinationRow = 0;
            while (destinationRow < Grid.ROWS && game.Grid.Pawns[targetColumn, destinationRow] != null)// Find the first empty row in the target column
                destinationRow++;

            game.Grid.Pawns[targetColumn, destinationRow] = pawn;// Place the pawn in the new column
            game.Moves[game.Tour] = new Move(lastMove.PlayerName, targetColumn);// Update the move played to reflect the new column
        }
    }
}