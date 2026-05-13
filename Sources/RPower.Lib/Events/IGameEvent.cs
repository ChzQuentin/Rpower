using RPower.Lib.Events;

namespace RPower.Lib.Model
{
    public abstract class GameEvent : IGameEvent
    {
        public abstract int Weight { get; }
        public abstract void Trigger(string s);
    }
}
