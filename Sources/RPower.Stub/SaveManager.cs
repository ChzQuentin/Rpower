using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;
using RPower.Lib.Persistance;

namespace RPower.Stub
{
    public class SaveManager : ISaveManager
    {
        public void SaveGame(int slot, Game game)
        {
            return;
        }
        public void SaveHistory(GameHistory[] gameHistory)
        {
            return;
        }
    }
}
