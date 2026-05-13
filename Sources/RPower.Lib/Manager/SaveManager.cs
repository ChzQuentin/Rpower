using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public class SaveManager : ISaveManager
    {
        private readonly Dictionary<int, Game> _slots = new Dictionary<int, Game>();

        public void SaveGame(int slot, Game game)
        {
            _slots[slot] = game;
        }

        public Game? LoadGame(int slot)
        {
            _slots.TryGetValue(slot, out Game? game);
            return game;
        }

        public bool UseStub(Game game)
        {
            return false;
        }
    }
}
