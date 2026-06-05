using RPower.Lib.Models;
using RPower.Lib.Persistence;

namespace RPower.Stub
{
    public class StubSaveManager : ISaveManager
    {
        public void SaveGame(int slot, Game game)
        {
        }

        public void SaveHistory(GameHistory[] gameHistories)
        {
        }
    }
}