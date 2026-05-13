using RPower.Lib.Model;

namespace RPower.Lib.Events
{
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
