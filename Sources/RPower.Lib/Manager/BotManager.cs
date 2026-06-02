using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;
using System.Collections.Generic;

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
            Assert.True(col >= 0 && col < Grid.COLUMNS);
        }

        [Fact]
        public void ChooseColumn_BotGagneEnUnCoup_ChoisitLaColonneGagnante()
        {
            var grid = new Grid();
            // Alignement horizontal au sol (ligne 0) nécessitant la colonne 3 pour gagner (4 alignés)
            grid.Pawns[0, 0] = new Pawn(Color.RED);
            grid.Pawns[1, 0] = new Pawn(Color.RED);
            grid.Pawns[2, 0] = new Pawn(Color.RED);
            
            Assert.Equal(3, _bot.ChooseColumn(grid, Color.RED));
        }

        [Fact]
        public void ChooseColumn_AdversaireGagneEnUnCoup_BlockeLaMenace()
        {
            var grid = new Grid();
            // L'adversaire menace de gagner en colonne 3
            grid.Pawns[0, 0] = new Pawn(Color.YELLOW);
            grid.Pawns[1, 0] = new Pawn(Color.YELLOW);
            grid.Pawns[2, 0] = new Pawn(Color.YELLOW);
            
            Assert.Equal(3, _bot.ChooseColumn(grid, Color.RED));
        }

        [Fact]
        public void ChooseColumn_ToutesColonnesPleinesSaufUne_ChoisitCelleLibre()
        {
            var grid = new Grid();
            for (int c = 0; c < Grid.COLUMNS; c++)
            {
                if (c == 4) continue;
                for (int r = 0; r < Grid.ROWS; r++) 
                {
                    grid.Pawns[c, r] = new Pawn(Color.RED);
                }
            }
            Assert.Equal(4, _bot.ChooseColumn(grid, Color.YELLOW));
        }

        [Fact]
        public void ChooseColumn_VictoirePrioritaireSurBlocage()
        {
            var grid = new Grid();
            // Le Bot peut gagner en colonne 3 (ligne 0)
            grid.Pawns[0, 0] = new Pawn(Color.RED);
            grid.Pawns[1, 0] = new Pawn(Color.RED);
            grid.Pawns[2, 0] = new Pawn(Color.RED);
            
            // L'adversaire peut AUSSI gagner en colonne 6 (ligne 0)
            grid.Pawns[4, 0] = new Pawn(Color.YELLOW);
            grid.Pawns[5, 0] = new Pawn(Color.YELLOW);
            grid.Pawns[6, 0] = new Pawn(Color.YELLOW);
            
            // Le bot doit prioriser SA victoire (colonne 3) plutôt que le blocage (colonne 3 de l'adversaire ou autre)
            Assert.Equal(3, _bot.ChooseColumn(grid, Color.RED));
        }

        [Fact]
        public void HasThreeInRow_TroisAlignésHorizontal_RetourneTrue()
        {
            var grid = new Grid();
            grid.Pawns[0, 0] = new Pawn(Color.RED);
            grid.Pawns[1, 0] = new Pawn(Color.RED);
            grid.Pawns[2, 0] = new Pawn(Color.RED);
            
            Assert.True(_bot.HasThreeInRow(grid, Color.RED));
        }

        [Fact]
        public void HasThreeInRow_TroisAlignésVertical_RetourneTrue()
        {
            var grid = new Grid();
            grid.Pawns[0, 0] = new Pawn(Color.RED);
            grid.Pawns[0, 1] = new Pawn(Color.RED);
            grid.Pawns[0, 2] = new Pawn(Color.RED);
            
            Assert.True(_bot.HasThreeInRow(grid, Color.RED));
        }

        [Fact]
        public void HasThreeInRow_DeuxSeulement_RetourneFalse()
        {
            var grid = new Grid();
            grid.Pawns[0, 0] = new Pawn(Color.RED);
            grid.Pawns[1, 0] = new Pawn(Color.RED);
            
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
            grid.Pawns[0, 0] = new Pawn(Color.YELLOW);
            grid.Pawns[1, 0] = new Pawn(Color.YELLOW);
            grid.Pawns[2, 0] = new Pawn(Color.YELLOW);
            
            Assert.False(_bot.HasThreeInRow(grid, Color.RED));
        }

        [Fact]
        public void OpponentHasThreeInRow_AdversaireTroisAlignés_RetourneTrue()
        {
            var grid = new Grid();
            grid.Pawns[0, 0] = new Pawn(Color.YELLOW);
            grid.Pawns[1, 0] = new Pawn(Color.YELLOW);
            grid.Pawns[2, 0] = new Pawn(Color.YELLOW);
            
            Assert.True(_bot.OpponentHasThreeInRow(grid, Color.RED));
        }

        [Fact]
        public void OpponentHasThreeInRow_AdversaireDeux_RetourneFalse()
        {
            var grid = new Grid();
            grid.Pawns[0, 0] = new Pawn(Color.YELLOW);
            grid.Pawns[1, 0] = new Pawn(Color.YELLOW);
            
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