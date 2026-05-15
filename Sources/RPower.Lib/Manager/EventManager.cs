using System;
using System.Collections.Generic;
using RPower.Lib.Model; 

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager pour gérer les événements aléatoires qui peuvent survenir pendant la partie,
    /// que ce soit des événements environnementaux affectant la grille ou des événements affectant directement les joueurs.
    /// Ce manager est responsable de décider quand déclencher un événement, lequel déclencher, et d'appliquer les effets de cet événement sur le jeu.
    /// Il utilise une liste d'événements prédéfinis pour chaque type (environnemental et joueur) et choisit aléatoirement parmi eux lorsque c'est le moment de déclencher un événement.
    /// Les événements sont appliqués en modifiant l'état du jeu (grille, joueurs, etc.) en fonction de leurs effets spécifiques.
    /// </summary>
    public class EventManager : IEventManager
    {
        private static readonly Random random = new Random();

        // On utilise directement le nom de la classe de base GameEvent
        private readonly List<GameEvent> _environmentalEvents = new List<GameEvent>
        {
            new StormEvent(),
            new SteamLeakEvent(),
            new InstableFloorEvent(),
            new RatPassageEvent()
        };

        private readonly List<GameEvent> _playerEvents = new List<GameEvent>
        {
            new PanicEvent(),
            new AdrenalineEvent(),
            new TremblingHandEvent(),
            new FatigueEvent()
        };

        public event EventHandler<GameEventTriggeredArgs>? GameEventTriggered;

        public void TryEvent(Game game, int playerChoiceColumn, int t)
        {
            // On s'assure que la colonne choisie par le joueur est stockée 
            // pour que les événements puissent la lire/modifier
            game.LastMoveColumn = playerChoiceColumn;

            if (random.NextDouble() >= 0.30) return;

            bool useEnvironmental = random.NextDouble() < 0.5;
            if (useEnvironmental)
            {
                int idx = random.Next(0, _environmentalEvents.Count);
                GameEvent ev = _environmentalEvents[idx];

                // On passe l'objet 'game' entier et non plus juste la grille
                ApplyEnvironmentalEvent(ev, game);

                GameEventTriggered?.Invoke(this, new GameEventTriggeredArgs(ev.GetType().Name, null));
            }
            else
            {
                int idx = random.Next(0, _playerEvents.Count);
                GameEvent ev = _playerEvents[idx];

                // On récupère le joueur actuel (t % 2)
                Player currentPlayer = game.Players[t % 2];

                ApplyPlayerEvent(ev, game);

                GameEventTriggered?.Invoke(this, new GameEventTriggeredArgs(ev.GetType().Name, currentPlayer));
            }
        }

        private static void ApplyEnvironmentalEvent(GameEvent ev, Game game)
        {
            // Toutes nos méthodes Execute prennent désormais l'objet Game en paramètre
            ev.Execute(game);
        }

        private static void ApplyPlayerEvent(GameEvent ev, Game game)
        {
            // Toutes nos méthodes Execute prennent désormais l'objet Game en paramètre
            // La colonne est déjà dans game.LastMoveColumn
            ev.Execute(game);
        }
    }

    public class GameEventTriggeredArgs : EventArgs
    {
        public string EventName { get; }
        public Player? Player { get; }

        public GameEventTriggeredArgs(string eventName, Player? player)
        {
            EventName = eventName;
            Player = player;
        }
    }
}