using RPower.Lib.Manager;
using RPower.Lib.Model;
using System.Xml;
using System.Xml.Xsl;

namespace RPower.Lib.Persistance
{
    /// <summary>
    /// Manager pour gérer la logique de gestion des scores et du classement des joueurs,
    /// permettant de suivre les performances des joueurs au fil du temps et de déterminer leur position dans un classement basé sur leurs victoires et défaites.
    /// Ce manager est responsable de fournir des méthodes pour ajouter les résultats d'une partie à l'historique des jeux,
    /// de calculer le classement actuel des joueurs en fonction de cet historique, et de fournir une représentation du classement qui peut être affichée aux joueurs.
    /// Il peut également inclure des fonctionnalités pour réinitialiser l'historique des jeux ou pour gérer plusieurs classements (par exemple, un classement global et un classement local).
    /// </summary>

    public class SaveManager
    {
        public void SaveGame(int slot, Game game)
        {
            EnsureDirectory();
            game.Slot = slot;
            string path = SlotPath(slot);

            using TextWriter tw = File.CreateText(path);
            using XmlWriter writer = XmlWriter.Create(tw, XmlSettings);
            GameSerializer.WriteObject(writer, game);
        }

        public void SaveHistory(string winner, string loser)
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
                    if (history.WinnerName[i] == null)
                    {
                        history.WinnerName[i] = winner;
                        history.LoserName[i] = loser;
                        break;
                    }
                }
            }

            using TextWriter tw = File.CreateText(path);
            using XmlWriter writer = XmlWriter.Create(tw, XmlSettings);
            HistorySerializer.WriteObject(writer, history);
        }
    }
}
