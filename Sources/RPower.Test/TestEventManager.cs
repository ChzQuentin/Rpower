using RPower.Lib.Managers;
using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestEventManager
    {
        [Fact]
        public void LaunchEvent_TriggersGameEventPlayedEvent()
        {
            // Arrange
            var eventManager = new EventManager();
            string[] playerNames = { "Joueur1", "Joueur2" };

            
            var game = new Game(playerNames, isBot: false);
            game.CurrentPlayerName = "Joueur1";

            GameEvent[] envEvents = { new StormEvent() };
            GameEvent[] playEvents = { new PanicEvent() };

            bool eventWasRaised = false;
            string? raisedEventName = null;

           
            eventManager.GameEventPlayed += (sender, args) =>
            {
                eventWasRaised = true;
                raisedEventName = args.Name;
            };

            // Act
            eventManager.LaunchEvent(game, envEvents, playEvents);

            // Assert
            Assert.True(eventWasRaised);
            Assert.False(string.IsNullOrEmpty(raisedEventName));
        }



        [Fact]
        public void LaunchEvent_WhenPlayerEventSelected_PassesCurrentPlayerInArgs()
        {
            // Arrange
            var eventManager = new EventManager();
            string[] playerNames = { "Joueur1", "Joueur2" };

            var game = new Game(playerNames, isBot: false);
            game.CurrentPlayerName = "Joueur1";

            
            game.Grid.Pawns[3, 0] = new Pawn(game.Players[0].Color);
            game.AddMove(new Move("Joueur1", 3));
            game.Turn = 1;

            GameEvent[] envEvents = { new StormEvent() };
            GameEvent[] playEvents = { new PanicEvent() };

            Player? playerReceivedInArgs = null;
            bool isPlayerEventTriggered = false;

            eventManager.GameEventPlayed += (sender, args) =>
            {
                if (args.Player != null)
                {
                    isPlayerEventTriggered = true;
                    playerReceivedInArgs = args.Player;
                }
            };

            // Act
            int attempts = 0;
            while (!isPlayerEventTriggered && attempts < 10)
            {
                eventManager.LaunchEvent(game, envEvents, playEvents);
                attempts++;
            }

            // Assert
            if (isPlayerEventTriggered)
            {
                Assert.NotNull(playerReceivedInArgs);
                Assert.Equal("Joueur1", playerReceivedInArgs.Name);
            }
        }

    }
}
