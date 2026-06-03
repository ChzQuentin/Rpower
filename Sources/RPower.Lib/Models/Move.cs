using System.Runtime.Serialization;

namespace RPower.Lib.Models
{
    /// <summary>
    /// Class representing a player's move in the game, including the player's name and the column they chose to place their piece in. This class is used for recording moves for replay and analysis purposes.
    /// </summary>
    [DataContract(Name = "move")]
    public class Move
    {
        [DataMember(Name = "playerName", Order = 0)]
        public string PlayerName { get; set; }

        [DataMember(Name = "yAxis", Order = 1)]
        public int YAxis { get; set; }

        public Move(string playerName, int playerChoiceColumn)
        {
            PlayerName = playerName;
            YAxis = playerChoiceColumn;
        }
    }
}