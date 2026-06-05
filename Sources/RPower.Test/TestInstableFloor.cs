using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestInstableFloor
    {
        [Fact]  /// test si cela marche si les pion decendent de une case 
        public void Execute_ColumnHasPawns_ShiftsPawnsDownAndRemovesTopPawn()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            // On remplit TOUTES les colonnes avec 2 pions pour être sûr de toucher la cible du Random.
            // Ligne 0 : Pion Rouge / Ligne 1 : Pion Jaune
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
                // Si le pion de la ligne 0 est devenu le pion Jaune qui était en ligne 1, le décalage a eu lieu
                if (game.Grid.Pawns[col, 0] == yellowPawn)
                {
                    shiftingDetected = true;
                    // On vérifie que la ligne 1 a bien été mise à null 
                    Assert.Null(game.Grid.Pawns[col, Grid.ROWS - 1]);
                    break;
                }
            }

            Assert.True(shiftingDetected);
        }
        [Fact]   // test sur une clonne vide 
        public void Execute_GridIsEmpty_DoesNotCrashAndGridRemainsEmpty()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);

            var floorEvent = new UnstableFloorEvent();

            // Act
            var exception = Record.Exception(() => floorEvent.Execute(game));

            // Assert
            Assert.Null(exception); // Pas de crash

            // Vérifier que la grille est restée entièrement vide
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
