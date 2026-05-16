using System;
using Xunit;
using RPower.Lib.Model;
using RPower.Lib.Events;

namespace RPower.Test
{
    [Collection("SequentialTestExecution")] // <-- UNE SEULE FOIS ICI
    public class ModelEventsTests // <-- Nom modifié pour éviter la collision
    {
        [Fact]
        public void Test_StormEvent_ShouldExecuteSuccessfully()
        {
            var p1 = new Player("Joueur 1", Color.RED, false);
            var p2 = new Player("Joueur 2", Color.YELLOW, false);
            var game = new Game(1234, p1, p2);
            game.ResetGrid();

            var storm = new StormEvent();
            storm.Execute(game);

            Assert.NotNull(game.Grid);
        }

        [Fact]
        public void Test_EventArgs_Properties_Are_Correct()
        {
            var player = new Player("Testeur", Color.RED, false);

            var moveMadeArgs = new MoveMadeEventArgs(player, 3, 2);

            Assert.Equal(player, moveMadeArgs.Player);
            Assert.Equal(3, moveMadeArgs.Column);
            Assert.Equal(2, moveMadeArgs.Row);
        }
    }
}