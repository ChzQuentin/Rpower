using RPower.Lib.Manager;
using RPower.Lib.Model;

namespace RPower.Test
{
    public class Test
    {
        [Fact]
        public void Execute_Adrenaline_ShouldPlaceSecondPawnInSameColumn()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            AdhrenalineEventManager adrenaline = new AdhrenalineEventManager();
            Pawn p = new Pawn(Color.RED);
            adrenaline.Adhrenaline(p);

            // On pré-remplit la ligne 0
            g.Set(3, 0, p);

            // --- ACT ---
            // L'event va chercher la prochaine ligne vide (la ligne 1)
            adrenaline.Execute(g, 3);

            // --- ASSERT ---
            // On vérifie que la ligne 1 contient bien le pion bonus
            Assert.NotNull(g.Get(3, 1));
            Assert.Equal(Color.RED, g.Get(3, 1).Color);
        }

        [Fact]      //teste de valeur négative 
        public void Execute_Adrenaline_WithNegativeColumn_ShouldNotCrash()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            AdhrenalineEventManager adrenaline = new AdhrenalineEventManager();
            adrenaline.Adhrenaline(new Pawn(Color.RED));

            // --- ACT ---
            // Si ton code n'a pas de IF de sécurité, ce test va échouer (Exception)
            int result = adrenaline.Execute(g, -5);

            // --- ASSERT ---
            Assert.Equal(-5, result); // On vérifie qu'il a juste ignoré et renvoyé la valeur
        }

        [Fact]    // teste de valeur trop grande 
        public void Execute_Adrenaline_WithTooLargeColumn_ShouldNotCrash()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            AdhrenalineEventManager adrenaline = new AdhrenalineEventManager();
            adrenaline.Adhrenaline(new Pawn(Color.RED));

            // --- ACT ---
            int result = adrenaline.Execute(g, 20);

            // --- ASSERT ---
            Assert.Equal(20, result);
        }
    }
}
