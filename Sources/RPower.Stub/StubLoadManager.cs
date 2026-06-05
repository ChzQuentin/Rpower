using RPower.Lib.Models;
using RPower.Lib.Persistence;

namespace RPower.Stub
{
    public class StubLoadManager : ILoadManager
    {
        private readonly Game[] games;
        private readonly GameHistory[] gameHistories = new GameHistory[GameHistory.HISTORY_SIZE];

        public Game? LoadGame(int slot)
        {
            return games[slot];
        }

        public Game[]? ListGames()
        {
            return games;
        }

        public GameHistory[]? LoadHistory()
        {
            return gameHistories;
        }

        public StubLoadManager()
        {
            games = new Game[5];

            Player p1_game1 = new Player("Axel", Color.RED, false);
            Player p2_game1 = new Player("Bot", Color.YELLOW, true);
            string[] namesGame1 = new string[] { p1_game1.Name, p2_game1.Name };
            Game game1 = new Game(namesGame1, isBot: true);
            game1.Slot = 0;

            games[0] = game1;

            Player p1_game2 = new Player("Rayane", Color.RED, false);
            Player p2_game2 = new Player("Quentin", Color.YELLOW, false);
            string[] namesGame2 = new string[] { p1_game2.Name, p2_game2.Name };
            Game game2 = new Game(namesGame2, isBot: false);
            game2.Slot = 1;

            games[1] = game2;

            gameHistories[0] = new GameHistory(0, "M. Battache", "Bot", false);
            gameHistories[1] = new GameHistory(1, "Bot", "M. Battache", true);
            gameHistories[2] = new GameHistory(2, "M.Battache", "Bot", true);
        }
    }
}