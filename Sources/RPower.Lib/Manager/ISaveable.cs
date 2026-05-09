using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface ISaveable
    {
        void Save(int slot);
        Game Load(int slot);
    }
}