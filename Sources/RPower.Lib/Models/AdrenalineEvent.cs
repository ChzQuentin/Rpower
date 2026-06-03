namespace RPower.Lib.Models
{
    public class AdrenalineEvent : GameEvent
    {
        /// <summary>
        /// Event that allows the current player to immediately place an additional pawn in the same column as their last move, simulating a surge of adrenaline that gives them an extra turn. This event can only be triggered once per game and provides a strategic advantage by allowing the player to potentially create a winning alignment or block an opponent's move.
        /// </summary>
        public AdrenalineEvent() : base("Adrenaline", 10) {}

        public override void Execute(Game game)
        {
            if (game.Turn < 0 || game.Turn >= game.Moves.Length) return;

            int col = game.Moves[game.Turn].YAxis;

            if (col < 0 || col >= Grid.COLUMNS) return;

            // Find the lowest empty row in the column of the last move
            int emptyRow = 0;
            while (emptyRow < Grid.ROWS && game.Grid.Pawns[col, emptyRow] != null)
                emptyRow++;

            if (emptyRow >= Grid.ROWS) return;

            // Current player is the one who made the last move, so we need to find them in the list of players
            Player? currentPlayer = null;
            foreach (Player p in game.Players)
                if (p.Name == game.CurrentPlayerName) { currentPlayer = p; break; }

            if (currentPlayer == null) return;

            game.Grid.Pawns[col, emptyRow] = new Pawn(currentPlayer.Color);
        }
    }
}