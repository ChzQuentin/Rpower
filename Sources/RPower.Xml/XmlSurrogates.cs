using System.Runtime.Serialization;
using RPower.Lib.Models;

namespace RPower.Xml
{
    /// <summary>
    /// Serialization surrogate for Game.
    /// Handles the 2D array limitation of DataContractSerializer by flattening
    /// Pawn?[,] and bool[,] into 1D lists with explicit column and row counts.
    /// </summary>
    [DataContract(Name = "game")]
    public class GameSurrogate
    {
        [DataMember(Name = "slot", Order = 0)]
        public int Slot { get; set; }

        [DataMember(Name = "tour", Order = 1)]
        public int Turn { get; set; }

        [DataMember(Name = "currentPlayerName", Order = 2)]
        public string CurrentPlayerName { get; set; } = string.Empty;

        [DataMember(Name = "players", Order = 3)]
        public Player[] Players { get; set; } = Array.Empty<Player>();

        [DataMember(Name = "moves", Order = 4)]
        public Move[] Moves { get; set; } = Array.Empty<Move>();

        [DataMember(Name = "blockedColumns", Order = 5)]
        public List<BlockedColumnEntry> BlockedColumns { get; set; } = new();

        [DataMember(Name = "pawns", Order = 8)]
        public List<PawnEntry> Pawns { get; set; } = new();

        [DataMember(Name = "scarredPawns", Order = 9)]
        public List<ScarredEntry> ScarredPawns { get; set; } = new();

        public static GameSurrogate FromGame(Game game)
        {
            var surrogate = new GameSurrogate
            {
                Slot = game.Slot,
                Turn = game.Turn,
                CurrentPlayerName = game.CurrentPlayerName,
                Players = game.Players,
                Moves = game.Moves,
                BlockedColumns = game.BlockedColumns.Select(kv => new BlockedColumnEntry { Key = kv.Key, Value = kv.Value }).ToList()
            };

            // Flatten 2D arrays
            for (int r = 0; r < Grid.ROWS; r++)
                for (int c = 0; c < Grid.COLUMNS; c++)
                {
                    var pawn = game.Grid.Pawns[c, r];
                    if (pawn != null) surrogate.Pawns.Add(new PawnEntry { Col = c, Row = r, Color = pawn.Color });

                    if (game.Grid.ScarredPawns[c, r]) surrogate.ScarredPawns.Add(new ScarredEntry { Col = c, Row = r });
                }

            return surrogate;
        }

        public Game ToGame()
        {
            var pawns = new Pawn?[Grid.COLUMNS, Grid.ROWS];
            foreach (var entry in Pawns) pawns[entry.Col, entry.Row] = new Pawn(entry.Color);

            var scarred = new bool[Grid.COLUMNS, Grid.ROWS];
            foreach (var entry in ScarredPawns) scarred[entry.Col, entry.Row] = true;

            var grid = new Grid
            {
                Pawns = pawns,
                ScarredPawns = scarred
            };

            var blockedColumns = BlockedColumns.ToDictionary(e => e.Key, e => e.Value);

            // Use reflection to set private setters
            var game = new Game(["Player1", "Player2"], false);
            SetProp(game, nameof(Game.Slot), Slot);
            SetProp(game, nameof(Game.Turn), Turn);
            SetProp(game, nameof(Game.CurrentPlayerName), CurrentPlayerName);
            SetProp(game, nameof(Game.Grid), grid);
            SetProp(game, nameof(Game.Players), Players);
            SetProp(game, nameof(Game.Moves), Moves);
            SetProp(game, nameof(Game.BlockedColumns), blockedColumns);

            return game;
        }

        private static void SetProp(object target, string propName, object? value)
        {
            var prop = target.GetType().GetProperty(propName) ?? throw new InvalidOperationException(nameof(propName));
            prop.SetValue(target, value);
        }
    }

    [DataContract]
    public class BlockedColumnEntry
    {
        [DataMember(Name = "key")] public int Key { get; set; }
        [DataMember(Name = "value")] public bool Value { get; set; }
    }

    [DataContract]
    public class PawnEntry
    {
        [DataMember(Name = "row")] public int Row { get; set; }
        [DataMember(Name = "col")] public int Col { get; set; }
        [DataMember(Name = "color")] public Color Color { get; set; }
    }

    [DataContract]
    public class ScarredEntry
    {
        [DataMember(Name = "col")] public int Col { get; set; }
        [DataMember(Name = "row")] public int Row { get; set; }
    }

    [DataContract(Name = "gameHistories")]
    public class GameHistorySurrogate
    {
        [DataMember(Name = "entries")]
        public GameHistory[] Entries { get; set; } = Array.Empty<GameHistory>();
    }
}