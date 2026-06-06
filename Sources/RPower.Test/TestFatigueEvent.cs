using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestFatigueEvent
    {
        [Theory]
        [InlineData(-1)]
        [InlineData(20)]
        public void Execute_InvalidColumnIndex_ReturnsImmediatelyWithoutErrorOrModification(int invalidColumn)
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            game.AddMove(new Move(player.Name, invalidColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var fatigueEvent = new FatigueEvent();

            // Act
            var exception = Record.Exception(() => fatigueEvent.Execute(game));

            // Assert
            Assert.Null(exception);
            Assert.Single(game.Moves);
        }

        [Fact]
        public void Execute_ValidMove_RemovesHighestPawnAndDeletesMoveFromHistory()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int targetColumn = 3;

            game.Grid.Pawns[targetColumn, 0] = new Pawn(player.Color);

            game.Grid.Pawns[targetColumn, 1] = new Pawn(player.Color);
            game.AddMove(new Move(player.Name, targetColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var fatigueEvent = new FatigueEvent();

            // Act
            fatigueEvent.Execute(game);

            // Assert
            Assert.Null(game.Grid.Pawns[targetColumn, 1]);
            Assert.NotNull(game.Grid.Pawns[targetColumn, 0]);
            Assert.Empty(game.Moves);
        }
    }
}