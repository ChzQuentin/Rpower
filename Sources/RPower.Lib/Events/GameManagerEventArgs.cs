using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    /// <summary>
    /// Evenement representant les arguments d'un evenement de sauvegarde de partie, incluant la partie a sauvegarder.
    /// </summary>
    public class GameSaveRequestedEventArgs : EventArgs
    {
        public Game Game { get; }
        public GameSaveRequestedEventArgs(Game game) { Game = game; }
    }
    /// <summary>
    /// Evenement representant les arguments d'un evenement de chargement de partie, incluant le slot de sauvegarde a charger.
    /// </summary>
    public class GameLoadRequestedEventArgs : EventArgs
    {
        public int Slot { get; }
        public GameLoadRequestedEventArgs(int slot) { Slot = slot; }
    }
    /// <summary>
    /// evenement representant les arguments d'un evenement de demande d'historique de partie, incluant l'historique a afficher.
    /// </summary>

    public class GameHistoryRequestedEventArgs : EventArgs
    {
        public GameHistory History { get; }
        public GameHistoryRequestedEventArgs(GameHistory history) { History = history; }
    }
    /// <summary>
    /// evenement representant les arguments d'un evenement de demande de classement d'un joueur, incluant le nom du joueur a afficher dans le classement.
    /// </summary>

    public class PlayerRankingRequestedEventArgs : EventArgs
    {
        public string PlayerName { get; }
        public PlayerRankingRequestedEventArgs(string playerName) { PlayerName = playerName; }
    }
    /// <summary>
    /// Evenement representant les arguments d'un evenement de demande de replay de partie, incluant les mouvements a rejouer.
    /// </summary>
    public class GameReplayRequestedEventArgs : EventArgs
    {
        public Move[] Moves { get; }
        public GameReplayRequestedEventArgs(Move[] moves) { Moves = moves; }
    }
}
