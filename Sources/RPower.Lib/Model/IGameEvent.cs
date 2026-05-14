using RPower.Lib.Events;

namespace RPower.Lib.Model
{
    public abstract class GameEvent 
    {
        public  int Weight { get; set; }
        protected GameEvent(int Weight)
        {
            this.Weight = Weight;
        }
        public abstract void Execute(Game game);
    }
}
