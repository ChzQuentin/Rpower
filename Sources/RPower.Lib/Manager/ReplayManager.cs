using RPower.Lib.Model;
using System; 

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
                System.Console.WriteLine("No moves to replay.");
                return;
            }
            System.Console.WriteLine("\n=== Replay ===");
            for (int i = 0; i < moves.Length; i++)
                System.Console.WriteLine($"Turn {i + 1} — {moves[i].PlayerName} : column {moves[i].PlayerChoiceColumn + 1}");
            System.Console.WriteLine("==============");
        }

        public void Reset()
        {
            moves.Clear();
        }

        public Move[] GetMoves() => moves.ToArray();
    }
}
