namespace RPower.Lib.Model
{
    /// <summary>
    /// Model pour représenter un mouvement effectué par un joueur pendant une partie,
    /// </summary>
    public class Move
    {
        public readonly string PlayerName;
        public readonly int TurnNumber;
        public readonly int PlayerChoiceColumn;

        public Move(string playerName, int playerChoiceColumn, int turnNumber = 0)
        {
            PlayerName = playerName;
            TurnNumber = turnNumber;
            PlayerChoiceColumn = playerChoiceColumn;
        }
    }
}