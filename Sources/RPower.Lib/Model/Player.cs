namespace RPower.Lib.Model
{
    public class Player
    {
        public string Name { get; set; }
        public Color Color { get; set; }
        public bool IsBot { get; set; }

        public Player(string name, Color color, bool isBot = false)
        {
            Name = name;
            Color = color;
            IsBot = isBot;
        }
    }
}
