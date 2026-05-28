using RPower.Lib.Model;
using System.Data.Common;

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
        public bool AddPawn(Grid grid, int yAxis)
        {
            if (yAxis < 0 || yAxis >= Grid.COLS) return false;
            if (IsColumnFull(grid , yAxis)) return false;
            return true;
        }

        public bool DropPawn(Grid grid, int xAxis, int yAxis)
        {
            //if (yAxis < 0 || yAxis >= Grid.ROWS || yAxis2 < 0 || yAxis2 >= Grid.ROWS) return false;
            //Pawn? p = grid.Get(xAxis, yAxis);
            //grid.Set(xAxis, yAxis, null);
            //grid.Set(xAxis, yAxis2, p);
            return true;
        }

        public bool IsGridFull(Grid grid)
        {
            for (int x = 0; x < Grid.COLS; x++)
            {
                if (!IsColumnFull(grid , x))
                {
                    return false;
                }
            }
            return true;
        }

        public bool IsColumnFull(Grid grid, int yAxis)
        {
            if (yAxis < 0 || yAxis >= Grid.COLS)
            {
                throw new ArgumentOutOfRangeException(nameof(yAxis), "Not valid column");
            }
            if (grid[yAxis, ROWS - 1] == null)
            {
                return false;
            }
            return true;
        }

        

        
    }
}
