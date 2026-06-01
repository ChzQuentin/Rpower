using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Interface for managing the game grid, including adding pawns to columns, dropping pawns to their correct position, and checking if the grid or specific columns are full.
    /// Interface pour gérer la grille de jeu, y compris l'ajout de pions dans les colonnes, la chute des pions à leur position correcte et la vérification si la grille ou des colonnes spécifiques sont pleines.
    /// </summary>
    public interface IGridManager
    {
        bool AddPawn(Grid grid, int yAxis);
        bool DropPawn(Grid grid, int xAxis, int yAxis);
        bool IsGridFull(Grid grid);
        bool IsColumnFull(Grid grid, int yAxis);
    }
}
