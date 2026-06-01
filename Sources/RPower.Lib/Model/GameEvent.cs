namespace RPower.Lib.Model
{
    public abstract class GameEvent
    {
        /// <summary>
        /// Unique identifier for the game event, used to distinguish between different types of events and manage their effects on the game state. This ID can be used for logging, triggering specific event handlers, or applying event-specific logic in the game.
        /// Sert a identifier de manière unique l'événement de jeu, utilisé pour distinguer entre différents types d'événements et gérer leurs effets sur l'état du jeu. Cet ID peut être utilisé pour la journalisation, le déclenchement de gestionnaires d'événements spécifiques ou l'application de la logique spécifique à l'événement dans le jeu.
        /// </summary>
        public int Id { get; set; } // Unique identifier for the game event.
        public int Weight { get; set; }

        protected GameEvent(int id, int weight)
        {
            Id = id;
            Weight = weight;
        }

        public abstract void Execute(Game game);
    }
}
