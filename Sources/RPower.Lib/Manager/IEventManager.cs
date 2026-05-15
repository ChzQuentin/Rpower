using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager pour gérer les événements aléatoires qui peuvent survenir pendant la partie, que ce soit des événements environnementaux affectant la grille
    /// ou des événements affectant directement les joueurs. Ce manager est responsable de décider quand déclencher un événement, lequel déclencher,
    /// et d'appliquer les effets de cet événement sur le jeu. Il utilise une liste d'événements prédéfinis pour chaque type (environnemental et joueur)
    /// et choisit aléatoirement parmi eux lorsque c'est le moment de déclencher un événement.
    /// Les événements sont appliqués en modifiant l'état du jeu (grille, joueurs, etc.) en fonction de leurs effets spécifiques.
    /// </summary>
    public interface IEventManager
    {
        void TryEvent(Game game, int playerChoiceColumn, int t);
    }
}
