using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestTremblingHand
    {
        [Fact] 
        public void Execute_ValidMove_MovesPawnToAnotherColumnAndUpdatesHistory()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int originalColumn = 3;

            game.Grid.Pawns[originalColumn, 0] = new Pawn(player.Color);
            game.AddMove(new Move(player.Name, originalColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var tremblingEvent = new TremblingHandEvent();

            // Act
            tremblingEvent.Execute(game);

            // Assert
            Assert.Null(game.Grid.Pawns[originalColumn, 0]);

            int totalPawnsFound = 0;
            int destinationColumn = -1;

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                if (game.Grid.Pawns[col, 0] != null)
                {
                    totalPawnsFound++;
                    destinationColumn = col;
                }
            }

            Assert.Equal(1, totalPawnsFound);
            Assert.NotEqual(originalColumn, destinationColumn);
           
            Assert.Equal(destinationColumn, game.Moves[^1].YAxis);
        }

        [Fact] 
        public void Execute_AdjacentColumnsAreFullOrBlocked_FindsAlternativeValidColumn()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            int originalColumn = 0;
            game.Grid.Pawns[originalColumn, 0] = new Pawn(player.Color);
            game.AddMove(new Move(player.Name, originalColumn));
            game.Turn = 1;

            for (int row = 0; row < Grid.ROWS; row++)
            {
                game.Grid.Pawns[1, row] = new Pawn(player.Color);
            }

            var tremblingEvent = new TremblingHandEvent();

            // Act
            tremblingEvent.Execute(game);

            // Assert
            Assert.Null(game.Grid.Pawns[originalColumn, 0]);

            Assert.NotEqual(0, game.Moves[^1].YAxis);
            Assert.NotEqual(1, game.Moves[^1].YAxis);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(20)]
        public void Execute_InvalidLastMoveInHistory_ThrowsIndexOutOfRangeException(int invalidColumn)
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            game.AddMove(new Move(player.Name, invalidColumn));
            game.Turn = 1;

            var tremblingEvent = new TremblingHandEvent();

            Assert.Throws<IndexOutOfRangeException>(() => tremblingEvent.Execute(game));
        }
    }
}