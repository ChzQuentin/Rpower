using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    public class GameEndedEventArgs : EventArgs
    {
        public Player? Winner { get; }
        public bool IsDraw => Winner == null;

        public GameEndedEventArgs(Player? winner)
        {
            Winner = winner;
        }
    }
}
