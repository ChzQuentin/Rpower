using System.Runtime.Serialization;
using System.Xml;
using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public class PersistenceManager : ISaveManager, ILoadManager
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

        public void SaveGame(int slot, Game game)
        {
            EnsureDirectory();
            game.Slot = slot;
            string path = SlotPath(slot);

            using TextWriter tw = File.CreateText(path);
            using XmlWriter writer = XmlWriter.Create(tw, XmlSettings);
            GameSerializer.WriteObject(writer, game);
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

        public void AddGameToHistory(string winner, string loser)
        {
            EnsureDirectory();
            string path = HistoryPath();
            GameHistory? history = null;

            if (File.Exists(path))
            {
                using Stream s = File.OpenRead(path);
                history = HistorySerializer.ReadObject(s) as GameHistory;
            }

            if (history == null)
                history = new GameHistory(0, winner, loser);
            else
            {
                for (int i = 0; i < GameHistory.HISTORY_SIZE; i++)
                {
                    if (history.WinnerNames[i] == null)
                    {
                        history.WinnerNames[i] = winner;
                        history.LoserNames[i] = loser;
                        break;
                    }
                }
            }

            using TextWriter tw = File.CreateText(path);
            using XmlWriter writer = XmlWriter.Create(tw, XmlSettings);
            HistorySerializer.WriteObject(writer, history);
        }

        public GameHistory? GetPlayerRanking()
        {
            string path = HistoryPath();
            if (!File.Exists(path)) return null;

            using Stream s = File.OpenRead(path);
            return HistorySerializer.ReadObject(s) as GameHistory;
        }
    }
}
