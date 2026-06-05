using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestPanicEevent
    {
        [Fact]  /// 
        public void Execute_LastMoveNotInCentralColumn_ReturnsImmediately()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int safeColumn = 1; // Pas la colonne centrale (3)

            // Simuler le coup
            game.Grid.Pawns[safeColumn, 0] = new Pawn(player.Color);
            game.AddMove(new Move(player.Name, safeColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var panicEvent = new PanicEvent();

            // Act
            panicEvent.Execute(game);

            // Assert
            // Le pion ne doit pas avoir bougé de la colonne 1
            Assert.NotNull(game.Grid.Pawns[safeColumn, 0]);
            // L'historique du coup ne doit pas avoir été modifié
            Assert.Equal(safeColumn, game.Moves[^1].YAxis);
        }

        [Fact]
        public void Execute_LastMoveInCentralColumn_MovesPawnToFirstAvailableColumn()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int centralColumn = 3;

            // Placer le pion au centre
            game.Grid.Pawns[centralColumn, 0] = new Pawn(player.Color);
            game.AddMove(new Move(player.Name, centralColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var panicEvent = new PanicEvent();

            // Act
            panicEvent.Execute(game);

            // Assert
            // Le pion doit avoir disparu du centre
            Assert.Null(game.Grid.Pawns[centralColumn, 0]);
            // Selon le code actuel , le pion doit atterrir en colonne 0, ligne 0
            Assert.NotNull(game.Grid.Pawns[0, 0]);
            Assert.Equal(player.Color, game.Grid.Pawns[0, 0].Color);
            // L'historique doit maintenant indiquer la colonne 0
            Assert.Equal(0, game.Moves[^1].YAxis);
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

            // Simuler un coup hors limites dans l'historique
            game.AddMove(new Move(player.Name, invalidColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var panicEvent = new PanicEvent();

            // Act
            var exception = Record.Exception(() => panicEvent.Execute(game));

            // Assert
            // Le test réussit si aucune exception n'est levée (le code gère la sécurité)
            Assert.Null(exception);
            // L'historique ne doit pas avoir changé
            Assert.Equal(invalidColumn, game.Moves[^1].YAxis);
        }
    }
}
