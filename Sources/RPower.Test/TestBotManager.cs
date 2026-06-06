using RPower.Lib.Managers;
using RPower.Lib.Models;

namespace RPower.Test
{
    public class TestBotManager
    {
        [Fact]    //HasThreeInRow  Cette méthode doit renvoyer true si le bot possède au moins un alignement de 3 pions(horizontal, vertical ou diagonal).
        public void HasThreeInRow_BotHasThreeAligned_ReturnsTrue()
        {
            // Arrange
            var grid = new Grid();
            var botManager = new BotManager();
            var botColor = Color.RED;

            // Simulation d'un alignement horizontal de 3 pions pour le bot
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

            // Des pions dispersés qui ne font pas un alignement de 3
            grid.Pawns[0, 0] = new Pawn(botColor);
            grid.Pawns[2, 1] = new Pawn(botColor);

            // Act
            bool result = botManager.HasThreeInRow(grid, botColor);

            // Assert
            Assert.False(result);
        }
        [Fact]   // OpponentHasThreeInRow  Cette méthode doit détecter si l'adversaire (la couleur opposée) possède un alignement de 3 pions.
        public void OpponentHasThreeInRow_OpponentHasThreeAligned_ReturnsTrue()
        {
            // Arrange
            var grid = new Grid();
            var botManager = new BotManager();
            var botColor = Color.RED; // Le bot est Rouge, l'adversaire est donc Jaune (YELLOW)
            var opponentColor = Color.YELLOW;

            // L'adversaire aligne 3 pions verticalement
            grid.Pawns[3, 0] = new Pawn(opponentColor);
            grid.Pawns[3, 1] = new Pawn(opponentColor);
            grid.Pawns[3, 2] = new Pawn(opponentColor);

            // Act
            bool result = botManager.OpponentHasThreeInRow(grid, botColor);

            // Assert
            Assert.True(result);
        }
        [Fact]
        //ChooseColumn Cette méthode gère les priorités : d'abord gagner, ensuite bloquer, et enfin jouer au hasard.
        public void ChooseColumn_WinningMoveAvailable_ReturnsWinningColumn()
        {
            // Arrange
            var grid = new Grid();
            var botManager = new BotManager();
            var botColor = Color.RED;
            int expectedWinningColumn = 1;

            // Le bot a 3 pions alignés verticalement en colonne 1 (il peut gagner à la ligne 3)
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

            // L'adversaire a 3 pions alignés verticalement en colonne 5 (danger immédiat)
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

            // On bloque ou remplit toutes les colonnes SAUF la colonne 4
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                if (col == 4) continue;
                grid.BlockColumn(col); // Colonne indisponible
            }

            // Act
            int chosenColumn = botManager.ChooseColumn(grid, botColor);

            // Assert
            // La colonne 4 étant la seule option légale restante, le bot doit la choisir
            Assert.Equal(4, chosenColumn);
        }
    }
}