using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public class GridManager : IGridManager
    {
        public bool AddPawn(Grid grid, int column, bool isBot)
        {
            if (column < 0 || column >= Grid.COLS) return false;
            if (grid.IsColumnFull(column)) return false;
            return true;
        }

        public bool DropPawn(Grid grid, int column, int fromRow, int toRow)
        {
            if (fromRow < 0 || fromRow >= Grid.ROWS || toRow < 0 || toRow >= Grid.ROWS) return false;
            Pawn? p = grid.Get(column, fromRow);
            grid.Set(column, fromRow, null);
            grid.Set(column, toRow, p);
            return true;
        }

        public bool IsColumnFull(Grid grid)
        {
            return grid.IsGridFull();
        }

        public bool IsColumnFull(Grid grid, int row, int column)
        {
            return grid.IsColumnFull(column);
        }

        public int FindFirstEmptyRow(Grid grid, int column)
        {
            for (int y = 0; y < Grid.ROWS; y++)
            {
                if (grid.Get(column, y) == null) return y;
            }
            return Grid.ROWS - 1;
        }
    }
}
