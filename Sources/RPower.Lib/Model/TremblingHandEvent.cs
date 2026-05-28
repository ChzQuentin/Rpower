using RPower.Lib.Manager;

namespace RPower.Lib.Model
{
    /// <summary>
    /// Événement "main tremblante" : déplace le pion qui vient d'être posé
    /// vers une colonne adjacente (±1). Si la colonne adjacente est invalide
    /// ou pleine, cherche la première colonne disponible.
    /// </summary>
    public class TremblingHandEvent : GameEvent
    {
        private static readonly Random random = new Random();
        private static readonly GridManager _gridManager = new GridManager();

        public TremblingHandEvent() : base(15,3) { }

        public override void Execute(Game game)
        {
            Grid g = game.Grid;
            int colonneInitiale = game.LastMoveColumn;

            // Récupère le pion posé ce tour (row la plus haute occupée = FindFirstEmptyRow - 1)
            int rowActuelle = _gridManager.FindFirstEmptyRow(g, colonneInitiale) - 1;
            if (rowActuelle < 0) return;

            Pawn? pion = g.Get(colonneInitiale, rowActuelle);
            if (pion == null) return;

            // Choisit la colonne de destination (±1)
            int decalage = random.Next(0, 2) == 0 ? -1 : 1;
            int nouvelleColonne = colonneInitiale + decalage;

            // Si la colonne cible est invalide ou pleine, cherche la première disponible
            if (nouvelleColonne < 0 || nouvelleColonne >= Grid.COLS || g.IsColumnFull(nouvelleColonne))
            {
                int pointDeDepart = random.Next(0, Grid.COLS);
                bool trouve = false;
                for (int i = 0; i < Grid.COLS; i++)
                {
                    int c = (pointDeDepart + i) % Grid.COLS;
                    if (c != colonneInitiale && !g.IsColumnFull(c))
                    {
                        nouvelleColonne = c;
                        trouve = true;
                        break;
                    }
                }
                if (!trouve) return; // Grille pleine, rien à faire
            }

            // Retire le pion de la colonne initiale
            g.Set(colonneInitiale, rowActuelle, null);

            // Place le pion en bas de la nouvelle colonne
            int nouvelleRow = _gridManager.FindFirstEmptyRow(g, nouvelleColonne);
            g.Set(nouvelleColonne, nouvelleRow, pion);

            game.LastMoveColumn = nouvelleColonne;
        }
    }
}