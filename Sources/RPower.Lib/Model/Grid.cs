namespace RPower.Lib.Model
{
    /// <summary>
    /// Model représentant la grille de jeu du Puissance 4, qui est une structure de données à deux dimensions (7 colonnes et 6 lignes)
    /// utilisée pour stocker l'état actuel du jeu.
    /// </summary>
    public class Grid
    {
        public const int COLS = 7;
        public const int ROWS = 6;
        private readonly Pawn?[,] grid;
        private readonly bool[,] _scarred;

        public Grid()
        {
            grid = new Pawn?[COLS, ROWS];
            _scarred = new bool[COLS, ROWS];
        }

        public Pawn? Get(int x, int y)
        {
            if (!IsValidPosition(x, y))
                throw new ArgumentOutOfRangeException(nameof(x), "Not valid position");
            return grid[x, y];
        }

        public void Set(int x, int y, Pawn? p)
        {
            if (!IsValidPosition(x, y))
                throw new ArgumentOutOfRangeException(nameof(x), "Not valid position");
            grid[x, y] = p;
        }

        public void SetScarred(int x, int y)
        {
            if (!IsValidPosition(x, y))
                throw new ArgumentOutOfRangeException(nameof(x), "Not valid position");
            _scarred[x, y] = true;
        }

        public bool IsScarred(int x, int y)
        {
            if (!IsValidPosition(x, y)) return false;
            return _scarred[x, y];
        }

        private bool IsValidPosition(int x, int y)
            => x >= 0 && x < COLS && y >= 0 && y < ROWS;

        public bool IsGridFull()
        {
            for (int x = 0; x < COLS; x++)
                if (!IsColumnFull(x)) return false;
            return true;
        }

        public bool IsColumnFull(int column)
        {
            if (column < 0 || column >= COLS)
                throw new ArgumentOutOfRangeException(nameof(column), "Not valid column");
            return grid[column, ROWS - 1] != null;
        }
    }
}