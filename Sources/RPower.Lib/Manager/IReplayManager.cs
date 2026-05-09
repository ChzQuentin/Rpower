// IReplayManager.cs
namespace RPower.Lib.Manager
{
    public interface IReplayManager
    {
        void RecordMove(int col);
        void Replay(Model.Grid g);
        List<int> GetLastMoves();
    }
}