using System.Runtime.Serialization;

namespace RPower.Lib.Model
{
    /// <summary>
    /// Represents a pawn in the game, which has a color and can be placed on the grid. The Pawn class is used to represent the pieces that players place on the grid during the game.
    /// Represente un pion dans le jeu, qui a une couleur et peut être placé sur la grille. La classe Pawn est utilisée pour représenter les pièces que les joueurs placent sur la grille pendant le jeu.
    /// </summary>
    [DataContract(Name = "pawn")]
    public class Pawn
    {
        [DataMember(Name = "color", Order = 0)]
        public Color Color { get; set; }

        public Pawn(Color color)
        {
            Color = color;
        }
    }
}
