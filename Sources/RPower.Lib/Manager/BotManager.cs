using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manages the bot's decision-making and strategy for playing the game, including checking for winning conditions and choosing moves.
    /// manage les décisions et la stratégie du bot pour jouer le jeu, y compris vérifier les conditions de victoire et choisir les coups.
    /// </summary>
    public class BotManager : IBotManager
    {
        // Random instance for choosing random moves when necessary.
        private static readonly Random random = new Random();

        // Checks if the bot has three in a row on the grid for its color.
        public bool HasThreeInRow(Grid grid, Color botColor)
        {
            return CountMax(grid, botColor) >= 3;
        }

        // Checks if the opponent has three in a row on the grid for the opponent's color.
        public bool OpponentHasThreeInRow(Grid grid, Color botColor)
        {
            Color opponentColor = botColor == Color.RED ? Color.YELLOW : Color.RED;
            return CountMax(grid, opponentColor) >= 3;
        }

        // Chooses the best column for the bot to play based on the current grid state and the bot's color.
        public int ChooseColumn(Grid grid, Color botColor)
        {
            // Priorité 1 : coup gagnant
            int? winningColumn = FindWinningColumn(grid, botColor);
            if (winningColumn.HasValue) return winningColumn.Value;

            // Priorité 2 : bloquer l'adversaire
            Color opponentColor = botColor == Color.RED ? Color.YELLOW : Color.RED;
            int? blockingColumn = FindWinningColumn(grid, opponentColor);
            if (blockingColumn.HasValue) return blockingColumn.Value;

            // Priorité 3 : colonne aléatoire disponible
            List<int> available = new List<int>();
            for (int col = 0; col < Grid.COLUMNS; col++)
                if (!grid.IsColumnFull(col)) available.Add(col);

            if (available.Count == 0) return 0;
            return available[random.Next(available.Count)];
        }

        // Helper method to count the maximum number of consecutive pawns of a given color in any direction on the grid.
        private static int CountMax(Grid grid, Color color)
        {
            int maxCount = 0;
            int[] dc = { 1, 0, 1,  1 };
            int[] dr = { 0, 1, 1, -1 };

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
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
                        if (count > maxCount) maxCount = count;
                    }
                }
            }
            return maxCount;
        }

        // Helper method to check if placing a pawn of the given color in any column would result in a win for that color.
        private static int? FindWinningColumn(Grid grid, Color color)
        {
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                if (grid.IsColumnFull(col)) continue;

                int row = 0;
                while (row < Grid.ROWS && grid.Pawns[col, row] != null) row++;

                grid.Pawns[col, row] = new Pawn(color);
                bool wins = CheckAlignment(grid, col, row, 4, color);
                grid.Pawns[col, row] = null;

                if (wins) return col;
            }
            return null;
        }

        // Helper method to check if there are at least 'required' consecutive pawns of the given color in any direction starting from the specified column and row.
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
                c = col - dc[d]; r = row - dr[d];
                while (c >= 0 && c < Grid.COLUMNS && r >= 0 && r < Grid.ROWS)
                {
                    Pawn? p = grid.Pawns[c, r];
                    if (p != null && p.Color == color) count++;
                    else break;
                    c -= dc[d];
                    r -= dr[d];
                }
                if (count >= required) return true;
            }
            return false;
        }
    }
}
