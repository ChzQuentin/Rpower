using RPower.Lib.Model;

namespace RPower.Lib.Events
{
    public class GameSaveRequestedEventArgs : EventArgs
    {
        public Game Game { get; }
        public GameSaveRequestedEventArgs(Game game) { Game = game; }
    }

    public class GameLoadRequestedEventArgs : EventArgs
    {
        public int Slot { get; }
        public GameLoadRequestedEventArgs(int slot) { Slot = slot; }
    }

    public class GameHistoryRequestedEventArgs : EventArgs
    {
        public GameHistory History { get; }
        public GameHistoryRequestedEventArgs(GameHistory history) { History = history; }
    }

    public class PlayerRankingRequestedEventArgs : EventArgs
    {
        public string PlayerName { get; }
        public PlayerRankingRequestedEventArgs(string playerName) { PlayerName = playerName; }
    }

    public class GameReplayRequestedEventArgs : EventArgs
    {
        public Move[] Moves { get; }
        public GameReplayRequestedEventArgs(Move[] moves) { Moves = moves; }
    }
}
