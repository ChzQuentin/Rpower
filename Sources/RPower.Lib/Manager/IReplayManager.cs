using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Interface for managing the recording and replaying of game moves, allowing for the storage of move sequences and the ability to replay games for analysis or entertainment.
    /// Inerface pour gérer l'enregistrement et la relecture des mouvements de jeu, permettant le stockage des séquences de mouvements et la possibilité de rejouer les jeux pour l'analyse ou le divertissement.
    /// </summary>
    public interface IReplayManager
    {
        void RecordMove(Move move);
        void ReplayGame(Move[] moves);
    }
}
