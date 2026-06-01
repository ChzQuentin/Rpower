using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Interface for managing the triggering of random game events that can affect the players or the game state, such as environmental hazards or player conditions.
    /// Interface pour gérer le déclenchement d'événements de jeu aléatoires qui peuvent affecter les joueurs ou l'état du jeu, tels que des dangers environnementaux ou des conditions de joueur.
    /// </summary>
    public interface IEventManager
    {
        bool TryEvent(Game game);// Sert à tenter de déclencher un événement aléatoire dans le jeu, en fonction de certaines conditions ou probabilités. Retourne true si un événement a été déclenché, sinon false.
    }
}
