namespace RPower.Lib.Model
{
    public class FatigueEvent : GameEvent
    {
        public FatigueEvent() : base(8, 10) { }

        public override void Execute(Game game)
        {
            if (!game.LastMoveColumn.TryGetValue(game.Tour, out Move? lastMove)) return;
            int col = lastMove.YAxis;
            if (col < 0 || col >= Grid.COLUMNS) return;

            // Ligne occupée la plus haute = retire le pion posé ce tour
            for (int row = Grid.ROWS - 1; row >= 0; row--)
            {
                if (game.Grid.Pawns[col, row] != null)
                {
                    game.Grid.Pawns[col, row] = null;
                    game.LastMoveColumn[game.Tour] = new Move(lastMove.PlayerName, -1);
                    return;
                }
            }
        }
    }
}
