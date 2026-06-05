using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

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

            // L'événement doit toujours bloquer exactement 3 colonnes
            Assert.Equal(3, blockedColumnsCount);
        }
        [Fact]
        public void Execute_ExistingBlockedColumns_ResetsOldBlocksBeforeAddingNewOnes()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);

            // On bloque manuellement toutes les colonnes au départ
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

            // Les anciens blocages ont été effacés, il ne reste que les 3 nouveaux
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

            // Ajouter un coup hors limites pour vérifier qu'il n'interfère pas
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
