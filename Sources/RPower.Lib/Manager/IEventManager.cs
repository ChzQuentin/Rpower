using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface IEventManager
    {
        bool TryEvent(Game game);
    }
}
