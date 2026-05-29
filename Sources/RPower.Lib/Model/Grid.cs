namespace RPower.Lib.Model
{
    public class Grid
    {
        public static readonly int ROWS = 6;
        public static readonly int COLUMNS = 7;

        private readonly Pawn?[,] cells;
        private readonly bool[,] scarredCells;

        public Grid()
        {
            cells = new Pawn?[COLUMNS, ROWS];
            scarredCells = new bool[COLUMNS, ROWS];
        }

        public Pawn? Get(int col, int row)
        {
            return cells[col, row];
        }

        public void Set(int col, int row, Pawn? pawn)
        {
            cells[col, row] = pawn;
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
            return cells[col, ROWS - 1] != null;
        }

        public bool IsGridFull()
        {
            for (int col = 0; col < COLUMNS; col++)
                if (!IsColumnFull(col)) return false;
            return true;
        }
    }
}
