using RPower.Lib.Managers;
using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestGameManager
    {
        [Fact]
        public void PlayTurn_ValidColumn_PlacesPawnAndSwitchesPlayer()
        {
            // Arrange
            var gameManager = new GameManager();
            string[] players = { "Joueur1", "Joueur2" };
            gameManager.NewGame(players, isBot: false);

            int chosenColumn = 3;
            string initialPlayer = gameManager.Game!.CurrentPlayerName;

            // Act
            gameManager.PlayTurn(chosenColumn);

            // Assert
            bool pawnFound = false;
            for (int row = 0; row < Grid.ROWS; row++)
            {
                if (gameManager.Game.Grid.Pawns[chosenColumn, row] != null)
                {
                    pawnFound = true;
                    break;
                }
            }
            Assert.True(pawnFound, "Aucun pion n'a été trouvé dans la colonne jouée.");

            Assert.NotEqual(initialPlayer, gameManager.Game.CurrentPlayerName);
        }

        [Fact]
        public void PlayTurn_WinningMove_EndsGameWithoutSwitchingPlayer()
        {
            // Arrange
            var gameManager = new GameManager();
            string[] players = { "Joueur1", "Joueur2" };
            gameManager.NewGame(players, isBot: false);

            int winningColumn = 1;
            var currentPlayerColor = gameManager.Game!.Players[0].Color;

            gameManager.Game.Grid.Pawns[winningColumn, 0] = new Pawn(currentPlayerColor);
            gameManager.Game.Grid.Pawns[winningColumn, 1] = new Pawn(currentPlayerColor);
            gameManager.Game.Grid.Pawns[winningColumn, 2] = new Pawn(currentPlayerColor);

            string currentPlayerBeforeMove = gameManager.Game.CurrentPlayerName; // "Joueur1"

            // Act
            gameManager.PlayTurn(winningColumn);

            // Assert
            Assert.Equal(currentPlayerBeforeMove, gameManager.Game.CurrentPlayerName);
        }

        [Fact]
        public void PlayTurn_GameNotInitialized_ThrowsArgumentNullException()
        {
            // Arrange
            var gameManager = new GameManager();
           

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => gameManager.PlayTurn(3));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(20)]
        public void PlayTurn_InvalidColumnIndex_ThrowsIndexOutOfRangeException(int invalidColumn)
        {
            // Arrange
            var gameManager = new GameManager();
            string[] players = { "Joueur1", "Joueur2" };
            gameManager.NewGame(players, isBot: false);

            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() => gameManager.PlayTurn(invalidColumn));
        }
    }
}