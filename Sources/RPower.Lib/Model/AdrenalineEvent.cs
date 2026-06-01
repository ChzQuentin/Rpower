namespace RPower.Lib.Model
{
    public class AdrenalineEvent : GameEvent
    {
        /// <summary>
        /// Event that allows the current player to immediately place an additional pawn in the same column as their last move, simulating a surge of adrenaline that gives them an extra turn. This event can only be triggered once per game and provides a strategic advantage by allowing the player to potentially create a winning alignment or block an opponent's move.
        /// Evenement qui permet au joueur courant de placer immédiatement un pion supplémentaire dans la même colonne que son dernier coup, simulant une montée d'adrénaline qui lui donne un tour supplémentaire. Cet événement ne peut être déclenché qu'une seule fois par partie et offre un avantage stratégique en permettant au joueur de potentiellement créer un alignement gagnant ou de bloquer un coup de l'adversaire.
        /// </summary>
        public AdrenalineEvent() : base("Adrenaline", 10) {}

        public override void Execute(Game game)
        {
            if (!game.Moves.TryGetValue(game.Tour, out Move? lastMove)) return;
            int col = lastMove.YAxis;
            if (col < 0 || col >= Grid.COLUMNS) return;

            //  First, find the lowest empty row in the column of the last move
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
