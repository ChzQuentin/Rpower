namespace RPower.Lib.Model
{
    public class TremblingHandEvent : GameEvent
    {
        /// <summary>
        /// Random instance used to determine the direction of the trembling hand effect, which can cause a player's last move to shift left or right on the grid, potentially altering the game state and strategy.
        /// instance aléatoire utilisée pour déterminer la direction de l'effet de la main tremblante, qui peut faire déplacer le dernier coup d'un joueur vers la gauche ou la droite sur la grille, modifiant potentiellement l'état du jeu et la stratégie.
        /// </summary>
        private static readonly Random random = new Random();

        public TremblingHandEvent() : base(3, 15) { }

        public override void Execute(Game game)
        {
            if (!game.LastMoveColumn.TryGetValue(game.Tour, out Move? lastMove)) return; // Si aucun coup n'a été joué ce tour, on ne fait rien
            int originalColumn = lastMove.YAxis;

            // Ligne occupée la plus haute dans la colonne originale
            int currentRow = -1;
            for (int row = Grid.ROWS - 1; row >= 0; row--)
            {
                if (game.Grid.Pawns[originalColumn, row] != null)
                {
                    currentRow = row;
                    break;
                }
            }
            if (currentRow < 0) return;

            Pawn? pawn = game.Grid.Pawns[originalColumn, currentRow];// Le pion qui a été joué
            if (pawn == null) return;

            int offset = random.Next(0, 2) == 0 ? -1 : 1;
            int targetColumn = originalColumn + offset;

            if (targetColumn < 0 || targetColumn >= Grid.COLUMNS || game.Grid.IsColumnFull(targetColumn))
            {
                int startIndex = random.Next(0, Grid.COLUMNS);
                bool found = false;
                for (int i = 0; i < Grid.COLUMNS; i++)
                {
                    int candidate = (startIndex + i) % Grid.COLUMNS;
                    if (candidate != originalColumn && !game.Grid.IsColumnFull(candidate))
                    {
                        targetColumn = candidate;
                        found = true;
                        break;
                    }
                }
                if (!found) return;// Si aucune colonne valide n'est trouvée, on ne fait rien
            }

            game.Grid.Pawns[originalColumn, currentRow] = null;// Retirer le pion de sa position originale

            int destinationRow = 0;
            while (destinationRow < Grid.ROWS && game.Grid.Pawns[targetColumn, destinationRow] != null)// Trouver la première ligne vide dans la colonne cible
                destinationRow++;

            game.Grid.Pawns[targetColumn, destinationRow] = pawn;// Placer le pion dans la nouvelle colonne
            game.LastMoveColumn[game.Tour] = new Move(lastMove.PlayerName, targetColumn);// Mettre à jour le coup joué pour refléter la nouvelle colonne
        }
    }
}
