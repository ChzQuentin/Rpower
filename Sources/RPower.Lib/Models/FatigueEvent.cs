namespace RPower.Lib.Models
{
    /// <summary>
    /// Game event that causes player fatigue, canceling the current move and effectively skipping the player's turn.
    /// The pawn placed during the current turn is removed from the board.
    /// </summary>
    public class FatigueEvent : GameEvent
    {
        public FatigueEvent() : base("Fatigue", 10) {}

        public override void Execute(Game game)
        {
            if (game.Turn < 0 || game.Turn >= game.Moves.Length) return;

            int col = game.Moves[game.Turn].YAxis;

            if (col < 0 || col >= Grid.COLUMNS) return;

            // Highest occupied line, remove the pawn placed this turn
            for (int row = Grid.ROWS - 1; row >= 0; row--)
            {
                if (game.Grid.Pawns[col, row] != null)
                {
                    game.Grid.Pawns[col, row] = null;
                    game.Moves[game.Turn] = new Move(game.Moves[game.Turn].PlayerName, -1);
                    return;
                }
            }
        }
    }
}