using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager pour gérer la logique de manipulation de la grille, y compris l'ajout de pions,
    /// le déplacement de pions, la vérification des colonnes pleines, et d'autres opérations liées à l'état de la grille.
    /// Ce manager est responsable de s'assurer que les règles de placement des pions sont respectées et de fournir des méthodes pour interagir avec la grille
    /// de manière cohérente et efficace.
    /// </summary>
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

        public bool IsGridFull(Grid grid)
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

        public void CompactColumn(Grid grid, int col)
        {
            int writeRow = 0;
            for (int r = 0; r < Grid.ROWS; r++)
            {
                Pawn? p = grid.Get(col, r);
                if (p != null)
                {
                    grid.Set(col, writeRow, p);
                    if (writeRow != r) grid.Set(col, r, null);
                    writeRow++;
                }
            }
        }
    }
}