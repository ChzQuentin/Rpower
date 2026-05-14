using RPower.Lib.Events;
namespace RPower.Lib.Model
{
    public class AdrenalineEvent : GameEvent
    {


        public AdrenalineEvent() : base(10) { }








        public override void Execute(Game game)
        {
            int col = game.LastMoveColumn;
            if (col < 0 || col >= Grid.COLS) return;

            // On cherche la ligne vide au dessus du pion qui vient d'être posé
            int row = 0;
            while (row < Grid.ROWS && game.Grid.Get(col, row) != null)
            {
                row++;
            }

            Player p = game.GetCurrentPlayerObject();
            if (row < Grid.ROWS && p != null)
            {
                game.Grid.Set(col, row, new Pawn(p.Color));
            }
        }
    }
}
    
