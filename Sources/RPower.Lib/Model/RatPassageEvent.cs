namespace RPower.Lib.Model
{
    public class RatPassageEvent : GameEvent
    {
        /// <summary>
        /// Random instance for selecting random grid positions to be affected by the rat passage event, which can eat pawns and scar the grid. This instance is shared across all instances of RatPassageEvent to ensure randomness and avoid issues with multiple instances creating their own Random objects.
        /// Instance random pour sélectionner des positions de grille aléatoires à affecter par l'événement de passage de rat, qui peut manger des pions et marquer la grille. Cette instance est partagée entre toutes les instances de RatPassageEvent pour assurer l'aléatoire et éviter les problèmes liés à la création de plusieurs objets Random par différentes instances.
        /// </summary>
        private static readonly Random random = new Random();

        public RatPassageEvent() : base("Rat Passage", 14) {}

        public override void Execute(Game game)
        {
            int pawnsToEat = random.Next(1, 4);
            int pawnsEaten = 0;
            int maxAttempts = 30;
            int attempts = 0;

            while (pawnsEaten < pawnsToEat && attempts < maxAttempts)
            {
                int col = random.Next(0, Grid.COLUMNS);
                int row = random.Next(0, Grid.ROWS);

                if (game.Grid.Pawns[col, row] != null)
                {
                    game.Grid.Pawns[col, row] = null;
                    game.Grid.ScarredPawns[col, row] = true;
                    pawnsEaten++;
                }
                attempts++;
            }
        }
    }
}
