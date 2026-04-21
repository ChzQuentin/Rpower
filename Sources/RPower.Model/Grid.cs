using System;

namespace RPower.Model
{
    public class Grid
    {
        public const int COLS = 6;
        public const int ROWS = 5;
        private readonly Pawn?[,] grid;

        public Grid()
        {
            this.grid = new Pawn?[COLS, ROWS];
        }

        public Pawn? Get(int x, int y)
        {
            if (IsValidPosition(x, y))
            {
                return grid[x, y];
            }
            return null;
        }

        public bool Set(int x, int y, Pawn p)
        {
            if (IsValidPosition(x, y))
            {
                grid[x, y] = p;
                return true;
            }
            return false;
        }

        private bool IsValidPosition(int x, int y)
        {
            return x >= 0 && x < COLS && y >= 0 && y < ROWS;
        }

        public bool IsGridFull()
        {
            for (int x = 0; x < COLS; x++)
            {
                if (grid[x, ROWS] == null)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
