using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace TestManagers
{
    public class WinCheckerTests
    {
        [Fact] //1
        //Réussite
        public void IsGameFull_GrilleVide_RetourneFalse()
        {
            // Arrange
            var winChecker = new WinChecker();
            var grid = new Grid();

            // Act
            var result = winChecker.IsGameFull(grid);

            // Assert
            Assert.False(result);
        }

        [Fact] //2
        //Réussite
        public void IsGameFull_GrillePleine_RetourneTrue()
        {
            // Arrange
            var winChecker = new WinChecker();
            var grid = new Grid();
            for (int x = 0; x < Grid.COLS; x++)
            {
                for (int y = 0; y < Grid.ROWS; y++)
                {
                    grid.Set(x, y, new Pawn(Color.YELLOW));
                }
            }

            // Act
            var result = winChecker.IsGameFull(grid);

            // Assert
            Assert.True(result);
        }

        [Fact] //3
        //Réussite
        public void CheckWin_GrilleVide_RetourneNull()
        {
            // Arrange
            var winChecker = new WinChecker();
            var grid = new Grid();

            // Act
            var result = winChecker.CheckWin(grid);

            // Assert
            Assert.Null(result);
        }

        [Fact] //4
        //Réussite
        public void CheckWin_QuatreHorizontaux_AfficheSansException()
        {
            // Arrange
            var winChecker = new WinChecker();
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.YELLOW));
            grid.Set(1, 0, new Pawn(Color.YELLOW));
            grid.Set(2, 0, new Pawn(Color.YELLOW));
            grid.Set(3, 0, new Pawn(Color.YELLOW));

            // Act & Assert
            var exception = Record.Exception(() => winChecker.CheckWin(grid));
            Assert.Null(exception);
        }

        [Fact] //5
        //Réussite
        public void CheckWin_QuatreVerticaux_AfficheSansException()
        {
            // Arrange
            var winChecker = new WinChecker();
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(0, 1, new Pawn(Color.RED));
            grid.Set(0, 2, new Pawn(Color.RED));
            grid.Set(0, 3, new Pawn(Color.RED));

            // Act & Assert
            var exception = Record.Exception(() => winChecker.CheckWin(grid));
            Assert.Null(exception);
        }

        [Fact] //6
        //Réussite
        public void CheckWin_QuatreDiagonale_AfficheSansException()
        {
            // Arrange
            var winChecker = new WinChecker();
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.YELLOW));
            grid.Set(1, 1, new Pawn(Color.YELLOW));
            grid.Set(2, 2, new Pawn(Color.YELLOW));
            grid.Set(3, 3, new Pawn(Color.YELLOW));

            // Act & Assert
            var exception = Record.Exception(() => winChecker.CheckWin(grid));
            Assert.Null(exception);
        }

        [Fact] //7
        //Réussite
        public void CheckWin_TroisAligne_RetourneNull()
        {
            // Arrange
            var winChecker = new WinChecker();
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.YELLOW));
            grid.Set(1, 0, new Pawn(Color.YELLOW));
            grid.Set(2, 0, new Pawn(Color.YELLOW));

            // Act
            var result = winChecker.CheckWin(grid);

            // Assert
            Assert.Null(result);
        }
    }
}