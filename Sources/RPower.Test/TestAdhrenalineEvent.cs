using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestAdhrenalineEvent
    {
        [Fact]     // Colonne déjà pleine ,Le 2ème pion déborde
        public void Execute_ColumnIsFull_DoesNotPlacePawnOrCrash()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int targetColumn = 0;

            // Remplir complètement la colonne cible
            for (int row = 0; row < Grid.ROWS; row++)
            {
                game.Grid.Pawns[targetColumn, row] = new Pawn(player.Color);
            }

            // Ajouter le dernier coup via le constructeur et la méthode AddMove
            game.AddMove(new Move(player.Name, targetColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var adrenalineEvent = new AdrenalineEvent();

            // Act
            adrenalineEvent.Execute(game);

            // Assert
            // On vérifie que le sommet de la colonne n'a pas été écrasé ou modifié hors limite
            Assert.Equal(player.Color, game.Grid.Pawns[targetColumn, Grid.ROWS - 1].Color);
        }

        [Fact]  
        public void Execute_OneSlotLeftAtTopRow_PlacesPawnInLastRow()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int targetColumn = 2;

            // Remplir la colonne sauf la toute dernière ligne (Grid.ROWS - 1)
            for (int row = 0; row < Grid.ROWS - 1; row++)
            {
                game.Grid.Pawns[targetColumn, row] = new Pawn(player.Color);
            }

            // Ajouter le dernier coup
            game.AddMove(new Move(player.Name, targetColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var adrenalineEvent = new AdrenalineEvent();

            // Act
            adrenalineEvent.Execute(game);

            // Assert
            // Le pion doit être placé sur la dernière ligne disponible
            Assert.NotNull(game.Grid.Pawns[targetColumn, Grid.ROWS - 1]);
            Assert.Equal(player.Color, game.Grid.Pawns[targetColumn, Grid.ROWS - 1].Color);
        }

        [Theory]   // test avec des colonnes invalides
        [InlineData(-1)]
        [InlineData(20)] // Test avec une colonne très grande hors limites (ex: 20 alors qu'il y a 7 colonnes)
        public void Execute_InvalidColumnIndex_ReturnsImmediatelyWithoutError(int invalidColumn)
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            // Simuler un coup hors limites
            game.AddMove(new Move(player.Name, invalidColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var adrenalineEvent = new AdrenalineEvent();

            
            // Le test réussit si aucune exception n'est levée le return a fonctionné
            var exception = Record.Exception(() => adrenalineEvent.Execute(game));
            Assert.Null(exception);
        }



    }
}
