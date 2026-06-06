using RPower.Lib.Managers;
using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestWinManager
    {
        [Fact]
        public void IsWinner_HorizontalAlignmentOfFour_ReturnsTrue()
        {
            // Arrange
            var grid = new Grid();
            var winManager = new WinManager();
            var color = Color.RED;

            grid.Pawns[0, 0] = new Pawn(color);
            grid.Pawns[1, 0] = new Pawn(color);
            grid.Pawns[2, 0] = new Pawn(color);
            grid.Pawns[3, 0] = new Pawn(color);

            // Act
            bool hasWinner = winManager.IsWinner(grid);

            // Assert
            Assert.True(hasWinner);
        }

        [Fact]
        public void IsWinner_DiagonalAlignmentOfFour_ReturnsTrue()
        {
            // Arrange
            var grid = new Grid();
            var winManager = new WinManager();
            var color = Color.YELLOW;

            grid.Pawns[0, 0] = new Pawn(color);
            grid.Pawns[1, 1] = new Pawn(color);
            grid.Pawns[2, 2] = new Pawn(color);
            grid.Pawns[3, 3] = new Pawn(color);

            // Act
            bool hasWinner = winManager.IsWinner(grid);

            // Assert
            Assert.True(hasWinner);
        }

        [Fact]
        public void GetWinnerName_WithWinningGrid_ReturnsCorrectPlayerName()
        {
            // Arrange
            string[] playerNames = { "Alice", "Bob" };
            var game = new Game(playerNames, isBot: false);
            var winManager = new WinManager();

            game.Players[0].Color = Color.RED;
            game.Players[1].Color = Color.YELLOW;

            game.Grid.Pawns[4, 0] = new Pawn(Color.YELLOW);
            game.Grid.Pawns[4, 1] = new Pawn(Color.YELLOW);
            game.Grid.Pawns[4, 2] = new Pawn(Color.YELLOW);
            game.Grid.Pawns[4, 3] = new Pawn(Color.YELLOW);

            // Act
            string winnerName = winManager.GetWinnerName(game);

            // Assert
            Assert.Equal("Bob", winnerName);
        }
    }
}