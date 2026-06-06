using System.Runtime.Serialization;

namespace RPower.Lib.Models
{
    [DataContract(Name = "playerScore")]
    public class PlayerScore
    {
        [DataMember(Name = "name", Order = 0)]
        public string Name { get; set; }

        [DataMember(Name = "points", Order = 1)]
        public int Points { get; set; }

        public PlayerScore(string name, int points)
        {
            Name = name;
            Points = points;
        }
    }
}