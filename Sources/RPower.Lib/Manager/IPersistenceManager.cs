using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public interface ILoadManager
    {
        Game LoadGame(int slot);
        List<Game> ListGames();
        GameHistory? GetPlayerRanking();
    }

    public interface ISaveManager
    {
        void SaveGame(int slot, Game game);
        void AddGameToHistory(string winner, string loser);
    }
}
