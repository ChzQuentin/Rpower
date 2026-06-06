using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestGameHistory
    {
        [Fact]
        public void GameHistory_Constructor_AssignsPropertiesCorrectly_WhenPlayerWins()
        {
            // Arrange
            int expectedId = 1;
            string expectedWinner = "Alice";
            string expectedLoser = "Bob";
            bool expectedIsWin = true;

            // Act
            var history = new GameHistory(expectedId, expectedWinner, expectedLoser, expectedIsWin);

            // Assert
            Assert.Equal(expectedId, history.Id);
            Assert.Equal(expectedWinner, history.WinnerName);
            Assert.Equal(expectedLoser, history.LoserName);
            Assert.True(history.IsWin);
        }

        [Fact]
        public void GameHistory_Constructor_AssignsPropertiesCorrectly_WhenMatchIsDraw()
        {
            // Arrange
            int expectedId = 42;
            string expectedWinner = string.Empty; 
            string expectedLoser = string.Empty;
            bool expectedIsWin = false;

            // Act
            var history = new GameHistory(expectedId, expectedWinner, expectedLoser, expectedIsWin);

            // Assert
            Assert.Equal(expectedId, history.Id);
            Assert.Equal(string.Empty, history.WinnerName);
            Assert.Equal(string.Empty, history.LoserName);
            Assert.False(history.IsWin);
        }
    }
}
