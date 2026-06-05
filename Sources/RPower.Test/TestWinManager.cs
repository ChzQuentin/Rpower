using RPower.Lib.Managers;
using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestWinManager
    {
        [Fact]   /// vérifie que la méthode IsWinner détecte correctement une ligne horizontale de 4 pions de la même couleur.
        public void IsWinner_HorizontalAlignmentOfFour_ReturnsTrue()
        {
            // Arrange
            var grid = new Grid();
            var winManager = new WinManager();
            var color = Color.RED;

            // Aligner 4 pions horizontalement sur la ligne 0 (colonnes 0 à 3)
            grid.Pawns[0, 0] = new Pawn(color);
            grid.Pawns[1, 0] = new Pawn(color);
            grid.Pawns[2, 0] = new Pawn(color);
            grid.Pawns[3, 0] = new Pawn(color);

            // Act
            bool hasWinner = winManager.IsWinner(grid);

            // Assert
            Assert.True(hasWinner);
        }
        [Fact]  // Ce test vérifie la détection d'une ligne diagonale
        public void IsWinner_DiagonalAlignmentOfFour_ReturnsTrue()
        {
            // Arrange
            var grid = new Grid();
            var winManager = new WinManager();
            var color = Color.YELLOW;

            // Aligner 4 pions en diagonale 
            grid.Pawns[0, 0] = new Pawn(color);
            grid.Pawns[1, 1] = new Pawn(color);
            grid.Pawns[2, 2] = new Pawn(color);
            grid.Pawns[3, 3] = new Pawn(color);

            // Act
            bool hasWinner = winManager.IsWinner(grid);

            // Assert
            Assert.True(hasWinner);
        }

        [Fact]// Ce test s'assure que la méthode associe correctement la couleur gagnante détectée sur la grille au nom du bon joueur de la partie.

        
        public void GetWinnerName_WithWinningGrid_ReturnsCorrectPlayerName()
        {
            // Arrange
            string[] playerNames = { "Alice", "Bob" };
            var game = new Game(playerNames, isBot: false);
            var winManager = new WinManager();

            // Configurer les couleurs : Alice est RED, Bob est YELLOW
            game.Players[0].Color = Color.RED;  // Alice
            game.Players[1].Color = Color.YELLOW; // Bob

            // On fait gagner Bob  avec un alignement vertical en colonne 4
            game.Grid.Pawns[4, 0] = new Pawn(Color.YELLOW);
            game.Grid.Pawns[4, 1] = new Pawn(Color.YELLOW);
            game.Grid.Pawns[4, 2] = new Pawn(Color.YELLOW);
            game.Grid.Pawns[4, 3] = new Pawn(Color.YELLOW);

            // Act
            string winnerName = winManager.GetWinnerName(game);

            // Assert
            // Le manager doit renvoyer "Bob" car c'est lui qui a les pions jaunes
            Assert.Equal("Bob", winnerName);
        }
    }
}
