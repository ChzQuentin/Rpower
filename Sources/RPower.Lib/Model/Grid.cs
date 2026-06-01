using System.Runtime.Serialization;

namespace RPower.Lib.Model
{
    /// <summary>
    /// Represents the game grid for Connect Four, managing the state of each cell and tracking scarred cells that cannot be used for future moves. Provides methods to get and set cell values, check if columns or the entire grid are full, and manage scarred cells.
    /// Represente la grille de jeu pour Connect Four, gérant l'état de chaque cellule et suivant les cellules marquées comme "scarred" qui ne peuvent pas être utilisées pour les futurs coups. Fournit des méthodes pour obtenir et définir les valeurs des cellules, vérifier si les colonnes ou la grille entière sont pleines, et gérer les cellules scarred.
    /// </summary>
    [DataContract(Name = "grid")]
    public class Grid
    {
        public static readonly int ROWS = 6;
        public static readonly int COLUMNS = 7;

        [DataMember(Name = "pawns", Order = 0)]
        public Pawn?[,] Pawns { get; set; }

        [DataMember(Name = "scarredCells", Order = 1)]
        private bool[,] scarredCells;

        public Grid()
        {
            Pawns = new Pawn?[COLUMNS, ROWS];
            scarredCells = new bool[COLUMNS, ROWS];
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext sc)
        {
            Pawns = new Pawn?[COLUMNS, ROWS];
            scarredCells = new bool[COLUMNS, ROWS];
        }

        public bool IsScarred(int col, int row)
        {
            return scarredCells[col, row];
        }

        public void SetScarred(int col, int row)
        {
            scarredCells[col, row] = true;
        }

        public bool IsColumnFull(int col)
        {
            return Pawns[col, ROWS - 1] != null;
        }

        public bool IsGridFull()
        {
            for (int col = 0; col < COLUMNS; col++)
                if (!IsColumnFull(col)) return false;
            return true;
        }
    }
}
