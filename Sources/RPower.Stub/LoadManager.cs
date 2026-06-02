using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;
using RPower.Lib.Persistance;
using System.Collections.Generic;


namespace RPower.Stub
{
    public class LoadManager : ILoadManager
    {
        public Game LoadGame(int slot)
        {
            Player p1 = new Player("M. Battache", Color.RED, false);
            Player p2 = new Player("bot", Color.RED, true);
            string[] PlayerNames = new string[] { p1.Name, p2.Name };



            Game game = new Game(PlayerNames, isBot: true);

            return game;
        }




        public Game[] ListGames()
        {
           
            Game[] gamesArray = new Game[2];

               
            Player p1_game1 = new Player("M. Battache", Color.RED, false);
            Player p2_game1 = new Player("bot", Color.YELLOW, true);
            string[] namesGame1 = new string[] { p1_game1.Name, p2_game1.Name };
            Game game1 = new Game(namesGame1, isBot: true);

            
            gamesArray[0] = game1;

            Player p1_game2 = new Player("M. Battache", Color.RED, false);
            Player p2_game2 = new Player("RPower", Color.YELLOW, false);
            string[] namesGame2 = new string[] { p1_game2.Name, p2_game2.Name };
            Game game2 = new Game(namesGame2, isBot: false);

           
            gamesArray[1] = game2;

   
            return gamesArray;
        }


        public GameHistory[] LoadHistory()
        {
        
            GameHistory[] historyArray = new GameHistory[3];

         

         
            historyArray[0] = new GameHistory(1, "M. Battache", "bot");

           
            historyArray[1] = new GameHistory(2, "RPower", "M. Battache");

          
            historyArray[2] = new GameHistory(3, "AlphaBot", "M. Battache");

           
            return historyArray;
        }

    }
}
