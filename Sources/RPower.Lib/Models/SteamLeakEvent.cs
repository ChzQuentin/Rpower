using RPower.Lib.Managers;

namespace RPower.Lib.Models
{
    public class SteamLeakEvent : GameEvent
    {
        /// <summary>
        /// Random instance for selecting random columns and durations for the steam leak event, ensuring that the same instance is used across all executions of this event type to maintain randomness and avoid issues with multiple instances being created in quick succession.
        /// </summary>
        public SteamLeakEvent() : base("Steam Leak", 12) {}

        public override void Execute(Game game)
        {
            int startColumn = Random.Shared.Next(0, Grid.COLUMNS);

            game.ResetBlockedColumns();

            for (int offset = 0; offset < 3; offset++)
            {
                int blockedColumn = (startColumn + offset) % Grid.COLUMNS;
                game.BlockedColumns[blockedColumn] = true;
            }
        }
    }
}