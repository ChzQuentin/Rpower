using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestAdhrenalineEvent
    {
        [Fact]
        public void Execute_ColumnIsFull_DoesNotPlacePawnOrCrash()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int targetColumn = 0;

            for (int row = 0; row < Grid.ROWS; row++)
            {
                game.Grid.Pawns[targetColumn, row] = new Pawn(player.Color);
            }

            game.AddMove(new Move(player.Name, targetColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var adrenalineEvent = new AdrenalineEvent();

            // Act
            adrenalineEvent.Execute(game);

            // Assert
            Assert.Equal(player.Color, game.Grid.Pawns[targetColumn, Grid.ROWS - 1]!.Color);
        }

        [Fact]  
        public void Execute_OneSlotLeftAtTopRow_PlacesPawnInLastRow()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int targetColumn = 2;

            for (int row = 0; row < Grid.ROWS - 1; row++)
            {
                game.Grid.Pawns[targetColumn, row] = new Pawn(player.Color);
            }

            game.AddMove(new Move(player.Name, targetColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var adrenalineEvent = new AdrenalineEvent();

            // Act
            adrenalineEvent.Execute(game);

            // Assert
            Assert.NotNull(game.Grid.Pawns[targetColumn, Grid.ROWS - 1]);
            Assert.Equal(player.Color, game.Grid.Pawns[targetColumn, Grid.ROWS - 1]!.Color);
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

            var adrenalineEvent = new AdrenalineEvent();

            
            var exception = Record.Exception(() => adrenalineEvent.Execute(game));
            Assert.Null(exception);
        }
    }
}