using System;
using System.Collections.Generic;
using RPower.Lib.Events;
using RPower.Lib.Model;

// On définit un alias clair pour lever l'ambiguïté signalée par le compilateur
using GameEventModel = RPower.Lib.Model.GameEvent;

namespace RPower.Lib.Manager
{
    public class EventManager : IEventManager
    {
        private static readonly Random random = new Random();

        // Utilisation de l'alias GameEventModel pour garantir qu'on utilise le bon type
        private readonly List<GameEventModel> _environmentalEvents = new List<GameEventModel>
        {
            new StormEvent(),
            new SteamLeakEvent(),
            new InstableFloorEvent(),
            new RatPassageEvent()
        };

        private readonly List<GameEventModel> _playerEvents = new List<GameEventModel>
        {
            new PanicEvent(),
            new AdrenalineEvent(),
            new TremblingHandEvent(),
            new FatigueEvent()
        };

        public event EventHandler<GameEventTriggeredArgs>? GameEventTriggered;

        public void TryEvent(Game game, int playerChoiceColumn, int t)
        {
            if (random.NextDouble() >= 0.30) return;

            bool useEnvironmental = random.NextDouble() < 0.5;
            if (useEnvironmental)
            {
                int idx = random.Next(0, _environmentalEvents.Count);
                GameEventModel ev = _environmentalEvents[idx];
                ApplyEnvironmentalEvent(ev, game.Grid);
                GameEventTriggered?.Invoke(this, new GameEventTriggeredArgs(ev.GetType().Name, null));
            }
            else
            {
                int idx = random.Next(0, _playerEvents.Count);
                GameEventModel ev = _playerEvents[idx];

                Player currentPlayer = game.Players[t % 2];
                ApplyPlayerEvent(ev, game, currentPlayer, playerChoiceColumn);
                GameEventTriggered?.Invoke(this, new GameEventTriggeredArgs(ev.GetType().Name, currentPlayer));
            }
        }

        private static void ApplyEnvironmentalEvent(GameEventModel ev, Grid grid)
        {
            switch (ev)
            {
                case StormEvent storm: storm.Execute(grid); break;
                case SteamLeakEvent steam: steam.Execute(grid); break;
                case InstableFloorEvent floor: floor.Execute(grid); break;
                case RatPassageEvent rat: rat.Execute(grid); break;
            }
        }

        private static void ApplyPlayerEvent(GameEventModel ev, Game game, Player player, int column)
        {
            switch (ev)
            {
                case PanicEvent panic:
                    panic.Execute(game.Grid, column);
                    break;
                case AdrenalineEvent adr:
                    adr.SetPlayerPawn(new Pawn(player.Color));
                    adr.Execute(game.Grid, column);
                    break;
                case TremblingHandEvent tremble:
                    tremble.Execute(game.Grid, column);
                    break;
                case FatigueEvent fatigue:
                    fatigue.Execute(game);
                    break;
            }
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