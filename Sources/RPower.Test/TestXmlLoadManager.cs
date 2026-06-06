using RPower.Xml;

namespace RPower.Test
{
    public class TestXmlLoadManager
    {
        [Fact]
        public void LoadGame_WhenFileDoesNotExist_ReturnsNull()
        {
            Thread.Sleep(50);

            // Arrange
            var loadManager = new XmlLoadManager();
            int nonExistentSlot = 999;

            // Act
            var result = loadManager.LoadGame(nonExistentSlot);

            // Assert
            Assert.Null(result); 
        }

        [Fact]
        public void LoadHistory_WhenFileDoesNotExist_ReturnsNull()
        {
            Thread.Sleep(100);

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

            if (Directory.Exists(XmlSaveManager.SaveDirectory))
            {
                var files = Directory.GetFiles(XmlSaveManager.SaveDirectory, "Game_*.xml");
                foreach (var file in files) File.Delete(file);

                var historyPath = XmlSaveManager.GetHistoryPath();
                if (File.Exists(historyPath)) File.Delete(historyPath);
            }

            // Act
            var result = loadManager.ListGames();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}