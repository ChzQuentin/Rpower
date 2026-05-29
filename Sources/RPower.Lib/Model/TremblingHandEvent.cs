namespace RPower.Lib.Model
{
    public class TremblingHandEvent : GameEvent
    {
        private static readonly Random random = new Random();

        public TremblingHandEvent() : base(3, 15) { }

        public override void Execute(Game game)
        {
            if (!game.LastMoveColumn.TryGetValue(game.Tour, out Move? lastMove)) return;
            int originalColumn = lastMove.YAxis;

            // Ligne occupée la plus haute dans la colonne originale
            int currentRow = -1;
            for (int row = Grid.ROWS - 1; row >= 0; row--)
            {
                if (game.Grid.Get(originalColumn, row) != null)
                {
                    currentRow = row;
                    break;
                }
            }
            if (currentRow < 0) return;

            Pawn? pawn = game.Grid.Get(originalColumn, currentRow);
            if (pawn == null) return;

            int offset = random.Next(0, 2) == 0 ? -1 : 1;
            int targetColumn = originalColumn + offset;

            if (targetColumn < 0 || targetColumn >= Grid.COLUMNS || game.Grid.IsColumnFull(targetColumn))
            {
                int startIndex = random.Next(0, Grid.COLUMNS);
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
                if (!found) return;
            }

            game.Grid.Set(originalColumn, currentRow, null);

            int destinationRow = 0;
            while (destinationRow < Grid.ROWS && game.Grid.Get(targetColumn, destinationRow) != null)
                destinationRow++;

            game.Grid.Set(targetColumn, destinationRow, pawn);
            game.LastMoveColumn[game.Tour] = new Move(lastMove.PlayerName, targetColumn);
        }
    }
}
