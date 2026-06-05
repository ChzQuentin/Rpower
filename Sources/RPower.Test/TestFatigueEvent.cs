using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestFatigueEvent
    {
        [Theory]  // teste de colonnes invalides 
        [InlineData(-1)]
        [InlineData(20)]
        public void Execute_InvalidColumnIndex_ReturnsImmediatelyWithoutErrorOrModification(int invalidColumn)
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            // Simuler le coup invalide
            game.AddMove(new Move(player.Name, invalidColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var fatigueEvent = new FatigueEvent();

            // Act
            var exception = Record.Exception(() => fatigueEvent.Execute(game));

            // Assert
            Assert.Null(exception);
            Assert.Single(game.Moves); // Le coup n'est pas retiré de la liste car abandon immédiat
        }

        [Fact]
        public void Execute_ValidMove_RemovesHighestPawnAndDeletesMoveFromHistory()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int targetColumn = 3;

            // Placer un premier pion "ancien" au sol
            game.Grid.Pawns[targetColumn, 0] = new Pawn(player.Color);

            // Placer le deuxième pion (le coup actuel qui va subir la fatigue)
            game.Grid.Pawns[targetColumn, 1] = new Pawn(player.Color);
            game.AddMove(new Move(player.Name, targetColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var fatigueEvent = new FatigueEvent();

            // Act
            fatigueEvent.Execute(game);

            // Assert
            Assert.Null(game.Grid.Pawns[targetColumn, 1]); // Le dernier pion posé doit être supprimé (devenu null)
            Assert.NotNull(game.Grid.Pawns[targetColumn, 0]); // Le premier pion plus ancien doit rester intact
            Assert.Empty(game.Moves); // Le coup doit être retiré de l'historique
        }
    }
}
