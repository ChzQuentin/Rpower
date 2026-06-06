using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestPanicEevent
    {
        [Fact] 
        public void Execute_LastMoveNotInCentralColumn_ReturnsImmediately()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int safeColumn = 1;

            game.Grid.Pawns[safeColumn, 0] = new Pawn(player.Color);
            game.AddMove(new Move(player.Name, safeColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var panicEvent = new PanicEvent();

            // Act
            panicEvent.Execute(game);

            // Assert
            Assert.NotNull(game.Grid.Pawns[safeColumn, 0]);
            Assert.Equal(safeColumn, game.Moves[^1].YAxis);
        }

        [Fact]
        public void Execute_LastMoveInCentralColumn_MovesPawnToFirstAvailableColumn()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int centralColumn = 3;

            game.Grid.Pawns[centralColumn, 0] = new Pawn(player.Color);
            game.AddMove(new Move(player.Name, centralColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var panicEvent = new PanicEvent();

            // Act
            panicEvent.Execute(game);

            // Assert
            Assert.Null(game.Grid.Pawns[centralColumn, 0]);
            Assert.NotNull(game.Grid.Pawns[0, 0]);
            Assert.Equal(player.Color, game.Grid.Pawns[0, 0]!.Color);
            Assert.Equal(0, game.Moves[^1].YAxis);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(20)]
        public void Execute_InvalidColumnIndex_ReturnsImmediatelyWithoutError(int invalidColumn)
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            game.AddMove(new Move(player.Name, invalidColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var panicEvent = new PanicEvent();

            // Act
            var exception = Record.Exception(() => panicEvent.Execute(game));

            // Assert
            Assert.Null(exception);
            Assert.Equal(invalidColumn, game.Moves[^1].YAxis);
        }
    }
}