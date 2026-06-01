using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager for determining the winner of the game, including checking the grid for winning conditions and retrieving the winner's name based on the game state.
    /// Manager pour déterminer le gagnant du jeu, y compris vérifier la grille pour les conditions de victoire et récupérer le nom du gagnant en fonction de l'état du jeu.
    /// </summary>
    public class WinManager : IWinManager
    {
        public bool IsWinner(Grid grid)
        {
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
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    Pawn? pawn = game.Grid.Pawns[col, row];
                    if (pawn == null) continue;
                    if (CheckAlignment(game.Grid, col, row, 4, pawn.Color))
                    {
                        foreach (Player player in game.Players)
                            if (player.Color == pawn.Color) return player.Name;
                    }
                }
            }
            return string.Empty;
        }

        private static bool CheckAlignment(Grid grid, int col, int row, int required, Color color)
        {
            int[] dc = { 1, 0, 1,  1 };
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
