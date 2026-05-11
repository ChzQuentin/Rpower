using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Model
{
    public class Grid
    {
        #region Proprietes

        public const int COLS = 6;
        public const int ROWS = 5;
        private readonly Pawn?[,] grid;

        #endregion

        #region Methodes

        public Grid()
        {
            this.grid = new Pawn?[COLS, ROWS];
        }

        public Pawn? Get(int x, int y)
        {
            if (!IsValidPosition(x, y))
            {
                throw new ArgumentOutOfRangeException(nameof(x), "Not valid position");
            }
            return grid[x, y];
        }

        public void Set(int x, int y, Pawn p)
        {
            if (!IsValidPosition(x, y))
            {
                throw new ArgumentOutOfRangeException(nameof(x), "Not valid position");
            }
            grid[x, y] = p;
        }

        private bool IsValidPosition(int x, int y)
        {
            return x >= 0 && x < COLS && y >= 0 && y < ROWS;
        }

        public bool IsGridFull()
        {
            for (int x = 0; x < COLS; x++)
            {
                if (!IsColumnFull(x))
                {
                    return false;
                }
            }
            return true;
        }

        public bool IsColumnFull(int column)
        {
            if (column < 0 || column >= COLS)
            {
                throw new ArgumentOutOfRangeException(nameof(column), "Not valid column");
            }
            if (grid[column, ROWS - 1] == null)
            {
                return false;
            }
            return true;
        }

        #endregion
    }
}
