using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestSteamLeakEvent
    {
        [Fact]
        public void Execute_NormalConditions_BlocksExactlyThreeConsecutiveColumns()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);

            var steamLeakEvent = new SteamLeakEvent();

            // Act
            steamLeakEvent.Execute(game);

            // Assert
            int blockedColumnsCount = 0;
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                if (game.Grid.IsColumnBlocked(col))
                {
                    blockedColumnsCount++;
                }
            }

            Assert.Equal(3, blockedColumnsCount);
        }

        [Fact]
        public void Execute_ExistingBlockedColumns_ResetsOldBlocksBeforeAddingNewOnes()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                game.Grid.BlockColumn(col);
            }

            var steamLeakEvent = new SteamLeakEvent();

            // Act
            steamLeakEvent.Execute(game);

            // Assert
            int blockedColumnsCount = 0;
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                if (game.Grid.IsColumnBlocked(col)) blockedColumnsCount++;
            }

            Assert.Equal(3, blockedColumnsCount);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(20)]
        public void Execute_InvalidLastMoveInHistory_DoesNotCrashAndRunsSuccessfully(int invalidColumn)
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            game.AddMove(new Move(player.Name, invalidColumn));
            game.Turn = 1;

            var steamLeakEvent = new SteamLeakEvent();

            // Act
            var exception = Record.Exception(() => steamLeakEvent.Execute(game));

            // Assert
            Assert.Null(exception); 
        }
    }
}