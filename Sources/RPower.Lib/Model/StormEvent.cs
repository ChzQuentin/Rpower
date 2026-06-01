namespace RPower.Lib.Model
{
    public class StormEvent : GameEvent
    {
        /// <summary>
        /// Random instance for selecting a random column to strike with the storm event, ensuring that the same random sequence is used across all instances of the StormEvent class.
        /// Instance aléatoire pour sélectionner une colonne aléatoire à frapper avec l'événement de tempête, garantissant que la même séquence aléatoire est utilisée pour toutes les instances de la classe StormEvent.
        /// </summary>
        private static readonly Random random = new Random();

        public StormEvent() : base("Storm", 12) {}

        public override void Execute(Game game)
        {
            int targetColumn = random.Next(0, Grid.COLUMNS);

            for (int row = 0; row < Grid.ROWS; row++)
            {
                if (game.Grid.Pawns[targetColumn, row] != null)
                {
                    game.Grid.Pawns[targetColumn, row] = null;
                    game.Grid.ScarredPawns[targetColumn, row] = true;
                }
            }
        }
    }
}
