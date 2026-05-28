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

        public event EventHandler<GameEventTriggeredEventArgs>? GameEventTriggered;

        public void TryEvent(Game game, int playerChoiceColumn, int tour)
        {
            game.LastMoveColumn = playerChoiceColumn;

            bool useEnvironmental = random.NextDouble() < 0.5;
            if (useEnvironmental)
            {
                int idx = random.Next(0, _environmentalEvents.Count);
                GameEvent ev = _environmentalEvents[idx];
                ApplyEnvironmentalEvent(ev, game);
                GameEventTriggered?.Invoke(this, new GameEventTriggeredEventArgs(ev.GetType().Name, null));
            }
            else
            {
                int idx = random.Next(0, _playerEvents.Count);
                GameEvent ev = _playerEvents[idx];
                Player currentPlayer = game.Players[tour % 2];
                ApplyPlayerEvent(ev, game);
                GameEventTriggered?.Invoke(this, new GameEventTriggeredEventArgs(ev.GetType().Name, currentPlayer));
            }
        }

    //    private static void ApplyEnvironmentalEvent(GameEvent ev, Game game)
    //    {
    //        ev.Execute(game);
    //    }

    //    private static void ApplyPlayerEvent(GameEvent ev, Game game)
    //    {
    //        ev.Execute(game);
    //    }
    //}

    //public class GameEventTriggeredEventArgs : EventArgs
    //{
    //    public string EventName { get; }
    //    public Player? Player { get; }

    //    public GameEventTriggeredEventArgs(string eventName, Player? player)
    //    {
    //        EventName = eventName;
    //        Player = player;
    //    }
    }
}
