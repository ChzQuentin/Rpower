using RPower.Lib.EventArgs;
using RPower.Lib.Models;

namespace RPower.Lib.Managers
{
    /// <summary>
    /// Manages the triggering of random game events that can affect the players or the game state, such as environmental hazards or player conditions.
    /// </summary>
    public class EventManager : IEventManager
    {
        /// <summary>
        /// Event triggered when a game event is executed, providing details about the event and the affected player (if applicable).
        /// </summary>
        public event EventHandler<GameEventPlayedEventArgs>? GameEventPlayed;

        /// <summary>
        /// Attempts to trigger a random game event, either environmental or player-related, and executes its effects on the game state. Returns true if an event was successfully triggered.
        /// </summary>
        /// <param name="game"></param>
        public void LaunchEvent(Game game, GameEvent[] environmentalEvents, GameEvent[] playerEvents)
        {
            if (environmentalEvents.Length == 0 || playerEvents.Length == 0 || environmentalEvents == null || playerEvents == null) return;

            bool isEnvironmental = Random.Shared.NextDouble() < 0.5;

            if (isEnvironmental)
            {
                int index = Random.Shared.Next(0, environmentalEvents.Length - 1);
                GameEvent selectedEvent = environmentalEvents[index];
                selectedEvent.Execute(game);
                GameEventPlayed?.Invoke(this, new GameEventPlayedEventArgs(selectedEvent.GetType().Name, null));
            }
            else
            {
                int index = Random.Shared.Next(0, playerEvents.Length);
                GameEvent selectedEvent = playerEvents[index];

                Player? currentPlayer = null;
                foreach (Player p in game.Players)
                    if (p.Name == game.CurrentPlayerName) { currentPlayer = p; break; }

                selectedEvent.Execute(game);
                GameEventPlayed?.Invoke(this, new GameEventPlayedEventArgs(selectedEvent.GetType().Name, currentPlayer));
            }
        }
    }
}