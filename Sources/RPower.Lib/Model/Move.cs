using System.Runtime.Serialization;

namespace RPower.Lib.Model
{
    /// <summary>
    /// Class representing a player's move in the game, including the player's name and the column they chose to place their piece in. This class is used for recording moves for replay and analysis purposes.
    /// Classe représentant le mouvement d'un joueur dans le jeu, incluant le nom du joueur et la colonne qu'il a choisie pour placer sa pièce. Cette classe est utilisée pour enregistrer les mouvements pour la relecture et l'analyse.
    /// </summary>
    [DataContract(Name = "move")]
    public class Move
    {
        [DataMember(Name = "playerName", Order = 0)]
        public string PlayerName { get; set; }

        [DataMember(Name = "yAxis", Order = 1)]
        public int YAxis { get; set; }

        public Move(string playerName, int playerChoiceColumn)
        {
            PlayerName = playerName;
            YAxis = playerChoiceColumn;
        }
    }
}
