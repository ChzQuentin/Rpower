using RPower.Lib.Model;
using RPower.Lib.Persistance;

namespace RPower.Stub
{

    public class LoadManager : ILoadManager
    {
        private Game[] games;

        public Game LoadGame(int slot)
        {
            return games[slot];
        }

        public Game[] ListGames()
        {
            return games;
        }

        public GameHistory[] LoadHistory()
        {
            GameHistory[] historyArray = new GameHistory[GameHistory.HISTORY_SIZE];
         
            historyArray[0] = new GameHistory(0, "M. Battache", "Bot");
            historyArray[1] = new GameHistory(1, "Bot", "M. Battache");
            historyArray[2] = new GameHistory(2, "Bot", "M. Battache");
           
            return historyArray;
        }

        public LoadManager()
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
        }
    }
}
