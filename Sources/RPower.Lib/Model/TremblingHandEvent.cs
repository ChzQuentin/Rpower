namespace RPower.Lib.Model
{
    /// <summary>
    /// modele d'événement de "main tremblante" qui modifie la colonne choisie par le joueur de manière aléatoire,
    /// </summary>
    public class TremblingHandEvent : GameEvent
    {
        private static readonly Random random = new Random();
        public TremblingHandEvent() : base(15) { }

        public override void Execute(Game game)
        {
            Grid g = game.Grid;
            int colonneInitiale = game.LastMoveColumn;

            int decalage;
            if (random.Next(0, 2) == 0)
            {
                decalage = -1; 
            }
            else
            {
                decalage = 1;  
            }

            int nouvelleColonne = colonneInitiale + decalage;

            if (nouvelleColonne < 0 || nouvelleColonne >= Grid.COLS || g.IsColumnFull(nouvelleColonne))
            {
          
                int pointDeDepart = random.Next(0, Grid.COLS);
                for (int i = 0; i < Grid.COLS; i++)
                {
                    int c = (pointDeDepart + i) % Grid.COLS;
                    if (!g.IsColumnFull(c))
                    {
                        nouvelleColonne = c;
                        break; 
                    }
                }


            }
            game.LastMoveColumn = nouvelleColonne;
        }
    }
}

