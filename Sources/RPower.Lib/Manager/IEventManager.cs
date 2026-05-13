using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface IEventManager
    {
        void TryEvent(Game game, int playerChoiceColumn, int t);
    }
}
