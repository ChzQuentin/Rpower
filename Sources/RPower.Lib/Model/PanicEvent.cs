using RPower.Lib.Manager;

namespace RPower.Lib.Model
{
    /// <summary>
    /// Événement Panic : si le joueur vient de poser dans la colonne centrale (3),
    /// déplace le pion vers la première colonne non-centrale disponible.
    /// </summary>
    public class PanicEvent : GameEvent
    {
        private static readonly GridManager _gridManager = new GridManager();

        public PanicEvent() : base(10,1) { }

        public override void Execute(Game game)
        {
            const int centralColumn = 3;
            int chosenCol = game.LastMoveColumn;

            if (chosenCol != centralColumn) return;

            // Récupère le pion posé ce tour
            int rowActuelle = _gridManager.FindFirstEmptyRow(game.Grid, chosenCol) - 1;
            if (rowActuelle < 0) return;

            Pawn? pion = game.Grid.Get(chosenCol, rowActuelle);
            if (pion == null) return;

            // Cherche une colonne non-centrale disponible
            for (int i = 0; i < Grid.COLS; i++)
            {
                if (i != centralColumn && !game.Grid.IsColumnFull(i))
                {
                    // Retire le pion de la colonne centrale
                    game.Grid.Set(chosenCol, rowActuelle, null);

                    // Place le pion en bas de la nouvelle colonne
                    int nouvelleRow = _gridManager.FindFirstEmptyRow(game.Grid, i);
                    game.Grid.Set(i, nouvelleRow, pion);

                    game.LastMoveColumn = i;
                    return;
                }
            }
        }
    }
}