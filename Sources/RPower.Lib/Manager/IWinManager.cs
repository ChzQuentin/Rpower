using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Interface for managing the logic to determine if a player has won the game, including checking the grid for winning conditions and retrieving the winner's name based on the game state.
    /// Interface pour gérer la logique de détermination si un joueur a gagné le jeu, y compris vérifier la grille pour les conditions de victoire et récupérer le nom du gagnant en fonction de l'état du jeu.
    /// </summary>
    public interface IWinManager
    {
        bool IsWinner(Grid grid);
        string GetWinnerName(Game game);
    }
}
