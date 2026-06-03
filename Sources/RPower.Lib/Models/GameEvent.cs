namespace RPower.Lib.Models
{
    public abstract class GameEvent
    {
        /// <summary>
        /// Unique identifier for the game event, used to distinguish between different types of events and manage their effects on the game state. This ID can be used for logging, triggering specific event handlers, or applying event-specific logic in the game.
        /// </summary>
        public string Name { get; private set; }

        public int Weight { get; private set; }

        protected GameEvent(string name, int weight)
        {
            Name = name;
            Weight = weight;
        }

        public abstract void Execute(Game game);
    }
}