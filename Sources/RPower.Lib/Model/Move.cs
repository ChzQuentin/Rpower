namespace RPower.Lib.Model
{
    /// <summary>
    /// Model pour représenter un mouvement effectué par un joueur pendant une partie,
    /// </summary>
    public class Move
    {
        public  string PlayerName;
        
        public  int Yaxis { get; set; }

        public Move(string playerName, int playerChoiceColumn, int turnNumber = 0)
        {
            PlayerName = playerName;
           
            Yaxis = playerChoiceColumn;
        }
    }
}