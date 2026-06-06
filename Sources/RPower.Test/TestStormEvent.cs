using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestStormEvent
    {
        [Fact]
        public void Execute_ColumnHasPawns_RemovesAllPawnsInThatColumn()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    game.Grid.Pawns[col, row] = new Pawn(player.Color);
                }
            }

            var stormEvent = new StormEvent();

            // Act
            stormEvent.Execute(game);

            // Assert
            bool anEmptyColumnExists = false;

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                bool isColumnEmpty = true;
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    if (game.Grid.Pawns[col, row] != null)
                    {
                        isColumnEmpty = false;
                        break;
                    }
                }
                if (isColumnEmpty)
                {
                    anEmptyColumnExists = true;
                    break;
                }
            }

            Assert.True(anEmptyColumnExists);
        }

        [Fact]
        public void Execute_GridIsEmpty_DoesNotCrashAndGridRemainsEmpty()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);

            var stormEvent = new StormEvent();

            // Act
            var exception = Record.Exception(() => stormEvent.Execute(game));

            // Assert
            Assert.Null(exception);

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    Assert.Null(game.Grid.Pawns[col, row]);
                }
            }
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

            var stormEvent = new StormEvent();

            // Act
            var exception = Record.Exception(() => stormEvent.Execute(game));

            // Assert
            Assert.Null(exception);
        }
    }
}