using System.Runtime.Serialization;

namespace RPower.Lib.Models
{
    /// <summary>
    /// Represents the game grid for Connect Four, managing the state of each cell and tracking scarred cells that cannot be used for future moves. Provides methods to get and set cell values, check if columns or the entire grid are full, and manage scarred cells.
    /// </summary>
    [DataContract(Name = "grid")]
    public class Grid
    {
        public static readonly int ROWS = 6;
        public static readonly int COLUMNS = 7;

        [DataMember(Name = "pawns", Order = 0)]
        public Pawn?[,] Pawns { get; set; }

        [DataMember(Name = "scarredPawns", Order = 1)]
        public bool[,] ScarredPawns { get; set; }

        [DataMember(Name = "blockedColumns", Order = 2)]
        private Dictionary<int, bool> blockedColumns;

        public bool IsColumnFull(int col)
        {
            return Pawns[col, ROWS - 1] != null;
        }

        public bool IsColumnBlocked(int col)
        {
            return blockedColumns[col];
        }

        public bool IsGridFull()
        {
            for (int col = 0; col < COLUMNS; col++)
            {
                if (!IsColumnFull(col) && !IsColumnBlocked(col)) return false;
            }
            return true;
        }

        public void BlockColumn(int col)
        {
            blockedColumns[col] = true;
        }

        public void ResetBlockedColumns()
        {
            blockedColumns = new Dictionary<int, bool>();
            for (int i = 0; i < Grid.COLUMNS; i++)
            {
                blockedColumns[i] = false;
            }
        }

        public void RestoreBlockedColumns(Dictionary<int, bool> restoredBlockedColumns)
        {
            blockedColumns = restoredBlockedColumns;
        }

        public Dictionary<int, bool> SaveBlockedColumns()
        {
            return blockedColumns;
        }

        public Grid()
        {
            Pawns = new Pawn?[COLUMNS, ROWS];

            ScarredPawns = new bool[COLUMNS, ROWS];

            blockedColumns = new Dictionary<int, bool>();
            for (int i = 0; i < Grid.COLUMNS; i++)
            {
                blockedColumns[i] = false;
            }
        }
    }
}