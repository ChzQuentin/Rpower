namespace RPower.Lib.Model
{
    public class Move
    {
        public readonly string PlayerName;
        public readonly int TAxis;
        public readonly int PlayerChoiceColumn;

        public Move(string playerName, int playerChoiceColumn)
        {
            PlayerName = playerName;
           
            PlayerChoiceColumn = playerChoiceColumn;
        }
    }
}