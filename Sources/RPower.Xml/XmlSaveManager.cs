using System.Runtime.Serialization;
using RPower.Lib.Models;
using RPower.Lib.Persistence;

namespace RPower.Xml
{
    /// <summary>
    /// Persists game state and history to XML files in "AppData/Local/RPower/Saves" using DataContractSerializer.
    /// Save slots are stored as individual files: Game_1.xml, Game_2.xml.
    /// History is stored in a single History.xml file.
    /// </summary>
    public class XmlSaveManager : ISaveManager
    {
        public static readonly string SaveDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RPower", "Saves");

        public static string GetGamePath(int slot) => Path.Combine(SaveDirectory, $"Game_{slot}.xml");

        public static string GetHistoryPath() => Path.Combine(SaveDirectory, "History.xml");

        public XmlSaveManager()
        {
            Directory.CreateDirectory(SaveDirectory);
        }

        public void SaveGame(int slot, Game game)
        {
            game.Slot = slot;
            var path = GetGamePath(slot);
            var surrogate = GameSurrogate.FromGame(game);
            SerializeToFile(surrogate, path);
        }

        public void SaveHistory(GameHistory[] gameHistories)
        {
            var path = GetHistoryPath();
            var surrogate = new GameHistorySurrogate { Entries = gameHistories };
            SerializeToFile(surrogate, path);
        }

        private static void SerializeToFile<T>(T obj, string path)
        {
            var serializer = new DataContractSerializer(typeof(T));
            using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
            serializer.WriteObject(stream, obj);
        }
    }
}
