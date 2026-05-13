namespace RPower.Lib.Model
{
    public class AdrenalineEvent : GameEvent
    {
        public override int Weight => 9;

        private Pawn? PlayerPawn { get; set; }

        public override void Trigger(string s) { }

        public void SetPlayerPawn(Pawn pawn)
        {
            PlayerPawn = pawn;
        }

        public int Execute(Grid g, int playerChoiceColumn)
        {
            if (playerChoiceColumn < 0 || playerChoiceColumn >= Grid.COLS) return playerChoiceColumn;

            int row = 0;
            while (row < Grid.ROWS && g.Get(playerChoiceColumn, row) != null)
                row++;

            if (row < Grid.ROWS && PlayerPawn != null)
                g.Set(playerChoiceColumn, row, new Pawn(PlayerPawn.Color));

            return playerChoiceColumn;
        }
    }
}