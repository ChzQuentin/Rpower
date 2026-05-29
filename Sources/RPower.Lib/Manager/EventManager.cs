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
        private static readonly Random random = new Random();

        private readonly List<GameEvent> environmentalEvents = new List<GameEvent>
        {
            new StormEvent(),
            new SteamLeakEvent(),
            new UnstableFloorEvent(),
            new RatPassageEvent()
        };

        private readonly List<GameEvent> playerEvents = new List<GameEvent>
        {
            new PanicEvent(),
            new AdrenalineEvent(),
            new TremblingHandEvent(),
            new FatigueEvent()
        };

        public event EventHandler<GameEventTriggeredEventArgs>? GameEventTriggered;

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
