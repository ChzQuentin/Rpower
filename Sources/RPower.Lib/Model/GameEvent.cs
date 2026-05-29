namespace RPower.Lib.Model
{
    public abstract class GameEvent
    {
        public int Id { get; set; }
        public int Weight { get; set; }

        protected GameEvent(int id, int weight)
        {
            Id = id;
            Weight = weight;
        }

        public abstract void Execute(Game game);
    }
}
