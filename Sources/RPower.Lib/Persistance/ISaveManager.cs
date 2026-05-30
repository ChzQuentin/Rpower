using RPower.Lib.Model;

namespace RPower.Lib.Persistance
{
    /// <summary>
    /// Mnager pour gérer la logique de sauvegarde et de chargement des parties,
    /// permettant aux joueurs de sauvegarder leur progression dans une partie et de la reprendre ultérieurement.
    /// Ce manager est responsable de fournir des méthodes pour sauvegarder l'état actuel du jeu dans un emplacement de stockage
    /// (comme un fichier ou une base de données) et pour charger cet état lorsque le joueur souhaite reprendre la partie.
    /// Il peut également inclure une méthode pour déterminer si une partie doit être jouée contre un bot en fonction de l'état du jeu chargé,
    /// ce qui permet d'adapter l'expérience de jeu en conséquence.
    /// </summary>
    public interface ISaveManager
    {
        void SaveGame(int slot, Game game);
        void addGameToHistory(string winner , string loser) ;

       
        bool UseStub();
    }
}
