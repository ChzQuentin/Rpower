namespace RPower.Lib.Model
{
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