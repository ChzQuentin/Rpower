using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public class ReplayManager : IReplayManager
    {
        private readonly List<Move> recordedMoves = new List<Move>();

        public void RecordMove(Move move)
        {
            recordedMoves.Add(move);
        }

        public void ReplayGame(Move[] moves)
        {
            if (moves.Length == 0)
            {
                Console.WriteLine("Aucun mouvement à rejouer.");
                return;
            }

            Console.WriteLine("\n=== Replay ===");
            for (int i = 0; i < moves.Length; i++)
                Console.WriteLine($"Tour {i + 1} — {moves[i].PlayerName} : colonne {moves[i].YAxis + 1}");
            Console.WriteLine("==============");
        }

        public void Reset()
        {
            recordedMoves.Clear();
        }

        public Move[] GetMoves() => recordedMoves.ToArray();
    }
}
