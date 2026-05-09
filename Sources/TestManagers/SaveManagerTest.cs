using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace TestManagers
{
    public class SaveManagerTests
    {
        //[Fact] //1
        ////Réussite
        //public void ListSlots_AucuneSauvegarde_RetourneListeVide()
        //{
        //    // Arrange
        //    var saveManager = new SaveManager();

        //    // Act
        //    var result = saveManager.ListSlots();

        //    // Assert
        //    Assert.Empty(result);
        //}

        [Fact] //2
        //Réussite
        public void Save_SlotValide_CreeFichier()
        {
            // Arrange
            var saveManager = new SaveManager();

            // Act
            saveManager.Save(1);
            var slots = saveManager.ListSlots();

            // Assert
            Assert.Contains(1, slots);
        }

        [Fact] //3
        //Echec
        public void Save_SlotInvalide_AfficheSansException()
        {
            // Arrange
            var saveManager = new SaveManager();

            // Act & Assert
            var exception = Record.Exception(() => saveManager.Save(99));
            Assert.Null(exception);
        }

        [Fact] //4
        //Echec
        public void Save_SlotZero_AfficheSansException()
        {
            // Arrange
            var saveManager = new SaveManager();

            // Act & Assert
            var exception = Record.Exception(() => saveManager.Save(0));
            Assert.Null(exception);
        }

        [Fact] //5
        //Réussite
        public void ListSlots_ApresDeuxSauvegardes_RetourneDeuxSlots()
        {
            // Arrange
            var saveManager = new SaveManager();

            // Act
            saveManager.Save(2);
            saveManager.Save(4);
            var result = saveManager.ListSlots();

            // Assert
            Assert.Contains(2, result);
            Assert.Contains(4, result);
        }

        [Fact] //6
        //Echec
        public void Load_SlotVide_LeveFileNotFoundException()
        {
            // Arrange
            var saveManager = new SaveManager();

            // Act & Assert
            Assert.Throws<FileNotFoundException>(() => saveManager.Load(3));
        }

        [Fact] //7
        //Echec
        public void Load_SlotInvalide_LeveArgumentOutOfRangeException()
        {
            // Arrange
            var saveManager = new SaveManager();

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => saveManager.Load(99));
        }
    }
}