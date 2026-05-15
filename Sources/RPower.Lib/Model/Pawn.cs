namespace RPower.Lib.Model
{
    /// <summary>
    /// Model représentant un pion dans le jeu de Puissance 4, caractérisé par sa couleur (jaune ou rouge).
    /// </summary>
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