using System.Runtime.Serialization;

namespace RPower.Lib.Model
{
    /// <summary>
    /// Represents a player in the game, including their name, color, and whether they are a bot or a human player.
    /// Represents un joueur dans le jeu, y compris son nom, sa couleur et s'il est un bot ou un joueur humain.
    /// </summary>
    [DataContract(Name = "player")]
    public class Player
    {
        [DataMember(Name = "name", Order = 0)]
        public string Name { get; set; }

        [DataMember(Name = "color", Order = 1)]
        public Color Color { get; set; }

        [DataMember(Name = "isBot", Order = 2)]
        public bool IsBot { get; set; }

        public Player(string name, Color color, bool isBot = false)
        {
            Name = name;
            Color = color;
            IsBot = isBot;
        }
    }
}
