namespace RPower.Lib.Model
{
    public class UnstableFloorEvent : GameEvent
    {
        /// <summary>
        /// Random instance for selecting a random column to affect with the unstable floor event, which causes the pieces in that column to shift down and the top piece to be removed, simulating an unstable floor effect in the game.
        /// Instance aléatoire pour sélectionner une colonne aléatoire à affecter avec l'événement de sol instable, qui fait que les pièces de cette colonne se déplacent vers le bas et que la pièce du haut est supprimée, simulant un effet de sol instable dans le jeu.
        /// </summary>
        private static readonly Random random = new Random();

        public UnstableFloorEvent() : base("Unstable Floor", 14) {}

        public override void Execute(Game game)
        {
            int targetColumn = random.Next(0, Grid.COLUMNS);

            if (game.Grid.Pawns[targetColumn, 0] != null) game.Grid.ScarredPawns[targetColumn, 0] = true;

            for (int row = 0; row < Grid.ROWS - 1; row++)
                game.Grid.Pawns[targetColumn, row] = game.Grid.Pawns[targetColumn, row + 1];

            game.Grid.Pawns[targetColumn, Grid.ROWS - 1] = null;
        }
    }
}
