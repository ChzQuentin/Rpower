using RPower.Lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Test
{
    public class TestTremblingHand
    {
        [Fact] // test pour voir si le pion s'est bien dépalcer 
        public void Execute_ValidMove_MovesPawnToAnotherColumnAndUpdatesHistory()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];
            int originalColumn = 3;

            // Placer le pion dans la colonne initiale
            game.Grid.Pawns[originalColumn, 0] = new Pawn(player.Color);
            game.AddMove(new Move(player.Name, originalColumn));
            game.Turn = 1;
            game.CurrentPlayerName = player.Name;

            var tremblingEvent = new TremblingHandEvent();

            // Act
            tremblingEvent.Execute(game);

            // Assert
            // Le pion doit avoir quitté sa case d'origine
            Assert.Null(game.Grid.Pawns[originalColumn, 0]);

            // On vérifie qu'il a atterri dans une colonne différente, tout en bas donc ligne 0
            int totalPawnsFound = 0;
            int destinationColumn = -1;

            for (int col = 0; col < Grid.COLUMNS; col++)
            {
                if (game.Grid.Pawns[col, 0] != null)
                {
                    totalPawnsFound++;
                    destinationColumn = col;
                }
            }

            Assert.Equal(1, totalPawnsFound);
            Assert.NotEqual(originalColumn, destinationColumn);
           
            Assert.Equal(destinationColumn, game.Moves[^1].YAxis);
        }

        [Fact]   // test pour savoir si le pionse deplace alors que la colonne est plein 
        public void Execute_AdjacentColumnsAreFullOrBlocked_FindsAlternativeValidColumn()
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            // On joue en colonne 0 
            int originalColumn = 0;
            game.Grid.Pawns[originalColumn, 0] = new Pawn(player.Color);
            game.AddMove(new Move(player.Name, originalColumn));
            game.Turn = 1;

            // On bloque ou remplit complètement la colonne 1 
            for (int row = 0; row < Grid.ROWS; row++)
            {
                game.Grid.Pawns[1, row] = new Pawn(player.Color);
            }

            var tremblingEvent = new TremblingHandEvent();

            // Act
            tremblingEvent.Execute(game);

            // Assert
            // Le pion a bien été déplacé malgré l'impossibilité d'aller à gauche ou à droite
            Assert.Null(game.Grid.Pawns[originalColumn, 0]);

            // Le coup enregistré ne doit être ni la colonne 0, ni la colonne 1
            Assert.NotEqual(0, game.Moves[^1].YAxis);
            Assert.NotEqual(1, game.Moves[^1].YAxis);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(20)]
        public void Execute_InvalidLastMoveInHistory_ThrowsIndexOutOfRangeException(int invalidColumn)
        {
            // Arrange
            string[] playerNames = { "Joueur1", "Joueur2" };
            var game = new Game(playerNames, isBot: false);
            var player = game.Players[0];

            // Simuler un coup hors limites dans l'historique
            game.AddMove(new Move(player.Name, invalidColumn));
            game.Turn = 1;

            var tremblingEvent = new TremblingHandEvent();

           
         
            Assert.Throws<IndexOutOfRangeException>(() => tremblingEvent.Execute(game));
        }
    }
}
