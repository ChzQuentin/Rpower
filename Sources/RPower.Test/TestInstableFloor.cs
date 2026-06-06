using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestInstableFloor
    {
        [Fact]
        public void Execute_ColumnHasPawns_ShiftsPawnsDownAndRemovesTopPawn()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            var redPawn = new Pawn(Color.RED);
            var yellowPawn = new Pawn(Color.YELLOW);

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                game.Grid.Pawns[col, 0] = redPawn;
                game.Grid.Pawns[col, 1] = yellowPawn;
            }

            var floorEvent = new UnstableFloorEvent();

            // Act
            floorEvent.Execute(game);

            // Assert
            bool shiftingDetected = false;

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                if (game.Grid.Pawns[col, 0] == yellowPawn)
                {
                    shiftingDetected = true;
                    Assert.Null(game.Grid.Pawns[col, Grid.ROWS - 1]);
                    break;
                }
            }

            Assert.True(shiftingDetected);
        }
        [Fact]
        public void Execute_GridIsEmpty_DoesNotCrashAndGridRemainsEmpty()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);

            var floorEvent = new UnstableFloorEvent();

            // Act
            var exception = Record.Exception(() => floorEvent.Execute(game));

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
    }
}