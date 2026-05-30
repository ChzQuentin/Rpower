namespace RPower.Lib.Model
{
    public class PanicEvent : GameEvent
    {
        public PanicEvent() : base(1, 10) { }

        public override void Execute(Game game)
        {
            if (!game.LastMoveColumn.TryGetValue(game.Tour, out Move? lastMove)) return;
            int chosenColumn = lastMove.YAxis;
            const int centralColumn = 3;

            if (chosenColumn != centralColumn) return;

            // Trouve la ligne occupée la plus haute dans la colonne centrale
            int currentRow = -1;
            for (int row = Grid.ROWS - 1; row >= 0; row--)
            {
                if (game.Grid.Get(chosenColumn, row) != null)
                {
                    currentRow = row;
                    break;
                }
            }
            if (currentRow < 0) return;

            Pawn? pawn = game.Grid.Get(chosenColumn, currentRow);
            if (pawn == null) return;

            for (int targetColumn = 0; targetColumn < Grid.COLUMNS; targetColumn++)
            {
                if (targetColumn == centralColumn) continue;
                if (game.Grid.IsColumnFull(targetColumn)) continue;

                game.Grid.Set(chosenColumn, currentRow, null);

                int destinationRow = 0;
                while (destinationRow < Grid.ROWS && game.Grid.Get(targetColumn, destinationRow) != null)
                    destinationRow++;

                game.Grid.Set(targetColumn, destinationRow, pawn);
                game.LastMoveColumn[game.Tour] = new Move(lastMove.PlayerName, targetColumn);
                return;
            }
        }
    }
}
