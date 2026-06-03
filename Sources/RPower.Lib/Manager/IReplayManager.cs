using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Interface for managing the recording and replaying of game moves, allowing for the storage of move sequences and the ability to replay games for analysis or entertainment.
    /// </summary>
    public interface IReplayManager
    {
        void RecordMove(Move move);
        void ReplayGame(Move[] moves);
    }
}