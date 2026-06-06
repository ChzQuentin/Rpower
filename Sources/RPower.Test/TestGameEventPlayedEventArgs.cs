using RPower.Lib.EventArgs;
using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestGameEventPlayedEventArgs
    {
        [Fact]
        public void GameEventPlayedEventArgs_Constructor_AssignsPropertiesCorrectly()
        {
            // Arrange
            string expectedName = "PanicEvent";
            var expectedPlayer = new Player("Joueur1", Color.RED);

            // Act
            var eventArgs = new GameEventPlayedEventArgs(expectedName, expectedPlayer);

            // Assert
            Assert.Equal(expectedName, eventArgs.Name);
            Assert.NotNull(eventArgs.Player);
            Assert.Equal(expectedPlayer.Name, eventArgs.Player.Name);
            Assert.Equal(expectedPlayer.Color, eventArgs.Player.Color);
        }

        [Fact]
        public void GameEventPlayedEventArgs_Constructor_CanAcceptNullPlayer()
        {
            // Arrange
            string expectedName = "StormEvent";

            // Act
            var eventArgs = new GameEventPlayedEventArgs(expectedName, null);

            // Assert
            Assert.Equal(expectedName, eventArgs.Name);
            Assert.Null(eventArgs.Player); 
        }
    }

}
