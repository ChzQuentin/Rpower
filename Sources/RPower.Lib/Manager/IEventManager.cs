using RPower.Lib.Events;
using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Interface for managing the triggering of random game events that can affect the players or the game state, such as environmental hazards or player conditions.
    /// </summary>
    public interface IEventManager
    {
        event EventHandler<GameEventPlayedEventArgs>? GameEventPlayed;
        bool TryEvent(Game game);// Used to attempt to trigger a random event in the game, based on certain conditions or probabilities. Returns true if an event was raised, otherwise false.
    }
}