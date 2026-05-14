namespace RPower.Lib.Model
{
    public class StormEvent : GameEvent
    {
        public StormEvent() : base(12) { }
        private static readonly Random Random = new Random(); 
        public override void Execute(Game game)
        {
            Grid g = game.Grid;

            // On choisit une colonne au hasard (0 à 6)
            int targetCol = Random.Next(0, Grid.COLS);

            // On vide toute la colonne (toutes les lignes de 0 à 5)
            for (int r = 0; r < Grid.ROWS; r++)
            {
                g.Set(targetCol, r, null);
            }

        }
    }
}