using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface ISaveManager
    {
        void SaveGame(int slot, Game game);
        Game? LoadGame(int slot);
        bool UseStub(Game game);
    }
}
