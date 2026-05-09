using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface ISaveManager
    {
        void Save(int slot);
        Game Load(int slot);
        List<int> ListSlots();
    }
}