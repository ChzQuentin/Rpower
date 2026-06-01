namespace RPower.Lib.Model
{
    public class PanicEvent : GameEvent
    {
        /// <summary>
        /// Event that causes the player to panic, forcing them to move their last placed pawn from the central column to a random non-central column if they placed it in the central column. This event adds an element of unpredictability and can disrupt the player's strategy if they rely on controlling the central column.
        /// Evenement qui fait paniquer le joueur, le forçant à déplacer son dernier pion placé de la colonne centrale vers une colonne non centrale aléatoire s'il l'a placé dans la colonne centrale. Cet événement ajoute un élément d'imprévisibilité et peut perturber la stratégie du joueur s'il compte sur le contrôle de la colonne centrale.
        /// </summary>
        public PanicEvent() : base(1, 10) { }

        public override void Execute(Game game)
        {
            if (!game.LastMoveColumn.TryGetValue(game.Tour, out Move? lastMove)) return;
            int chosenColumn = lastMove.YAxis;
            const int centralColumn = 3;

            if (chosenColumn != centralColumn) return;

            // Trouve la ligne occupée la plus haute dans la colonne centrale
            int currentRow = -1;
            for (int row = Grid.ROWS - 1; row >= 0; row--)
            {
                if (game.Grid.Pawns[chosenColumn, row] != null)
                {
                    currentRow = row;
                    break;
                }
            }
            if (currentRow < 0) return;

            Pawn? pawn = game.Grid.Pawns[chosenColumn, currentRow];
            if (pawn == null) return;

            for (int targetColumn = 0; targetColumn < Grid.COLUMNS; targetColumn++)
            {
                if (targetColumn == centralColumn) continue;
                if (game.Grid.IsColumnFull(targetColumn)) continue;

                game.Grid.Pawns[chosenColumn, currentRow] = null;

                int destinationRow = 0;
                while (destinationRow < Grid.ROWS && game.Grid.Pawns[targetColumn, destinationRow] != null)
                    destinationRow++;

                game.Grid.Pawns[targetColumn, destinationRow] = pawn;
                game.LastMoveColumn[game.Tour] = new Move(lastMove.PlayerName, targetColumn);
                return;
            }
        }
    }
}
