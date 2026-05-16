using RPower.Lib.Model;
using Xunit;

namespace RPower.Test
{
    public class GameModelTests
    {
        [Fact]
        public void Game_WinningCondition_DéfautEst4()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            Assert.Equal(4, game.WinningCondition);
        }

        [Fact]
        public void Game_WinningCondition_Modifiable()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            game.WinningCondition = 3;
            Assert.Equal(3, game.WinningCondition);
        }

        [Fact]
        public void Game_IsColumnBlocked_NonBloquée_RetourneFalse()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            Assert.False(game.IsColumnBlocked(0));
        }

        [Fact]
        public void Game_IsColumnBlocked_Bloquée_RetourneTrue()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            game.BlockedColumns[2] = 3;
            Assert.True(game.IsColumnBlocked(2));
        }

        [Fact]
        public void Game_DecrementBlockedColumns_DécrèmenteLaValeur()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            game.BlockedColumns[0] = 2;
            game.DecrementBlockedColumns();
            Assert.Equal(1, game.BlockedColumns[0]);
        }

        [Fact]
        public void Game_DecrementBlockedColumns_SupprimeQuandAtteintZéro()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            game.BlockedColumns[0] = 1;
            game.DecrementBlockedColumns();
            Assert.False(game.BlockedColumns.ContainsKey(0));
        }

        [Fact]
        public void Game_DecrementBlockedColumns_PlusieursColonnes_ToutesGérées()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            game.BlockedColumns[0] = 1;
            game.BlockedColumns[3] = 2;
            game.DecrementBlockedColumns();
            Assert.False(game.BlockedColumns.ContainsKey(0));
            Assert.True(game.BlockedColumns.ContainsKey(3));
            Assert.Equal(1, game.BlockedColumns[3]);
        }

        [Fact]
        public void Game_ResetGrid_VideLaGrille()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            game.Grid.Set(0, 0, new Pawn(Color.RED));
            game.ResetGrid();
            Assert.Null(game.Grid.Get(0, 0));
        }

        [Fact]
        public void Game_ResetGrid_NouvelleGrilleVide()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            for (int x = 0; x < Grid.COLS; x++)
                for (int y = 0; y < Grid.ROWS; y++)
                    game.Grid.Set(x, y, new Pawn(Color.RED));
            game.ResetGrid();
            Assert.False(game.Grid.IsGridFull());
        }

        [Fact]
        public void Game_GetCurrentPlayerObject_RetourneJoueurCorrect()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            game.CurrentPlayerName = "J2";
            Player? p = game.GetCurrentPlayerObject();
            Assert.NotNull(p);
            Assert.Equal("J2", p.Name);
        }

        [Fact]
        public void Game_GetCurrentPlayerObject_J1ParDéfaut()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            Player? p = game.GetCurrentPlayerObject();
            Assert.NotNull(p);
            Assert.Equal("J1", p.Name);
        }

        [Fact]
        public void Game_LastMove_InitialiséSansNull()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            Assert.NotNull(game.LastMove);
        }

        [Fact]
        public void Game_Joueurs_CouleursBienAssignées()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            Assert.Equal(Color.RED, game.Players[0].Color);
            Assert.Equal(Color.YELLOW, game.Players[1].Color);
        }

        [Fact]
        public void Game_ConstructeurAvecPlayers_AssigneBien()
        {
            var p1 = new Player("Alice", Color.RED);
            var p2 = new Player("Bob", Color.YELLOW, true);
            var game = new Game(99, p1, p2);
            Assert.Same(p1, game.Players[0]);
            Assert.Same(p2, game.Players[1]);
            Assert.Equal(99, game.Id);
        }
    }
}