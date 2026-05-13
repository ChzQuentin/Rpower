using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface IReplayManager
    {
        void RecordMove(Move move);
        void ReplayGame(Game g, Move[] moves);
        void Reset();
    }
}
