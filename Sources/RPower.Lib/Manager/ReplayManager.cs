using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public class ReplayManager : IReplayManager
    {
        private readonly List<Move> moves = new List<Move>();

        public void RecordMove(Move move)
        {
            moves.Add(move);
        }

        public void ReplayGame(Game g, Move[] moves)
        {
            if (moves.Length == 0)
            {
                Console.WriteLine("No moves to replay.");
                return;
            }
            Console.WriteLine("\n=== Replay ===");
            for (int i = 0; i < moves.Length; i++)
                Console.WriteLine($"Turn {i + 1} — {moves[i].PlayerName} : column {moves[i].PlayerChoiceColumn + 1}");
            Console.WriteLine("==============");
        }

        public void Reset()
        {
            moves.Clear();
        }

        public Move[] GetMoves() => moves.ToArray();
    }
}
