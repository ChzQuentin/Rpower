using RPower.Lib.Manager;

namespace RPower.Lib.Model
{
    /// <summary>
    /// Événement Fatigue : retire le pion que le joueur vient de poser,
    /// comme s'il avait raté son tour.
    /// </summary>
    public class FatigueEvent : GameEvent
    {
        private static readonly GridManager _gridManager = new GridManager();

        public FatigueEvent() : base(10,8) { }

        public override void Execute(Game game)
        {
            int col = game.LastMoveColumn;
            if (col < 0 || col >= Grid.COLS) return;

            // Retire le pion posé ce tour (dernière ligne occupée = FindFirstEmptyRow - 1)
            int row = _gridManager.FindFirstEmptyRow(game.Grid, col) - 1;
            if (row < 0) return;

            game.Grid.Set(col, row, null);
            game.LastMoveColumn = -1;
        }
    }
}