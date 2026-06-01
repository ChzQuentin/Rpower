using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manages the game grid, including adding pawns to columns, dropping pawns to their correct position, and checking if the grid or specific columns are full.
    /// Manage la grille de jeu, y compris l'ajout de pions dans les colonnes, la chute des pions à leur position correcte et la vérification si la grille ou des colonnes spécifiques sont pleines.
    /// </summary>
    public class GridManager : IGridManager
    {
        // Adds a pawn to the specified column (yAxis) on the grid if the column is not full and the yAxis is within valid bounds. Returns true if the pawn can be added, false otherwise.
        public bool AddPawn(Grid grid, int yAxis)
        {
            if (yAxis < 0 || yAxis >= Grid.COLUMNS) return false;
            if (IsColumnFull(grid, yAxis)) return false;
            return true;
        }
        // Drops a pawn from the specified position (xAxis, yAxis) to its correct position in the column if the position is valid and there is a pawn to drop. Returns true if the pawn was successfully dropped, false otherwise.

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

        // Checks if the entire grid is full by verifying if each column is full. Returns true if the grid is full, false otherwise.
        public bool IsGridFull(Grid grid)
        {
            for (int col = 0; col < Grid.COLUMNS; col++)
                if (!IsColumnFull(grid, col)) return false;
            return true;
        }
        // Checks if a specific column (yAxis) is full by verifying if the topmost cell in the column is occupied. Returns true if the column is full, false otherwise.

        public bool IsColumnFull(Grid grid, int yAxis)
        {
            if (yAxis < 0 || yAxis >= Grid.COLUMNS)
                throw new ArgumentOutOfRangeException(nameof(yAxis), "Colonne invalide.");
            return grid.IsColumnFull(yAxis);
        }
    }
}
