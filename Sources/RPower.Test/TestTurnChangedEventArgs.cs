using RPower.Lib.EventArgs;
using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestTurnChangedEventArgs
    {
        [Fact]
        public void TurnChangedEventArgs_Constructor_AssignsCurrentPlayerCorrectly()
        {
            // Arrange
            var expectedPlayer = new Player("Rayane", Color.RED, false);

            // Act
            var eventArgs = new TurnChangedEventArgs(expectedPlayer);

            // Assert
            Assert.NotNull(eventArgs.CurrentPlayer);
            Assert.Equal("Rayane", eventArgs.CurrentPlayer.Name);
            Assert.Equal(Color.RED, eventArgs.CurrentPlayer.Color);
            Assert.False(eventArgs.CurrentPlayer.IsBot);
        }
    }
}
    

