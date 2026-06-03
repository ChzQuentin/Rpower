using RPower.Lib.Model;

namespace RPower.Lib.Persistance
{
    /// <summary>
    /// Provides access to persistent game data, including loading saved games and retrieving game history.
    /// This interface allows querying available saved game slots, loading a specific saved game,
    /// and accessing historical game records from storage.
    /// </summary>
    public interface ILoadManager
    {
        Game? LoadGame(int slot);
       public  Game[]  ListGames();
       public GameHistory[] LoadHistory();
    }
}