using RPower.Lib.Events;
using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manages the triggering of random game events that can affect the players or the game state, such as environmental hazards or player conditions.
    /// manage le déclenchement d'événements de jeu aléatoires qui peuvent affecter les joueurs ou l'état du jeu, tels que des dangers environnementaux ou des conditions de joueur.
    /// </summary>
    public class EventManager : IEventManager
    {
        // Random instance for selecting random events.
        private static readonly Random random = new Random();
        // List of possible environmental events that can occur in the game.
        private readonly List<GameEvent> environmentalEvents = new List<GameEvent>
        {
            new StormEvent(),
            new SteamLeakEvent(),
            new UnstableFloorEvent(),
            new RatPassageEvent()
        };
        // List of possible player events that can affect the current player in the game.
        private readonly List<GameEvent> playerEvents = new List<GameEvent>
        {
            new PanicEvent(),
            new AdrenalineEvent(),
            new TremblingHandEvent(),
            new FatigueEvent()
        };
        // Event triggered when a game event is executed, providing details about the event and the affected player (if applicable).
        public event EventHandler<GameEventTriggeredEventArgs>? GameEventTriggered;
        // Attempts to trigger a random game event, either environmental or player-related, and executes its effects on the game state. Returns true if an event was successfully triggered.
        public bool TryEvent(Game game)
        {
            bool isEnvironmental = random.NextDouble() < 0.5;

            if (isEnvironmental)
            {
                int index = random.Next(0, environmentalEvents.Count);
                GameEvent selectedEvent = environmentalEvents[index];
                selectedEvent.Execute(game);
                GameEventTriggered?.Invoke(this,
                    new GameEventTriggeredEventArgs(selectedEvent.GetType().Name, null));
            }
            else
            {
                int index = random.Next(0, playerEvents.Count);
                GameEvent selectedEvent = playerEvents[index];

                Player? currentPlayer = null;
                foreach (Player p in game.Players)
                    if (p.Name == game.CurrentPlayerName) { currentPlayer = p; break; }

                selectedEvent.Execute(game);
                GameEventTriggered?.Invoke(this,
                    new GameEventTriggeredEventArgs(selectedEvent.GetType().Name, currentPlayer));
            }

            return true;
        }
    }
}
