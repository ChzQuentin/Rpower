using RPower.Lib.Models;

namespace RPower.Lib.Persistence
{
    /// <summary>
    /// Manages the game save logic, allowing players to save their progress.
    /// This manager is responsible for providing methods to persist the current game state to a storage
    /// </summary>
    public interface ISaveManager
    {
        void SaveGame(int slot, Game game);

        void SaveHistory(GameHistory[] gameHistories);
    }
}