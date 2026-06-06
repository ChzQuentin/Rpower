using RPower.Lib.Models;
using System;
using System.Collections.Generic;

namespace RPower.Lib.Managers
{
    public class BotManager : IBotManager
    {
        // AJOUTS : Sécurisation absolue pour empêcher l'I.A. de faire planter l'application
        private static Pawn? SafeGetPawn(Grid grid, int col, int row)
        {
            if (grid?.Pawns == null) return null;
            if (col < 0 || col >= grid.Pawns.GetLength(0) || row < 0 || row >= grid.Pawns.GetLength(1)) return null;
            return grid.Pawns[col, row];
        }

        private static bool SafeSetPawn(Grid grid, int col, int row, Pawn? pawn)
        {
            if (grid?.Pawns == null) return false;
            if (col < 0 || col >= grid.Pawns.GetLength(0) || row < 0 || row >= grid.Pawns.GetLength(1)) return false;
            grid.Pawns[col, row] = pawn;
            return true;
        }

        private static bool IsValidPosition(Grid grid, int col, int row)
        {
            if (grid?.Pawns == null) return false;
            return col >= 0 && col < grid.Pawns.GetLength(0) && row >= 0 && row < grid.Pawns.GetLength(1);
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
            if (grid == null) return 0;

            try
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
                {
                    if (!grid.IsColumnFull(col) && !grid.IsColumnBlocked(col))
                        available.Add(col);
                }

                if (available.Count == 0) return 0;
                return available[Random.Shared.Next(available.Count)];
            }
            catch
            {
                // Anti-crash de secours si une erreur mathématique survient
                for (int col = 0; col < Grid.COLUMNS; col++)
                {
                    if (!grid.IsColumnFull(col) && !grid.IsColumnBlocked(col)) return col;
                }
                return 0;
            }
        }

        private static int CountMax(Grid grid, Color color)
        {
            int maxCount = 0;
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    maxCount = Math.Max(maxCount, CountFromCell(grid, color, col, row));
                }
            }
            return maxCount;
        }

        private static int CountFromCell(Grid grid, Color color, int col, int row)
        {
            int maxCount = 0;
            int[] dc = { 1, 0, 1, 1 };
            int[] dr = { 0, 1, 1, -1 };

            for (int d = 0; d < 4; d++)
            {
                int count = 0;
                int c = col;
                int r = row;

                while (IsValidPosition(grid, c, r))
                {
                    Pawn? p = SafeGetPawn(grid, c, r);
                    if (p == null || p.Color != color) break;

                    count++;
                    c += dc[d];
                    r += dr[d];
                }

                if (count > maxCount) maxCount = count;
            }

            return maxCount;
        }

        private static int? FindWinningColumn(Grid grid, Color color)
        {
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                if (grid.IsColumnFull(col) || grid.IsColumnBlocked(col)) continue;

                int row = 0;
                while (row < Grid.ROWS && SafeGetPawn(grid, col, row) != null) row++;

                if (row >= Grid.ROWS) continue;

                // Test du coup de manière sécurisée
                if (SafeSetPawn(grid, col, row, new Pawn(color)))
                {
                    bool wins = CheckAlignment(grid, col, row, 4, color);
                    SafeSetPawn(grid, col, row, null); // On retire le pion après test
                    if (wins) return col;
                }
            }

            return null;
        }

        private static bool CheckAlignment(Grid grid, int col, int row, int required, Color color)
        {
            int[] dc = { 1, 0, 1, 1 };
            int[] dr = { 0, 1, 1, -1 };

            for (int d = 0; d < 4; d++)
            {
                int count = 1 + CountDirection(grid, col, row, dc[d], dr[d], color) + CountDirection(grid, col, row, -dc[d], -dr[d], color);
                if (count >= required) return true;
            }

            return false;
        }

        private static int CountDirection(Grid grid, int col, int row, int dc, int dr, Color color)
        {
            int count = 0;
            int c = col + dc;
            int r = row + dr;

            while (IsValidPosition(grid, c, r))
            {
                Pawn? p = SafeGetPawn(grid, c, r);
                if (p == null || p.Color != color) break;

                count++;
                c += dc;
                r += dr;
            }

            return count;
        }
    }
}