using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager pour gérer le comportement des bots,
    /// cette classe pourrait etre amelioree pour inclure des niveaux de difficulte plus avances (minimax, alpha-beta pruning, etc.),
    /// mais pour l'instant elle se contente de verifier les conditions de victoire et de bloquer les menaces immediates.
    /// </summary>
    public class BotManager : IBotManager
    {
        private static readonly Random random = new Random();

        public bool HasThreeInRow(Grid grid, Color botColor)
            => CountMax(grid, botColor) >= 3;

        public bool OpponentHasThreeInRow(Grid grid, Color botColor)
        {
            Color opponent = botColor == Color.RED ? Color.YELLOW : Color.RED;
            return CountMax(grid, opponent) >= 3;
        }

        public int ChooseColumn(Grid grid, Color botColor)
        {
            int? win = FindWinningMove(grid, botColor);
            if (win.HasValue) return win.Value;

            Color opponent = botColor == Color.RED ? Color.YELLOW : Color.RED;
            int? block = FindWinningMove(grid, opponent);
            if (block.HasValue) return block.Value;

            return RandomColumn(grid);
        }

    }

        
}