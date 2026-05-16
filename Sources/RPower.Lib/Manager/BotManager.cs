using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager pour gérer le comportement des bots,
    /// cette classe pourrait etre amelioree pour inclure des niveaux de difficulte plus avances (minimax, alpha-beta pruning, etc.),
    /// mais pour l'instant elle se contente de verifier les conditions de victoire et de bloquer les menaces immediates.
    /// </summary>
    public class BotManager : IBotManager
    {
        private static readonly Random random = new Random();

        public bool HasThreeInRow(Grid grid, Color botColor)
            => CountMax(grid, botColor) >= 3;

        public bool OpponentHasThreeInRow(Grid grid, Color botColor)
        {
            Color opponent = botColor == Color.RED ? Color.YELLOW : Color.RED;
            return CountMax(grid, opponent) >= 3;
        }

        public int ChooseColumn(Grid grid, Color botColor)
        {
            int? win = FindWinningMove(grid, botColor);
            if (win.HasValue) return win.Value;

            Color opponent = botColor == Color.RED ? Color.YELLOW : Color.RED;
            int? block = FindWinningMove(grid, opponent);
            if (block.HasValue) return block.Value;

            return RandomColumn(grid);
        }

        private static int? FindWinningMove(Grid grid, Color color)
        {
            for (int col = 0; col < Grid.COLS; col++)
            {
                if (grid.IsColumnFull(col)) continue;
                int row = FindFirstEmptyRow(grid, col);
                grid.Set(col, row, new Pawn(color));
                bool wins = CountMax(grid, color) >= 4;
                grid.Set(col, row, null);
                if (wins) return col;
            }
            return null;
        }

        private static int CountMax(Grid grid, Color color)
        {
            int max = 0;
            int[] dx = { 1, 0, 1, 1 };
            int[] dy = { 0, 1, 1, -1 };

            for (int x = 0; x < Grid.COLS; x++)
            {
                for (int y = 0; y < Grid.ROWS; y++)
                {
                    for (int d = 0; d < 4; d++)
                    {
                        int count = CountInDirection(grid, color, x, y, dx[d], dy[d]);
                        if (count > max) max = count;
                    }
                }
            }
            return max;
        }

        private static int CountInDirection(Grid grid, Color color, int startX, int startY, int dx, int dy)
        {
            int count = 0;
            int cx = startX, cy = startY;
            while (cx >= 0 && cx < Grid.COLS && cy >= 0 && cy < Grid.ROWS)
            {
                Pawn? p = grid.Get(cx, cy);
                if (p != null && p.Color == color) count++;
                else break;
                cx += dx;
                cy += dy;
            }
            return count;
        }

        private static int FindFirstEmptyRow(Grid grid, int col)
        {
            for (int y = 0; y < Grid.ROWS; y++)
                if (grid.Get(col, y) == null) return y;
            return Grid.ROWS - 1;
        }

        private static int RandomColumn(Grid grid)
        {
            int col;
            do { col = random.Next(0, Grid.COLS); }
            while (grid.IsColumnFull(col));
            return col;
        }
    }
}