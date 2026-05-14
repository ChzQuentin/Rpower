namespace RPower.Lib.Model
{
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