namespace RPower.Lib.Model
{
    public class Move
    {
        public string PlayerName { get; set; }
        public int YAxis { get; set; }

        public Move(string playerName, int playerChoiceColumn)
        {
            PlayerName = playerName;
            YAxis = playerChoiceColumn;
        }
    }
}
