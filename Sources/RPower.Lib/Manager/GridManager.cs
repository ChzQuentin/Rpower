using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public class GridManager : IGridManager
    {
        public bool AddPawn(Grid grid, int yAxis)
        {
            if (yAxis < 0 || yAxis >= Grid.COLUMNS) return false;
            if (IsColumnFull(grid, yAxis)) return false;
            return true;
        }

        public bool DropPawn(Grid grid, int xAxis, int yAxis)
        {
            if (xAxis < 0 || xAxis >= Grid.COLUMNS) return false;
            if (yAxis < 0 || yAxis >= Grid.ROWS) return false;

            Pawn? pawn = grid.Get(xAxis, yAxis);
            if (pawn == null) return false;

            int destinationRow = 0;
            while (destinationRow < Grid.ROWS && grid.Get(xAxis, destinationRow) != null)
                destinationRow++;

            if (destinationRow == yAxis) return false;

            grid.Set(xAxis, yAxis, null);
            grid.Set(xAxis, destinationRow, pawn);
            return true;
        }

        public bool IsGridFull(Grid grid)
        {
            for (int col = 0; col < Grid.COLUMNS; col++)
                if (!IsColumnFull(grid, col)) return false;
            return true;
        }

        public bool IsColumnFull(Grid grid, int yAxis)
        {
            if (yAxis < 0 || yAxis >= Grid.COLUMNS)
                throw new ArgumentOutOfRangeException(nameof(yAxis), "Colonne invalide.");
            return grid.IsColumnFull(yAxis);
        }
    }
}
