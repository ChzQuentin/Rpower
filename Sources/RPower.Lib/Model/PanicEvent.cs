namespace RPower.Lib.Model
{
    /// <summary>
    /// Model pour représenter un événement de panique dans le jeu, qui se déclenche lorsque le joueur choisit de jouer dans la colonne centrale de la grille.
    /// </summary>
    public class PanicEvent : GameEvent
    {


        public PanicEvent() : base(7) { }

        public override void Execute(Game game)
        {
            const int centralColumn = 3;
            int chosenCol = game.LastMoveColumn;

            if (chosenCol != centralColumn)
            {
                return;
            }
            for (int i = 0; i < Grid.COLS; i++) 
            {
                if (i != centralColumn && game.Grid.Get(i, Grid.ROWS - 1) == null)
                {
                    game.LastMoveColumn = i;
                    return;
                }
            }


        }
           





            
    }
}