using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;
using RPower.Lib.Persistance;



namespace RPower.Stub
{
    public class LoadManager : ILoadManager
    {
        public Game LoadGame(int slot)
        {
            string player1 = "M. Battache";
            string player2 = "Bot";
            bool isBot = true;

            Game game = new Game({player1, player2}, isBot);

            return game;
        }
    }
}
