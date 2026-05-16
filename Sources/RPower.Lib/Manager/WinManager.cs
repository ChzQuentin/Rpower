using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager pour gérer la logique de détermination du gagnant d'une partie, 
    /// permettant de vérifier si un joueur a gagné en alignant un certain nombre de pions sur la grille.
    /// Ce manager est responsable de fournir des méthodes pour vérifier si un joueur a atteint les conditions de victoire
    /// (par exemple, aligner quatre pions consécutifs) et pour déterminer quel joueur est le gagnant d'une partie donnée.
    /// Il peut également inclure des fonctionnalités pour gérer les cas de match nul ou pour fournir des informations supplémentaires sur la victoire
    /// (comme la position des pions alignés).
    /// </summary>
    public class WinManager : IWinManager
    {
        public bool IsWinner(Grid grid)
        {
            return IsWinnerWithCondition(grid, 4);
        }

        public bool IsWinnerWithCondition(Grid grid, int condition)
        {
            for (int x = 0; x < Grid.COLS; x++)
            {
                for (int y = 0; y < Grid.ROWS; y++)
                {
                    Pawn? pawn = grid.Get(x, y);
                    if (pawn == null) continue;
                    if (HasAlignmentAt(grid, x, y, condition, pawn.Color)) return true;
                }
            }
            return false;
        }

        private static bool HasAlignmentAt(Grid grid, int x, int y, int condition, Color color)
        {
            return CheckDirection(grid, x, y, 1, 0, condition, color)
                || CheckDirection(grid, x, y, 0, 1, condition, color)
                || CheckDirection(grid, x, y, 1, 1, condition, color)
                || CheckDirection(grid, x, y, -1, 1, condition, color);
        }

        private static bool CheckDirection(Grid grid, int x, int y, int dx, int dy, int required, Color color)
        {
            int count = 0;
            int cx = x, cy = y;
            while (cx >= 0 && cx < Grid.COLS && cy >= 0 && cy < Grid.ROWS)
            {
                Pawn? p = grid.Get(cx, cy);
                if (p != null && p.Color == color) count++;
                else break;
                cx += dx;
                cy += dy;
            }
            return count >= required;
        }

        public Player? GetWinner(Game game)
        {
            return GetWinnerWithCondition(game, game.WinningCondition);
        }

        public Player? GetWinnerWithCondition(Game game, int condition)
        {
            Grid grid = game.Grid;
            foreach (Player player in game.Players)
            {
                if (PlayerHasWon(grid, player, condition))
                    return player;
            }
            return null;
        }

        private static bool PlayerHasWon(Grid grid, Player player, int condition)
        {
            for (int x = 0; x < Grid.COLS; x++)
            {
                for (int y = 0; y < Grid.ROWS; y++)
                {
                    Pawn? pawn = grid.Get(x, y);
                    if (pawn == null || pawn.Color != player.Color) continue;
                    if (HasAlignmentAt(grid, x, y, condition, pawn.Color)) return true;
                }
            }
            return false;
        }
    }
}
