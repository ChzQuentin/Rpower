using RPower.Lib.Model;
using RPower.Lib.Persistance;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager pour gérer la logique de sauvegarde et de chargement des parties,
    /// permettant aux joueurs de sauvegarder leur progression dans une partie et de la reprendre ultérieurement.
    /// Ce manager est responsable de fournir des méthodes pour sauvegarder l'état actuel du jeu dans un emplacement de stockage
    /// (comme un fichier ou une base de données) et pour charger cet état lorsque le joueur souhaite reprendre la partie.
    /// Il peut également inclure une méthode pour déterminer si une partie doit être jouée contre un bot en fonction de l'état du jeu chargé,
    /// ce qui permet d'adapter l'expérience de jeu en conséquence.
    /// </summary>
    public class SaveManager : ISaveManager
    {
        private readonly Dictionary<int, Game> _slots = new Dictionary<int, Game>();

        public void SaveGame(int id , Game game)
        {
            _slots[id] = game;
        }

        public Game? LoadGame(int id)
        {
            _slots.TryGetValue(id, out Game? game);
            return game;
        }

        public virtual bool UseStub()
        {
            System.Console.Write("Do you want to use a stub? (y/yes for yes): (if no, the game will be played normally) ");
            string? reponse = System.Console.ReadLine()?.ToLower();
            return reponse == "y" || reponse == "yes";
        }
    }
}
