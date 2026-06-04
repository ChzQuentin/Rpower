using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Serialization;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RPower.Lib.Models
{
    /// <summary>
    /// Represents the state of a Connect Four game, including the grid, players, current player, winner, and move history. This class is used to manage the game state and facilitate interactions between the game logic and the user interface.
    /// </summary>
    [DataContract(Name = "game")]
    public class Game
    {
        /// <summary>
        /// Used to identify the save slot for the game, allowing loading or saving the game in a specific location.
        /// </summary>
        [DataMember(Name = "slot", Order = 0)]
        public int Slot { get; set; }

        [DataMember(Name = "tour", Order = 1)]
        public int Turn { get; set; }

        [DataMember(Name = "currentPlayerName", Order = 2)]
        public string CurrentPlayerName { get; set; }

        [DataMember(Name = "grid", Order = 4)]
        public Grid Grid { get; private set; }

        [DataMember(Name = "players", Order = 5)]
        public Player[] Players { get; private set; }

        [DataMember(Name = "moves", Order = 6)]
        private List<Move> moves = new List<Move>();

        public IReadOnlyList<Move> Moves { get { return moves; } }

        [DataMember(Name = "blockedColumns", Order = 7)]
        public Dictionary<int, bool> BlockedColumns { get; private set; }

        public void AddMove(Move move) => moves.Add(move);

        public void RemoveMove(Move move) => moves.Remove(move);

        public void ChangeLastMove(Move move)
        {
            if (moves.Count > 0)
            {
                moves[moves.Count - 1] = move;
            }
        }

        public void SetMoves(IEnumerable<Move> newMoves)
        {
            moves.Clear();
            moves.AddRange(newMoves);
        }

        public void ResetBlockedColumns()
        {
            BlockedColumns = new Dictionary<int, bool>();
            for (int i = 0; i < Grid.COLUMNS; i++)
            {
                BlockedColumns[i] = false;
            }
        }

        public Game(string[] playerNames, bool isBot)
        {
            Grid = new Grid();

            BlockedColumns = new Dictionary<int, bool>();
            for(int i = 0; i < Grid.COLUMNS; i++)
            {
                BlockedColumns[i] = false;
            }

            Players = new Player[2];

            Players[0] = new Player(playerNames[0], Color.RED, false);

            Players[1] = new Player(playerNames[1], Color.YELLOW, isBot);

            Turn = 0;

            CurrentPlayerName = Players[0].Name;
        }
    }
}