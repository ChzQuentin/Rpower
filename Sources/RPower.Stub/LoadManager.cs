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
            Player p1 = new Player("MonsieurBattache", Color.RED, false);
            Player p2 = new Player("RPowerIA", Color.YELLOW, true);

            Game game = new Game(4242, p1, p2);

            return game;
        }
    }
}
