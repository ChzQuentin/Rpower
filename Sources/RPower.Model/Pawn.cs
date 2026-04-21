using System;

namespace RPower.Model
{
    public class Pawn
    {
        public Color Color
        {
            get;
            set;
        }
        public Pawn(Color c)
        {
            this.Color = c;
        }
    }
}
