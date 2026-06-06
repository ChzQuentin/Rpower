using System.Runtime.Serialization;
using RPower.Lib.Models;
using RPower.Lib.Persistence;

namespace RPower.Xml
{
    [DataContract(Name = "scores")]
    internal class ScoresSurrogate
    {
        [DataMember(Name = "entries")]
        public List<PlayerScore> Entries { get; set; } = new();
    }

    public class XmlScoreManager : IScoreManager
    {
        private static readonly string ScoresPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RPower", "Saves", "Scores.xml");

        private const int WIN_POINTS = 10;
        private const int LOSE_POINTS = -20;
        private const int DRAW_POINTS = -10;

        public XmlScoreManager()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ScoresPath)!);
        }

        public PlayerScore[] GetScores()
        {
            var scores = Load();
            return scores.OrderByDescending(s => s.Points).ToArray();
        }

        public void AddResult(string winnerName, string loserName, bool isDraw)
        {
            var scores = Load();

            if (isDraw)
            {
                Apply(scores, winnerName, DRAW_POINTS);
                Apply(scores, loserName, DRAW_POINTS);
            }
            else
            {
                Apply(scores, winnerName, WIN_POINTS);
                Apply(scores, loserName, LOSE_POINTS);
            }

            Save(scores);
        }

        private static void Apply(List<PlayerScore> scores, string name, int delta)
        {
            if (string.IsNullOrWhiteSpace(name)) return;
            var entry = scores.FirstOrDefault(s => s.Name == name);
            if (entry == null)
            {
                entry = new PlayerScore(name, 0);
                scores.Add(entry);
            }
            entry.Points += delta;
        }

        private List<PlayerScore> Load()
        {
            if (!File.Exists(ScoresPath)) return new List<PlayerScore>();
            try
            {
                var serializer = new DataContractSerializer(typeof(ScoresSurrogate));
                using var stream = new FileStream(ScoresPath, FileMode.Open, FileAccess.Read);
                var surrogate = (ScoresSurrogate?)serializer.ReadObject(stream);
                return surrogate?.Entries ?? new List<PlayerScore>();
            }
            catch { return new List<PlayerScore>(); }
        }

        private void Save(List<PlayerScore> scores)
        {
            var surrogate = new ScoresSurrogate { Entries = scores };
            var serializer = new DataContractSerializer(typeof(ScoresSurrogate));
            using var stream = new FileStream(ScoresPath, FileMode.Create, FileAccess.Write);
            serializer.WriteObject(stream, surrogate);
        }
    }
}