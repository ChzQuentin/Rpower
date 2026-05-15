namespace RPower.Lib.Model
{
    /// <summary>
    /// model représentant un joueur dans le jeu, avec des propriétés pour le nom du joueur,
    /// sa couleur (jaune ou rouge), et une indication de s'il s'agit d'un bot ou d'un joueur humain.
    /// </summary>
    public class Player
    {
        public string Name { get; set; }

        public Color Color
        {
            get;
            set
            {
                if (value != Color.YELLOW && value != Color.RED)
                    throw new ArgumentException("Color not valid");
                field = value;
            }
        }

        public bool IsBot { get; set; }

        public Player(string name, Color color, bool isBot = false)
        {
            Name = name;
            Color = color;
            IsBot = isBot;
        }
    }
}