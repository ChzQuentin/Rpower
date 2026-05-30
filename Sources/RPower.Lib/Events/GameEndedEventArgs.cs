namespace RPower.Lib.Events
{
    /// <summary>
    /// Event arguments for when a game has ended, containing the winner and loser information.
    /// Evenement d'arguments pour la fin d'une partie, contenant les informations sur le gagnant et le perdant.
    /// </summary>
    public class GameEndedEventArgs : EventArgs
    {
        // The name of the winning player.
        public string Winner { get; }
        // The name of the losing player.
        public string Loser { get; }

        /// <summary>
        /// Initializes a new instance of the GameEndedEventArgs class with the specified winner and loser.
        /// Initialise une nouvelle instance de la classe GameEndedEventArgs avec le gagnant et le perdant spécifiés.
        /// </summary>
        /// <param name="winner"></param>
        /// <param name="loser"></param>
        public GameEndedEventArgs(string winner, string loser)
        {
            Winner = winner;
            Loser = loser;
        }
    }
}
