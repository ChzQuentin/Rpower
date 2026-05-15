namespace RPower.Lib.Model
{
    /// <summary>
    /// Model pour représenter un mouvement effectué par un joueur pendant une partie,
    /// </summary>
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