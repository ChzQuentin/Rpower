using RPower.Lib.Models;
using RPower.Xml;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestXmlSaveAndLoad : System.IDisposable
    {
        public TestXmlSaveAndLoad()
        {
            
            Directory.CreateDirectory(XmlSaveManager.SaveDirectory);
        }

        public void Dispose()
        {
           
            if (Directory.Exists(XmlSaveManager.SaveDirectory))
            {
                var files = Directory.GetFiles(XmlSaveManager.SaveDirectory, "Game_*.xml");
                foreach (var file in files) File.Delete(file);

                var historyPath = XmlSaveManager.GetHistoryPath();
                if (File.Exists(historyPath)) File.Delete(historyPath);
            }
        }

        [Fact]
        public void SaveGame_And_LoadGame_FullFlow_WorksPerfectly()
        {
            // Arrange
            var saveManager = new XmlSaveManager();
            var loadManager = new XmlLoadManager();
            int testSlot = 3;

            string[] playerNames = { "Rayane", "Axel" };
            var originalGame = new Game(playerNames, isBot: false);
            originalGame.CurrentPlayerName = "Rayane";

            // Act 
            saveManager.SaveGame(testSlot, originalGame);

            // Assert
            string expectedPath = XmlSaveManager.GetGamePath(testSlot);
            Assert.True(File.Exists(expectedPath));

            // Act
            var loadedGame = loadManager.LoadGame(testSlot);

            // Assert 
            Assert.NotNull(loadedGame);
            Assert.Equal(testSlot, loadedGame.Slot);
            Assert.Equal("Rayane", loadedGame.CurrentPlayerName);
        }

        [Fact]
        public void SaveHistory_And_LoadHistory_FullFlow_WorksPerfectly()
        {
            // Arrange
            var saveManager = new XmlSaveManager();
            var loadManager = new XmlLoadManager();

            var histories = new GameHistory[]
            {
                new GameHistory(1, "Rayane", "Bot", true),
                new GameHistory(2, "Axel", "Quentin", false)
            };

            // Act 
            saveManager.SaveHistory(histories);

            // Assert -
            string expectedPath = XmlSaveManager.GetHistoryPath();
            Assert.True(File.Exists(expectedPath));

            // Act 
            var loadedHistories = loadManager.LoadHistory();

            // Assert 
            Assert.NotNull(loadedHistories);
            Assert.Equal(2, loadedHistories.Length);
            Assert.Equal("Rayane", loadedHistories[0].WinnerName);
            Assert.True(loadedHistories[0].IsWin);
            Assert.Equal("Axel", loadedHistories[1].WinnerName);
            Assert.False(loadedHistories[1].IsWin);
        }
    }
}
