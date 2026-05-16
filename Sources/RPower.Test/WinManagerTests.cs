using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace RPower.Test
{
    public class WinManagerTests
    {
        private readonly WinManager _win = new WinManager();

        [Fact]
        public void IsWinner_GrilleVide_RetourneFalse()
        {
            var grid = new Grid();
            Assert.False(_win.IsWinner(grid));
        }

        [Fact]
        public void IsWinner_TroisAlignésHorizontal_RetourneFalse()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(1, 0, new Pawn(Color.RED));
            grid.Set(2, 0, new Pawn(Color.RED));
            Assert.False(_win.IsWinner(grid));
        }

        [Fact]
        public void IsWinner_QuatreHorizontal_RetourneTrue()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.YELLOW));
            grid.Set(1, 0, new Pawn(Color.YELLOW));
            grid.Set(2, 0, new Pawn(Color.YELLOW));
            grid.Set(3, 0, new Pawn(Color.YELLOW));
            Assert.True(_win.IsWinner(grid));
        }

        [Fact]
        public void IsWinner_QuatreVertical_RetourneTrue()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(0, 1, new Pawn(Color.RED));
            grid.Set(0, 2, new Pawn(Color.RED));
            grid.Set(0, 3, new Pawn(Color.RED));
            Assert.True(_win.IsWinner(grid));
        }

        [Fact]
        public void IsWinner_DiagonaleMontante_RetourneTrue()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.YELLOW));
            grid.Set(1, 1, new Pawn(Color.YELLOW));
            grid.Set(2, 2, new Pawn(Color.YELLOW));
            grid.Set(3, 3, new Pawn(Color.YELLOW));
            Assert.True(_win.IsWinner(grid));
        }

        [Fact]
        public void IsWinner_DiagonaleDescendante_RetourneTrue()
        {
            var grid = new Grid();
            grid.Set(3, 0, new Pawn(Color.RED));
            grid.Set(2, 1, new Pawn(Color.RED));
            grid.Set(1, 2, new Pawn(Color.RED));
            grid.Set(0, 3, new Pawn(Color.RED));
            Assert.True(_win.IsWinner(grid));
        }

        [Fact]
        public void IsWinner_CouleursMélangées_RetourneFalse()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(1, 0, new Pawn(Color.YELLOW));
            grid.Set(2, 0, new Pawn(Color.RED));
            grid.Set(3, 0, new Pawn(Color.YELLOW));
            Assert.False(_win.IsWinner(grid));
        }

        [Fact]
        public void IsWinner_CinqAlignés_RetourneTrue()
        {
            var grid = new Grid();
            for (int i = 0; i < 5; i++) grid.Set(i, 0, new Pawn(Color.RED));
            Assert.True(_win.IsWinner(grid));
        }

        [Fact]
        public void GetWinner_GrilleVide_RetourneNull()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            Assert.Null(_win.GetWinner(game));
        }

        [Fact]
        public void GetWinner_Joueur1Gagne_RetourneJoueur1()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            for (int i = 0; i < 4; i++) game.Grid.Set(i, 0, new Pawn(Color.RED));
            var winner = _win.GetWinner(game);
            Assert.NotNull(winner);
            Assert.Equal("J1", winner!.Name);
        }

        [Fact]
        public void GetWinner_Joueur2Gagne_RetourneJoueur2()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            for (int i = 0; i < 4; i++) game.Grid.Set(i, 0, new Pawn(Color.YELLOW));
            var winner = _win.GetWinner(game);
            Assert.NotNull(winner);
            Assert.Equal("J2", winner!.Name);
        }

        [Fact]
        public void IsWinnerWithCondition_TroisAlignés_Condition3_RetourneTrue()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(1, 0, new Pawn(Color.RED));
            grid.Set(2, 0, new Pawn(Color.RED));
            Assert.True(_win.IsWinnerWithCondition(grid, 3));
        }

        [Fact]
        public void IsWinnerWithCondition_TroisAlignés_Condition4_RetourneFalse()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(1, 0, new Pawn(Color.RED));
            grid.Set(2, 0, new Pawn(Color.RED));
            Assert.False(_win.IsWinnerWithCondition(grid, 4));
        }

        [Fact]
        public void GetWinnerWithCondition_SuddenDeath_TroisSuffisent()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            game.WinningCondition = 3;
            game.Grid.Set(0, 0, new Pawn(Color.RED));
            game.Grid.Set(1, 0, new Pawn(Color.RED));
            game.Grid.Set(2, 0, new Pawn(Color.RED));
            var winner = _win.GetWinnerWithCondition(game, 3);
            Assert.NotNull(winner);
            Assert.Equal("J1", winner!.Name);
        }

        [Fact]
        public void GetWinnerWithCondition_SuddenDeath_DeuxInsuffisants()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            game.Grid.Set(0, 0, new Pawn(Color.RED));
            game.Grid.Set(1, 0, new Pawn(Color.RED));
            Assert.Null(_win.GetWinnerWithCondition(game, 3));
        }
    }
}
