// ReplayManager.cs
namespace RPower.Lib.Manager
{
    public class ReplayManager : IReplayManager
    {
        private List<int> moves = new List<int>();

        public void RecordMove(int col)
        {
            moves.Add(col);
            Console.WriteLine($"Move recorded: column {col}");
        }

        public void Replay(Model.Grid g)
        {
            if (moves.Count == 0)
            {
                Console.WriteLine("No moves to replay.");
                return;
            }

            Console.WriteLine("Replaying moves:");
            foreach (int col in moves)
            {
                Console.WriteLine($"-> Column {col}");
            }
        }

        public List<int> GetLastMoves()
        {
            Console.WriteLine($"Move history ({moves.Count} moves): [{string.Join(", ", moves)}]");
            return moves;
        }
    }
}