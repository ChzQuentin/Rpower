using RPower.Lib.Models;
using System.Linq;
using System;

namespace RPower.Lib.Managers
{
    public class WinManager : IWinManager
    {
        // AJOUT : Sécurisation absolue de la lecture du tableau
        private static Pawn? SafeGetPawn(Grid grid, int col, int row)
        {
            if (grid?.Pawns == null) return null;
            // On vérifie les vraies limites du tableau en mémoire pour éviter le crash
            if (col < 0 || col >= grid.Pawns.GetLength(0) || row < 0 || row >= grid.Pawns.GetLength(1)) return null;
            return grid.Pawns[col, row];
        }

        public bool IsWinner(Grid grid)
        {
            if (grid == null || grid.Pawns == null) return false;

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    Pawn? pawn = SafeGetPawn(grid, col, row);
                    if (pawn == null) continue;
                    if (CheckAlignment(grid, col, row, 4, pawn.Color)) return true;
                }
            }
            return false;
        }

        public string GetWinnerName(Game game)
        {
            if (game == null) return string.Empty;

            Color? winColor = GetWinningColor(game.Grid);
            if (winColor == null) return string.Empty;

            return game.Players?.FirstOrDefault(p => p.Color == winColor)?.Name ?? string.Empty;
        }

        private static Color? GetWinningColor(Grid grid)
        {
            if (grid == null || grid.Pawns == null) return null;

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    Pawn? pawn = SafeGetPawn(grid, col, row);
                    if (pawn != null && CheckAlignment(grid, col, row, 4, pawn.Color)) return pawn.Color;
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
                // On compte le pion actuel (1) + les pions dans la direction + les pions dans la direction opposée
                int count = 1 + CountDirection(grid, col, row, dc[d], dr[d], color)
                              + CountDirection(grid, col, row, -dc[d], -dr[d], color);

                if (count >= required) return true;
            }
            return false;
        }

        private static int CountDirection(Grid grid, int col, int row, int dc, int dr, Color color)
        {
            int count = 0;
            int c = col + dc;
            int r = row + dr;

            while (c >= 0 && c < Grid.COLUMNS && r >= 0 && r < Grid.ROWS)
            {
                Pawn? p = grid.Pawns[c, r];
                if (p != null && p.Color == color) count++;
                else break;
                c += dc;
                r += dr;
            }
            return count;
        }
    }
}