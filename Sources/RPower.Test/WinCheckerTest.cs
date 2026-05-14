using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace TestManagers
{
    public class WinCheckerTests
    {
        [Fact]
        public void IsWinner_GrilleVide_RetourneFalse()
        {
            // Arrange
            var winManager = new WinManager();
            var grid = new Grid();

            // Act
            bool result = winManager.IsWinner(grid);

            // Assert
            Assert.False(result); // OK : booléen
        }

        [Fact]
        public void IsWinner_QuatreHorizontaux_RetourneTrue()
        {
            // Arrange
            var winManager = new WinManager();
            var grid = new Grid();
            // On aligne 4 pions jaunes sur la première ligne
            grid.Set(0, 0, new Pawn(Color.YELLOW));
            grid.Set(1, 0, new Pawn(Color.YELLOW));
            grid.Set(2, 0, new Pawn(Color.YELLOW));
            grid.Set(3, 0, new Pawn(Color.YELLOW));

            // Act
            bool result = winManager.IsWinner(grid);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void GetWinner_GrilleVide_RetourneNull()
        {
            // Arrange
            var winManager = new WinManager();
            // GetWinner a besoin d'un objet Game
            var game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);

            // Act
            var winner = winManager.GetWinner(game);

            // Assert
            Assert.Null(winner); // Ici Assert.Null fonctionne car GetWinner renvoie un objet Player
        }

        [Fact]
        public void IsWinner_TroisAligne_RetourneFalse()
        {
            // Arrange
            var winManager = new WinManager();
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(1, 0, new Pawn(Color.RED));
            grid.Set(2, 0, new Pawn(Color.RED));

            // Act
            bool result = winManager.IsWinner(grid);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsWinner_DiagonaleGagnante_RetourneTrue()
        {
            // Arrange
            var winManager = new WinManager();
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.YELLOW));
            grid.Set(1, 1, new Pawn(Color.YELLOW));
            grid.Set(2, 2, new Pawn(Color.YELLOW));
            grid.Set(3, 3, new Pawn(Color.YELLOW));

            // Act
            bool result = winManager.IsWinner(grid);

            // Assert
            Assert.True(result);
        }
    }
}