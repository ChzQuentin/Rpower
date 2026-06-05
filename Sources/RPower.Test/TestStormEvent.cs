using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestStormEvent
    {
        [Fact]   /// verifie si la colonne est réellment vide 
        public void Execute_ColumnHasPawns_RemovesAllPawnsInThatColumn()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            // On remplit TOUTES les colonnes de pions pour être sûr que,  peu importe la colonne choisie par le Random, elle contienne des pions.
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
            // On cherche s'il existe une colonne désormais complètement vide (toutes les lignes à null)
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

            // La tempête a dû vider entièrement au moins une colonne
            Assert.True(anEmptyColumnExists);
        }
        [Fact]  // execution sur une grille vide 
        public void Execute_GridIsEmpty_DoesNotCrashAndGridRemainsEmpty()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            // game.Grid.Pawns est laissé entièrement vide (tous à null)

            var stormEvent = new StormEvent();

            // Act
            var exception = Record.Exception(() => stormEvent.Execute(game));

            // Assert
            Assert.Null(exception); // Pas de crash

            // Vérifier que tout est resté à null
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

            // Ajouter un coup hors limites dans l'historique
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
