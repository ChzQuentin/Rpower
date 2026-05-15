using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager pour gérer le comportement des bots,
    /// cette classe pourrait etre amelioree pour inclure des niveaux de difficulte plus avances (minimax, alpha-beta pruning, etc.),
    /// mais pour l'instant elle se contente de verifier les conditions de victoire
    /// </summary>
    public interface IBotManager
    {
        bool HasThreeInRow(Grid grid, Color botColor);
        bool OpponentHasThreeInRow(Grid grid, Color botColor);
        int ChooseColumn(Grid grid, Color botColor);
    }
}
