using System;

namespace RPower.Model
{
    public class Player
    {
        public string Name
        {
            get;
            set;
        }
        public Color Color
        {
            get;
            set;
        }
        public Player(string n, Color c)
        {
            this.Name = n;
            this.Color = c;
        }
    }
}
