using RPower.Lib.Models;
using System.Linq;

namespace RPower.Lib.Managers
{
    /// <summary>
    /// Manager for determining the winner of the game, including checking the grid for winning conditions and retrieving the winner's name based on the game state.
    /// </summary>
    public class WinManager : IWinManager
    {
        public bool IsWinner(Grid grid)
        {
            if (grid == null) return false;

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    Pawn? pawn = grid.Pawns[col, row];
                    if (pawn == null) continue;
                    if (CheckAlignment(grid, col, row, 4, pawn.Color)) return true;
                }
            }
            return false;
        }

        public string GetWinnerName(Game game)
        {
            ArgumentNullException.ThrowIfNull(game);

            Color? winColor = GetWinningColor(game.Grid);
            if (winColor == null) return string.Empty;

            return game.Players.FirstOrDefault(p => p.Color == winColor)?.Name ?? string.Empty;
        }

        private static Color? GetWinningColor(Grid grid)
        {
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    Pawn? pawn = grid.Pawns[col, row];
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
                int count = 0;
                int c = col;
                int r = row;
                while (c >= 0 && c < Grid.COLUMNS && r >= 0 && r < Grid.ROWS)
                {
                    Pawn? p = grid.Pawns[c, r];
                    if (p != null && p.Color == color) count++;
                    else break;
                    c += dc[d];
                    r += dr[d];
                }
                if (count >= required) return true;
            }
            return false;
        }
    }
}