using RPower.Lib.Models;

namespace RPower.Lib.Managers
{
    public class BotManager : IBotManager
    {
        /// <summary>
        /// Helper to check if a position is valid in the grid
        /// </summary>
        /// <param name="col"></param>
        /// <param name="row"></param>
        /// <returns></returns>
        private static bool IsValidPosition(int col, int row)
        {
            return col >= 0 && col < Grid.COLUMNS && row >= 0 && row < Grid.ROWS;
        }

        public bool HasThreeInRow(Grid grid, Color botColor)
        {
            return CountMax(grid, botColor) >= 3;
        }

        public bool OpponentHasThreeInRow(Grid grid, Color botColor)
        {
            Color opponentColor = botColor == Color.RED ? Color.YELLOW : Color.RED;
            return CountMax(grid, opponentColor) >= 3;
        }

        public int ChooseColumn(Grid grid, Color botColor)
        {
            // Winning Shot
            int? winningColumn = FindWinningColumn(grid, botColor);
            if (winningColumn.HasValue) return winningColumn.Value;

            // Block the opponent
            Color opponentColor = botColor == Color.RED ? Color.YELLOW : Color.RED;
            int? blockingColumn = FindWinningColumn(grid, opponentColor);
            if (blockingColumn.HasValue) return blockingColumn.Value;

            // Random column available
            List<int> available = new List<int>();
            for (int col = 0; col < Grid.COLUMNS; col++)
                if (!grid.IsColumnFull(col)) available.Add(col);

            if (available.Count == 0) return 0;
            return available[Random.Shared.Next(available.Count)];
        }

        private static int CountMax(Grid grid, Color color)
        {
            int maxCount = 0;
            int[] dc = { 1, 0, 1, 1 };
            int[] dr = { 0, 1, 1, -1 };

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    for (int d = 0; d < 4; d++)
                    {
                        int count = 0;
                        int c = col;
                        int r = row;

                        while (IsValidPosition(c, r))
                        {
                            Pawn? p = grid.Pawns[c, r];
                            if (p != null && p.Color == color) count++;
                            else break;

                            c += dc[d];
                            r += dr[d];
                        }

                        if (count > maxCount) maxCount = count;
                    }
                }
            }

            return maxCount;
        }

        private static int? FindWinningColumn(Grid grid, Color color)
        {
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                if (grid.IsColumnFull(col)) continue;

                int row = 0;
                while (row < Grid.ROWS && grid.Pawns[col, row] != null) row++;

                if (row >= Grid.ROWS) continue;

                grid.Pawns[col, row] = new Pawn(color);
                bool wins = CheckAlignment(grid, col, row, 4, color);
                grid.Pawns[col, row] = null;

                if (wins) return col;
            }

            return null;
        }

        private static bool CheckAlignment(Grid grid, int col, int row, int required, Color color)
        {
            int[] dc = { 1, 0, 1, 1 };
            int[] dr = { 0, 1, 1, -1 };

            for (int d = 0; d < 4; d++)
            {
                int count = 1;

                // Check in the positive direction
                int c = col + dc[d];
                int r = row + dr[d];
                while (IsValidPosition(c, r))
                {
                    Pawn? p = grid.Pawns[c, r];
                    if (p != null && p.Color == color) count++;
                    else break;
                    c += dc[d];
                    r += dr[d];
                }

                // Check in the negative direction
                c = col - dc[d];
                r = row - dr[d];
                while (IsValidPosition(c, r))
                {
                    Pawn? p = grid.Pawns[c, r];
                    if (p != null && p.Color == color) count++;
                    else break;
                    c -= dc[d];
                    r -= dr[d];
                }

                if (count >= required) return true;
            }

            return false;
        }
    }
}