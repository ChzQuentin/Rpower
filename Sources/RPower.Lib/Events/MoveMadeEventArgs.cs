using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    /// <summary>
    /// Evenement representant les arguments d'un evenement de mouvement effectue, incluant le joueur qui a effectue le mouvement et les coordonnees du mouvement (colonne et ligne).
    /// </summary>
    public class MoveMadeEventArgs : EventArgs
    {
        public Player Player { get; }
        public int Column { get; }
        public int Row { get; }

        public MoveMadeEventArgs(Player player, int column, int row)
        {
            Player = player;
            Column = column;
            Row = row;
        }
    }
}
