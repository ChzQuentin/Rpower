using RPower.Lib.EventArgs;
using RPower.Lib.Models;

namespace RPower.Lib.Managers
{
    /// <summary>
    /// Interface for managing the triggering of random game events that can affect the players or the game state, such as environmental hazards or player conditions.
    /// </summary>
    public interface IEventManager
    {
        /// <summary>
        /// GameEvent alert with a system event.
        /// </summary>
        event EventHandler<GameEventPlayedEventArgs>? GameEventPlayed;

        /// <summary>
        /// Used to attempt to trigger a random event in the game, based on certain conditions or probabilities. Returns true if an event was raised, otherwise false.
        /// </summary>
        /// <param name="game"></param>
        void LaunchEvent(Game game, GameEvent[] environmentalEvents, GameEvent[] playerEvents);
    }
}