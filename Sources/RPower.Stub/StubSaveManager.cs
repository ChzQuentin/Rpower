using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;

namespace RPower.Stub
{
    public class StubSaveManager : SaveManager
    {
        public StubSaveManager() : base()
        {
            Player p1 = new Player("MonsieurBattache", Color.RED, false);
            Player p2 = new Player("RPowerIA", Color.YELLOW, true);

            Game faussePartie = new Game(4242, p1, p2);

            SaveGame(1, faussePartie);
        }

        public override bool UseStub()
        {
            return false; //Mettre à true pour utiliser le stub, false pour utiliser la vraie implémentation

        }
    }
}