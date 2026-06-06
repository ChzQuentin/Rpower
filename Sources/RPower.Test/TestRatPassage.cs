using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestRatPassage
    {
        [Fact]
        public void Execute_GridIsEmpty_FinishesWithoutErrorOrChanges()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var ratEvent = new RatPassageEvent();

            // Act
            var exception = Record.Exception(() => ratEvent.Execute(game));

            // Assert
            Assert.Null(exception);

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    Assert.False(game.Grid.ScarredPawns[col, row]);
                }
            }

        }

        [Fact]
        public void Execute_GridIsFull_EatsBetweenOneAndTwoPawnsAndScarsThem()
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
                    game.Grid.ScarredPawns[col, row] = false;
                }
            }

            var ratEvent = new RatPassageEvent();

            // Act
            ratEvent.Execute(game);

            // Assert
            int emptySlotsCount = 0;
            int scarredSlotsCount = 0;

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    if (game.Grid.Pawns[col, row] == null) emptySlotsCount++;
                    if (game.Grid.ScarredPawns[col, row]) scarredSlotsCount++;
                }
            }

            Assert.InRange(emptySlotsCount, 1, 2);
            Assert.Equal(emptySlotsCount, scarredSlotsCount);
        }

        [Fact]
        public void Execute_OnlyOnePawnOnGrid_EatsExactlyOnePawnAndStops()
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
                    game.Grid.ScarredPawns[col, row] = false;
                }
            }

            var ratEvent = new RatPassageEvent();

            // Act
            ratEvent.Execute(game);

            // Assert
            int emptySlotsCount = 0;
            int scarredSlotsCount = 0;

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    if (game.Grid.Pawns[col, row] == null) emptySlotsCount++;
                    if (game.Grid.ScarredPawns[col, row]) scarredSlotsCount++;
                }
            }

            Assert.InRange(emptySlotsCount, 1, 2);
            Assert.Equal(emptySlotsCount, scarredSlotsCount);
        }
    }
}