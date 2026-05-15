using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    /// <summary>
    /// evenement representant les arguments d'un evenement de changement de tour, incluant le joueur dont c'est le tour de jouer.
    /// </summary>
    public class TurnChangedEventArgs : EventArgs
    {
        public Player CurrentPlayer { get; }

        public TurnChangedEventArgs(Player currentPlayer)
        {
            CurrentPlayer = currentPlayer;
        }
    }
}
