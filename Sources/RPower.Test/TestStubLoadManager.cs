using RPower.Lib.Models;
using RPower.Stub;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestStubLoadManager
    {
        [Fact]
        public void ListGames_ReturnsArrayWithFiveSlots()
        {
            // Arrange
            var loadManager = new StubLoadManager();

            // Act
            var games = loadManager.ListGames();

            // Assert
            Assert.NotNull(games);
            Assert.Equal(5, games.Length);

           
            Assert.NotNull(games[0]); 
            Assert.NotNull(games[1]); 
            Assert.Null(games[2]);    
        }

        [Fact]
        public void LoadGame_WithValidSlot_ReturnsCorrectGame()
        {
            // Arrange
            var loadManager = new StubLoadManager();

            // Act et Assert
            Game? game0 = loadManager.LoadGame(0);
            Game? game1 = loadManager.LoadGame(1);

            Assert.NotNull(game0);
            Assert.Equal(0, game0.Slot);

            Assert.NotNull(game1);
            Assert.Equal(1, game1.Slot);
        }

        [Fact]
        public void LoadGame_WithOutOfBoundsSlot_ThrowsIndexOutOfRangeException()
        {
            // Arrange
            var loadManager = new StubLoadManager();

            // Act et Assert
         
            Assert.Throws<System.IndexOutOfRangeException>(() => loadManager.LoadGame(5));
        }

        [Fact]
        public void LoadHistory_ReturnsPopulatedHistoryArray()
        {
            // Arrange
            var loadManager = new StubLoadManager();

            // Act
            var history = loadManager.LoadHistory();

            // Assert
            Assert.NotNull(history);
            Assert.Equal(GameHistory.HISTORY_SIZE, history.Length);

            
            Assert.NotNull(history[0]);
            Assert.Equal("M. Battache", history[0].WinnerName);
            Assert.False(history[0].IsWin);

            Assert.NotNull(history[1]);
            Assert.Equal("Bot", history[1].WinnerName);

            Assert.NotNull(history[2]);
            Assert.Equal("M.Battache", history[2].WinnerName);
            Assert.True(history[2].IsWin);
        }
    }
}
