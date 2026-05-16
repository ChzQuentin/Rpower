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
    public interface IWinManager
    {
        bool IsWinner(Grid grid);
        bool IsWinnerWithCondition(Grid grid, int condition);
        Player? GetWinner(Game game);
        Player? GetWinnerWithCondition(Game game, int condition);
    }
}
