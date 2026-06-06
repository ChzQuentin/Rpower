using RPower.Lib.Managers;
using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestBotManager
    {
        [Fact]
        public void HasThreeInRow_BotHasThreeAligned_ReturnsTrue()
        {
            // Arrange
            var grid = new Grid();
            var botManager = new BotManager();
            var botColor = Color.RED;

            grid.Pawns[0, 0] = new Pawn(botColor);
            grid.Pawns[1, 0] = new Pawn(botColor);
            grid.Pawns[2, 0] = new Pawn(botColor);

            // Act
            bool result = botManager.HasThreeInRow(grid, botColor);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void HasThreeInRow_BotHasLessWithNoAlignment_ReturnsFalse()
        {
            // Arrange
            var grid = new Grid();
            var botManager = new BotManager();
            var botColor = Color.RED;

            grid.Pawns[0, 0] = new Pawn(botColor);
            grid.Pawns[2, 1] = new Pawn(botColor);

            // Act
            bool result = botManager.HasThreeInRow(grid, botColor);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void OpponentHasThreeInRow_OpponentHasThreeAligned_ReturnsTrue()
        {
            // Arrange
            var grid = new Grid();
            var botManager = new BotManager();
            var botColor = Color.RED;
            var opponentColor = Color.YELLOW;

            grid.Pawns[3, 0] = new Pawn(opponentColor);
            grid.Pawns[3, 1] = new Pawn(opponentColor);
            grid.Pawns[3, 2] = new Pawn(opponentColor);

            // Act
            bool result = botManager.OpponentHasThreeInRow(grid, botColor);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void ChooseColumn_WinningMoveAvailable_ReturnsWinningColumn()
        {
            // Arrange
            var grid = new Grid();
            var botManager = new BotManager();
            var botColor = Color.RED;
            int expectedWinningColumn = 1;

            grid.Pawns[expectedWinningColumn, 0] = new Pawn(botColor);
            grid.Pawns[expectedWinningColumn, 1] = new Pawn(botColor);
            grid.Pawns[expectedWinningColumn, 2] = new Pawn(botColor);

            // Act
            int chosenColumn = botManager.ChooseColumn(grid, botColor);

            // Assert
            Assert.Equal(expectedWinningColumn, chosenColumn);
        }

        [Fact]
        public void ChooseColumn_OpponentCanWin_ReturnsBlockingColumn()
        {
            // Arrange
            var grid = new Grid();
            var botManager = new BotManager();
            var botColor = Color.RED;
            var opponentColor = Color.YELLOW;
            int expectedBlockingColumn = 5;

            grid.Pawns[expectedBlockingColumn, 0] = new Pawn(opponentColor);
            grid.Pawns[expectedBlockingColumn, 1] = new Pawn(opponentColor);
            grid.Pawns[expectedBlockingColumn, 2] = new Pawn(opponentColor);

            // Act
            int chosenColumn = botManager.ChooseColumn(grid, botColor);

            // Assert
            Assert.Equal(expectedBlockingColumn, chosenColumn);
        }

        [Fact]
        public void ChooseColumn_NoImmediateWinOrBlock_ReturnsAnyValidNonBlockedColumn()
        {
            // Arrange
            var grid = new Grid();
            var botManager = new BotManager();
            var botColor = Color.RED;

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                if (col == 4) continue;
                grid.BlockColumn(col);
            }

            // Act
            int chosenColumn = botManager.ChooseColumn(grid, botColor);

            // Assert
            Assert.Equal(4, chosenColumn);
        }
    }
}