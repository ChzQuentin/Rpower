using RPower.Xml;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestXmlLoadManager : System.IDisposable 
    {
        public TestXmlLoadManager()
        {
            if (!Directory.Exists(XmlSaveManager.SaveDirectory))
            {
                Directory.CreateDirectory(XmlSaveManager.SaveDirectory);
            }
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
        public void LoadGame_WhenFileDoesNotExist_ReturnsNull()
        {
            // Arrange
            var loadManager = new XmlLoadManager();
            int nonExistentSlot = 999; // Un slot qui n'existe pas

            // Act
            var result = loadManager.LoadGame(nonExistentSlot);

            // Assert
            Assert.Null(result); 
        }

        [Fact]
        public void LoadHistory_WhenFileDoesNotExist_ReturnsNull()
        {
            // Arrange
            var loadManager = new XmlLoadManager();
            var historyPath = XmlSaveManager.GetHistoryPath();

            if (File.Exists(historyPath)) File.Delete(historyPath);

            // Act
            var result = loadManager.LoadHistory();

            // Assert
            Assert.Null(result); 
        }

        [Fact]
        public void ListGames_WhenDirectoryIsEmpty_ReturnsEmptyArray()
        {
            // Arrange
            var loadManager = new XmlLoadManager();
           
            Dispose();

            // Act
            var result = loadManager.ListGames();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}
