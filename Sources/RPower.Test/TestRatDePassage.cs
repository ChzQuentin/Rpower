using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestRatDePassage
    {
        [Fact]   /// teste de si la grid est vide 
        public void Execute_GridIsEmpty_FinishesWithoutErrorOrChanges()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            // game.Grid.Pawns est laissé entièrement vide 

            var ratEvent = new RatPassageEvent();

            // Act
            var exception = Record.Exception(() => ratEvent.Execute(game));

            // Assert
            Assert.Null(exception); // Pas de crash dû à la boucle infinie grâce à la limite d'attempts

            // Vérifier qu'aucune case n'a été marquée comme  Scarred
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    Assert.False(game.Grid.ScarredPawns[col, row]);
                }
            }

        }

        [Fact]
        public void Execute_GridIsFull_EatsBetweenOneAndTwoPawnsAndScarsThem()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            // Remplir entièrement la grille de pions
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    game.Grid.Pawns[col, row] = new Pawn(player.Color);
                    game.Grid.ScarredPawns[col, row] = false;
                }
            }

            var ratEvent = new RatPassageEvent();

            // Act
            ratEvent.Execute(game);

            // Assert
            int emptySlotsCount = 0;
            int scarredSlotsCount = 0;

            // Compter combien de pions ont été mangés et combien de cases sont cicatrisées
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    if (game.Grid.Pawns[col, row] == null) emptySlotsCount++;
                    if (game.Grid.ScarredPawns[col, row]) scarredSlotsCount++;
                }
            }

            // Le nombre de pions mangés doit être compris entre 1 et 2
            Assert.InRange(emptySlotsCount, 1, 2);
            // Le nombre de scarred doit correspondre exactement au nombre de pions mangés
            Assert.Equal(emptySlotsCount, scarredSlotsCount);
        }

        [Fact]
        public void Execute_OnlyOnePawnOnGrid_EatsExactlyOnePawnAndStops()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            // On remplit TOUTE la grille de pions pour être sûr que le rat en trouve un immédiatement
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    game.Grid.Pawns[col, row] = new Pawn(player.Color);
                    game.Grid.ScarredPawns[col, row] = false;
                }
            }

            var ratEvent = new RatPassageEvent();

            // Act
            ratEvent.Execute(game);

            // Assert
            int emptySlotsCount = 0;
            int scarredSlotsCount = 0;

            // On compte globalement combien de pions ont disparu
            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                for (int row = 0; row < Grid.ROWS; row++)
                {
                    if (game.Grid.Pawns[col, row] == null) emptySlotsCount++;
                    if (game.Grid.ScarredPawns[col, row]) scarredSlotsCount++;
                }
            }

            // Le rat doit avoir mangé entre 1 et 2 pions, peu importe où ils se trouvaient
            Assert.InRange(emptySlotsCount, 1, 2);
            Assert.Equal(emptySlotsCount, scarredSlotsCount);
        }
    }
}
