using System.Runtime.Serialization;
using System.Xml;
using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public class SaveManager
    {
        private static readonly string SaveDirectory = "Saves";

        private static readonly DataContractSerializer GameSerializer =
            new DataContractSerializer(typeof(Game));

        private static readonly DataContractSerializer HistorySerializer =
            new DataContractSerializer(typeof(GameHistory));

        private static readonly XmlWriterSettings XmlSettings =
            new XmlWriterSettings { Indent = true };

        private static string SlotPath(int slot)
            => Path.Combine(SaveDirectory, $"slot_{slot}.xml");

        private static string HistoryPath()
            => Path.Combine(SaveDirectory, "history.xml");

        private void EnsureDirectory()
        {
            if (!Directory.Exists(SaveDirectory))
                Directory.CreateDirectory(SaveDirectory);
        }

        public Game LoadGame(int slot)
        {
            string path = SlotPath(slot);

            using Stream s = File.OpenRead(path);
            return (GameSerializer.ReadObject(s) as Game)!;
        }

        public List<Game> ListGames()
        {
            EnsureDirectory();
            List<Game> games = new List<Game>();

            foreach (string file in Directory.GetFiles(SaveDirectory, "slot_*.xml"))
            {
                using Stream s = File.OpenRead(file);
                Game? g = GameSerializer.ReadObject(s) as Game;
                if (g != null) games.Add(g);
            }

            return games;
        }

        public GameHistory[] LoadHistory()
        {
            string path = HistoryPath();
            if (!File.Exists(path)) return null;

            using Stream s = File.OpenRead(path);
            return HistorySerializer.ReadObject(s) as GameHistory;
        }
    }
}
