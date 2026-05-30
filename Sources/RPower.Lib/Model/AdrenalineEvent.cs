namespace RPower.Lib.Model
{
    public class AdrenalineEvent : GameEvent
    {
        public AdrenalineEvent() : base(2, 10) { }

        public override void Execute(Game game)
        {
            if (!game.LastMoveColumn.TryGetValue(game.Tour, out Move? lastMove)) return;
            int col = lastMove.YAxis;
            if (col < 0 || col >= Grid.COLUMNS) return;

            // Première ligne vide dans la colonne
            int emptyRow = 0;
            while (emptyRow < Grid.ROWS && game.Grid.Get(col, emptyRow) != null)
                emptyRow++;

            if (emptyRow >= Grid.ROWS) return;

            // Joueur courant
            Player? currentPlayer = null;
            foreach (Player p in game.Players)
                if (p.Name == game.CurrentPlayerName) { currentPlayer = p; break; }

            if (currentPlayer == null) return;

            game.Grid.Set(col, emptyRow, new Pawn(currentPlayer.Color));
        }
    }
}
