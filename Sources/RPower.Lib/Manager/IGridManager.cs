using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Mnager pour gérer la logique de manipulation de la grille,
    /// y compris l'ajout de pions, le déplacement de pions,
    /// la vérification des colonnes pleines, et d'autres opérations liées à l'état de la grille.
    /// Ce manager est responsable de s'assurer que les règles de placement des pions sont respectées et de fournir des méthodes pour interagir
    /// avec la grille de manière cohérente et efficace.
    /// </summary>
    public interface IGridManager
    {
        bool AddPawn(Grid grid, int yAxis, bool isBot);
        bool DropPawn(Grid grid, int xAxis, int yAxis, int yAxis2);
        bool IsGridFull(Grid grid);
        bool IsColumnFull(Grid grid, int yAxis, int xAxis);
        int FindFirstEmptyRow(Grid grid, int column);
        void CompactColumn(Grid grid, int col);
    }
}