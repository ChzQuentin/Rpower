using RPower.Lib.Events;
namespace RPower.Lib.Model
{
    /// <summary>
    /// Modelise l'événement d'adrénaline, qui se déclenche avec une probabilité de 10% après un mouvement.
    /// Lorsqu'il est exécuté, il ajoute un pion supplémentaire de la couleur du joueur actuel dans la même colonne que le dernier mouvement,
    /// mais à la ligne immédiatement au-dessus du pion récemment placé. Si cette ligne est déjà occupée ou si la colonne est invalide,
    /// l'événement n'a aucun effet.
    /// Cet événement peut potentiellement changer la dynamique du jeu en offrant une opportunité supplémentaire
    /// pour le joueur actuel de gagner ou de bloquer son adversaire.
    /// </summary>
    public class AdrenalineEvent : GameEvent
    {


        public AdrenalineEvent() : base(10) { }

        public override void Execute(Game game)
        {
            int col = game.LastMoveColumn;
            if (col < 0 || col >= Grid.COLS) return;

            // On cherche la ligne vide au dessus du pion qui vient d'être posé
            int row = 0;
            while (row < Grid.ROWS && game.Grid.Get(col, row) != null)
            {
                row++;
            }

            Player p = game.GetCurrentPlayerObject();
            if (row < Grid.ROWS && p != null)
            {
                game.Grid.Set(col, row, new Pawn(p.Color));
            }
        }
    }
}
    
