using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    /// <summary>
    /// Evenement representant les arguments d'un evenement de fin de partie, incluant le gagnant (s'il y en a un) et si une resolution speciale est necessaire.
    /// </summary>
    public class GameEndedEventArgs : EventArgs
    {
        public Player? Winner { get; }
        public bool IsDraw => Winner == null;

        public bool RequiresSpecialResolution { get; }

        public GameEndedEventArgs(Player? winner, bool requiresSpecialResolution = false)
        {
            Winner = winner;
            RequiresSpecialResolution = requiresSpecialResolution;
        }
    }
}