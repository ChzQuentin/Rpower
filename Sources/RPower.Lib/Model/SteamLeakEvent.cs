namespace RPower.Lib.Model
{
    public class SteamLeakEvent : GameEvent
    {
        /// <summary>
        /// Random instance for selecting random columns and durations for the steam leak event, ensuring that the same instance is used across all executions of this event type to maintain randomness and avoid issues with multiple instances being created in quick succession.
        /// Instance de Random pour sélectionner des colonnes et des durées aléatoires pour l'événement de fuite de vapeur, en veillant à ce que la même instance soit utilisée pour toutes les exécutions de ce type d'événement afin de maintenir l'aléatoire et d'éviter les problèmes liés à la création de plusieurs instances en succession rapide.
        /// </summary>
        private static readonly Random random = new Random();

        public SteamLeakEvent() : base("Steam Leak", 12) {}

        public override void Execute(Game game)
        {
            int startColumn = random.Next(0, Grid.COLUMNS);
            int blockDuration = random.Next(1, 6);

            for (int offset = 0; offset < 3; offset++)
            {
                int blockedColumn = (startColumn + offset) % Grid.COLUMNS;
                game.BlockedColumns[blockedColumn] = blockDuration;
            }
        }
    }
}
