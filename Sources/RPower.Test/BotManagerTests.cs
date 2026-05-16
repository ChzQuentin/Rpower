using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace RPower.Test
{
    public class BotManagerTests
    {
        private readonly BotManager _bot = new BotManager();

        [Fact]
        public void ChooseColumn_GrilleVide_RetourneColonneValide()
        {
            var grid = new Grid();
            int col = _bot.ChooseColumn(grid, Color.RED);
            Assert.True(col >= 0 && col < Grid.COLS);
        }

        [Fact]
        public void ChooseColumn_BotGagneEnUnCoup_ChoisitLaColonneGagnante()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(1, 0, new Pawn(Color.RED));
            grid.Set(2, 0, new Pawn(Color.RED));
            Assert.Equal(3, _bot.ChooseColumn(grid, Color.RED));
        }

        [Fact]
        public void ChooseColumn_AdversaireGagneEnUnCoup_BlockeLaMenace()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.YELLOW));
            grid.Set(1, 0, new Pawn(Color.YELLOW));
            grid.Set(2, 0, new Pawn(Color.YELLOW));
            Assert.Equal(3, _bot.ChooseColumn(grid, Color.RED));
        }

        [Fact]
        public void ChooseColumn_ToutesColonnesPleinesSaufUne_ChoisitCelleLibre()
        {
            var grid = new Grid();
            for (int c = 0; c < Grid.COLS; c++)
            {
                if (c == 4) continue;
                for (int r = 0; r < Grid.ROWS; r++) grid.Set(c, r, new Pawn(Color.RED));
            }
            Assert.Equal(4, _bot.ChooseColumn(grid, Color.YELLOW));
        }

        [Fact]
        public void ChooseColumn_VictoirePrioritaireSurBlocage()
        {
            var grid = new Grid();
            // Bot peut gagner en colonne 3
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(1, 0, new Pawn(Color.RED));
            grid.Set(2, 0, new Pawn(Color.RED));
            // Adversaire a aussi 3 alignés (ailleurs)
            grid.Set(0, 1, new Pawn(Color.YELLOW));
            grid.Set(1, 1, new Pawn(Color.YELLOW));
            grid.Set(2, 1, new Pawn(Color.YELLOW));
            // Le bot doit prioriser sa victoire
            Assert.Equal(3, _bot.ChooseColumn(grid, Color.RED));
        }

        [Fact]
        public void HasThreeInRow_TroisAlignésHorizontal_RetourneTrue()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(1, 0, new Pawn(Color.RED));
            grid.Set(2, 0, new Pawn(Color.RED));
            Assert.True(_bot.HasThreeInRow(grid, Color.RED));
        }

        [Fact]
        public void HasThreeInRow_TroisAlignésVertical_RetourneTrue()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(0, 1, new Pawn(Color.RED));
            grid.Set(0, 2, new Pawn(Color.RED));
            Assert.True(_bot.HasThreeInRow(grid, Color.RED));
        }

        [Fact]
        public void HasThreeInRow_DeuxSeulement_RetourneFalse()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.RED));
            grid.Set(1, 0, new Pawn(Color.RED));
            Assert.False(_bot.HasThreeInRow(grid, Color.RED));
        }

        [Fact]
        public void HasThreeInRow_GrilleVide_RetourneFalse()
        {
            var grid = new Grid();
            Assert.False(_bot.HasThreeInRow(grid, Color.RED));
        }

        [Fact]
        public void HasThreeInRow_MauvaiseCouleur_RetourneFalse()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.YELLOW));
            grid.Set(1, 0, new Pawn(Color.YELLOW));
            grid.Set(2, 0, new Pawn(Color.YELLOW));
            Assert.False(_bot.HasThreeInRow(grid, Color.RED));
        }

        [Fact]
        public void OpponentHasThreeInRow_AdversaireTroisAlignés_RetourneTrue()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.YELLOW));
            grid.Set(1, 0, new Pawn(Color.YELLOW));
            grid.Set(2, 0, new Pawn(Color.YELLOW));
            Assert.True(_bot.OpponentHasThreeInRow(grid, Color.RED));
        }

        [Fact]
        public void OpponentHasThreeInRow_AdversaireDeux_RetourneFalse()
        {
            var grid = new Grid();
            grid.Set(0, 0, new Pawn(Color.YELLOW));
            grid.Set(1, 0, new Pawn(Color.YELLOW));
            Assert.False(_bot.OpponentHasThreeInRow(grid, Color.RED));
        }

        [Fact]
        public void OpponentHasThreeInRow_GrilleVide_RetourneFalse()
        {
            var grid = new Grid();
            Assert.False(_bot.OpponentHasThreeInRow(grid, Color.RED));
        }
    }
}
