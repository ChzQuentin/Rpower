namespace RPower.Lib.Model
{
    public class Pawn
    {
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

        public Pawn(Color c)
        {
            Color = c;
        }
    }
}