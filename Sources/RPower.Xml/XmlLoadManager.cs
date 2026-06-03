using System.Runtime.Serialization;
using RPower.Lib.Models;
using RPower.Lib.Persistence;

namespace RPower.Xml
{
    /// <summary>
    /// Loads game state and history from XML files produced by XmlSaveManager.
    /// </summary>
    public class XmlLoadManager : ILoadManager
    {
        public Game? LoadGame(int slot)
        {
            var path = XmlSaveManager.GetGamePath(slot);
            if (!File.Exists(path)) return null;

            var surrogate = DeserializeFromFile<GameSurrogate>(path);
            return surrogate?.ToGame();
        }

        public Game[] ListGames()
        {
            if (!Directory.Exists(XmlSaveManager.SaveDirectory)) return Array.Empty<Game>();

            var games = Directory.GetFiles(XmlSaveManager.SaveDirectory, "Game_*.xml").Select(file => DeserializeFromFile<GameSurrogate>(file)?.ToGame()).OfType<Game>();

            return games.OrderBy(game => game.Slot).ToArray();
        }

        public GameHistory[] LoadHistory()
        {
            var path = XmlSaveManager.GetHistoryPath();
            if (!File.Exists(path)) return Array.Empty<GameHistory>();

            var surrogate = DeserializeFromFile<GameHistorySurrogate>(path);
            return surrogate?.Entries ?? Array.Empty<GameHistory>();
        }

        private static T? DeserializeFromFile<T>(string path)
        {
            var serializer = new DataContractSerializer(typeof(T));
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            return (T?)serializer.ReadObject(stream);
        }
    }
}