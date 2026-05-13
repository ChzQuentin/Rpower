using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    public class TurnChangedEventArgs : EventArgs
    {
        public Player CurrentPlayer { get; }

        public TurnChangedEventArgs(Player currentPlayer)
        {
            CurrentPlayer = currentPlayer;
        }
    }
}
