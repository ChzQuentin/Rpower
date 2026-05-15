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
            for (int x = 0; x < Grid.COLS; x++)
            {
                for (int y = 0; y < Grid.ROWS; y++)
                {
                    Pawn? pawn = grid.Get(x, y);
                    if (pawn == null) continue;

                    if (x + 3 < Grid.COLS &&
                        grid.Get(x + 1, y)?.Color == pawn.Color && grid.Get(x + 2, y)?.Color == pawn.Color && grid.Get(x + 3, y)?.Color == pawn.Color)
                        return true;

                    if (y + 3 < Grid.ROWS &&
                        grid.Get(x, y + 1)?.Color == pawn.Color && grid.Get(x, y + 2)?.Color == pawn.Color && grid.Get(x, y + 3)?.Color == pawn.Color)
                        return true;

                    if (x + 3 < Grid.COLS && y + 3 < Grid.ROWS &&
                        grid.Get(x + 1, y + 1)?.Color == pawn.Color && grid.Get(x + 2, y + 2)?.Color == pawn.Color && grid.Get(x + 3, y + 3)?.Color == pawn.Color)
                        return true;

                    if (x - 3 >= 0 && y + 3 < Grid.ROWS &&
                        grid.Get(x - 1, y + 1)?.Color == pawn.Color && grid.Get(x - 2, y + 2)?.Color == pawn.Color && grid.Get(x - 3, y + 3)?.Color == pawn.Color)
                        return true;
                }
            }
            return false;
        }

        public Player? GetWinner(Game game)
        {
            Grid grid = game.Grid;
            foreach (Player player in game.Players)
            {
                for (int x = 0; x < Grid.COLS; x++)
                {
                    for (int y = 0; y < Grid.ROWS; y++)
                    {
                        Pawn? pawn = grid.Get(x, y);
                        if (pawn == null || pawn.Color != player.Color) continue;

                        if (x + 3 < Grid.COLS &&
                            grid.Get(x + 1, y)?.Color == pawn.Color && grid.Get(x + 2, y)?.Color == pawn.Color && grid.Get(x + 3, y)?.Color == pawn.Color)
                            return player;

                        if (y + 3 < Grid.ROWS &&
                            grid.Get(x, y + 1)?.Color == pawn.Color && grid.Get(x, y + 2)?.Color == pawn.Color && grid.Get(x, y + 3)?.Color == pawn.Color)
                            return player;

                        if (x + 3 < Grid.COLS && y + 3 < Grid.ROWS &&
                            grid.Get(x + 1, y + 1)?.Color == pawn.Color && grid.Get(x + 2, y + 2)?.Color == pawn.Color && grid.Get(x + 3, y + 3)?.Color == pawn.Color)
                            return player;

                        if (x - 3 >= 0 && y + 3 < Grid.ROWS && grid.Get(x - 1, y + 1)?.Color == pawn.Color && grid.Get(x - 2, y + 2)?.Color == pawn.Color && grid.Get(x - 3, y + 3)?.Color == pawn.Color)
                            return player;
                    }
                }
            }
            return null;
        }
    }
}
