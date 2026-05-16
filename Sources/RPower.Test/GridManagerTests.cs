using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace RPower.Test
{
    public class GridManagerTests
    {
        private readonly GridManager _gm = new GridManager();

        [Fact]
        public void AddPawn_ColonneValide_RetourneTrue()
        {
            var grid = new Grid();
            Assert.True(_gm.AddPawn(grid, 0, false));
        }

        [Fact]
        public void AddPawn_ColonneNégative_RetourneFalse()
        {
            var grid = new Grid();
            Assert.False(_gm.AddPawn(grid, -1, false));
        }

        [Fact]
        public void AddPawn_ColonneTropGrande_RetourneFalse()
        {
            var grid = new Grid();
            Assert.False(_gm.AddPawn(grid, Grid.COLS, false));
        }

        [Fact]
        public void AddPawn_ColonnePleine_RetourneFalse()
        {
            var grid = new Grid();
            for (int r = 0; r < Grid.ROWS; r++) grid.Set(0, r, new Pawn(Color.RED));
            Assert.False(_gm.AddPawn(grid, 0, false));
        }

        [Fact]
        public void AddPawn_IsBot_ColonneValide_RetourneTrue()
        {
            var grid = new Grid();
            Assert.True(_gm.AddPawn(grid, 3, true));
        }

        [Fact]
        public void IsGridFull_GrilleVide_RetourneFalse()
        {
            var grid = new Grid();
            Assert.False(_gm.IsGridFull(grid));
        }

        [Fact]
        public void IsGridFull_GrilleRemplie_RetourneTrue()
        {
            var grid = new Grid();
            for (int x = 0; x < Grid.COLS; x++)
                for (int y = 0; y < Grid.ROWS; y++)
                    grid.Set(x, y, new Pawn(Color.RED));
            Assert.True(_gm.IsGridFull(grid));
        }

        [Fact]
        public void IsGridFull_UneColonneVide_RetourneFalse()
        {
            var grid = new Grid();
            for (int x = 0; x < Grid.COLS - 1; x++)
                for (int y = 0; y < Grid.ROWS; y++)
                    grid.Set(x, y, new Pawn(Color.RED));
            Assert.False(_gm.IsGridFull(grid));
        }

        [Fact]
        public void IsColumnFull_ColonneVide_RetourneFalse()
        {
            var grid = new Grid();
            Assert.False(_gm.IsColumnFull(grid, 0, 0));
        }

        [Fact]
        public void IsColumnFull_ColonnePleine_RetourneTrue()
        {
            var grid = new Grid();
            for (int r = 0; r < Grid.ROWS; r++) grid.Set(0, r, new Pawn(Color.YELLOW));
            Assert.True(_gm.IsColumnFull(grid, 0, 0));
        }

        [Fact]
        public void FindFirstEmptyRow_GrilleVide_RetourneZero()
        {
            var grid = new Grid();
            Assert.Equal(0, _gm.FindFirstEmptyRow(grid, 0));
        }

        [Fact]
        public void FindFirstEmptyRow_UnPionEnBas_RetourneUn()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            Assert.Equal(1, _gm.FindFirstEmptyRow(grid, 0));
        }

        [Fact]
        public void FindFirstEmptyRow_ColonnePresquePleine_RetourneDernièreLigne()
        {
            var grid = new Grid();
            for (int r = 0; r < Grid.ROWS - 1; r++) grid.Set(0, r, new Pawn(Color.RED));
            Assert.Equal(Grid.ROWS - 1, _gm.FindFirstEmptyRow(grid, 0));
        }

        [Fact]
        public void FindFirstEmptyRow_DifférentesColonnes_IndépendanteEntrElles()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(0, 1, new Pawn(Color.RED));
            Assert.Equal(0, _gm.FindFirstEmptyRow(grid, 1));
        }

        [Fact]
        public void CompactColumn_PionEnHaut_TombeEnBas()
        {
            var grid = new Grid();
            grid.Set(0, 2, new Pawn(Color.RED));
            _gm.CompactColumn(grid, 0);
            Assert.NotNull(grid.Get(0, 0));
            Assert.Null(grid.Get(0, 2));
        }

        [Fact]
        public void CompactColumn_ColonneVide_NeCrashePas()
        {
            var grid = new Grid();
            var ex = Record.Exception(() => _gm.CompactColumn(grid, 3));
            Assert.Null(ex);
        }

        [Fact]
        public void CompactColumn_PionsConsécutifs_OrdreConservé()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(0, 1, new Pawn(Color.YELLOW));
            _gm.CompactColumn(grid, 0);
            Assert.Equal(Color.RED, grid.Get(0, 0)!.Color);
            Assert.Equal(Color.YELLOW, grid.Get(0, 1)!.Color);
        }

        [Fact]
        public void CompactColumn_TrouAuMilieu_CombleLeTrou()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            // trou en ligne 1
            grid.Set(0, 2, new Pawn(Color.YELLOW));
            _gm.CompactColumn(grid, 0);
            Assert.NotNull(grid.Get(0, 0));
            Assert.NotNull(grid.Get(0, 1));
            Assert.Null(grid.Get(0, 2));
        }

        [Fact]
        public void DropPawn_LignesValides_RetourneTrue()
        {
            var grid = new Grid();
            grid.Set(0, 3, new Pawn(Color.RED));
            Assert.True(_gm.DropPawn(grid, 0, 3, 0));
        }

        [Fact]
        public void DropPawn_LigneNégative_RetourneFalse()
        {
            var grid = new Grid();
            Assert.False(_gm.DropPawn(grid, 0, -1, 0));
        }

        [Fact]
        public void DropPawn_LigneCibleNégative_RetourneFalse()
        {
            var grid = new Grid();
            Assert.False(_gm.DropPawn(grid, 0, 0, -1));
        }

        [Fact]
        public void DropPawn_DéplaceBienLePion()
        {
            var grid = new Grid();
            var pawn = new Pawn(Color.RED);
            grid.Set(0, 3, pawn);
            _gm.DropPawn(grid, 0, 3, 0);
            Assert.Null(grid.Get(0, 3));
            Assert.NotNull(grid.Get(0, 0));
        }
    }
}
