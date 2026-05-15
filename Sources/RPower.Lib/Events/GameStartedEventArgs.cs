using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    /// <summary>
    /// Evenement representant les arguments d'un evenement de debut de partie, incluant les deux joueurs qui vont s'affronter.
    /// </summary>
    public class GameStartedEventArgs : EventArgs
    {
        public Player Player1 { get; }
        public Player Player2 { get; }

        public GameStartedEventArgs(Player p1, Player p2)
        {
            Player1 = p1;
            Player2 = p2;
        }
    }
}
