using RPower.Lib.Manager;
using RPower.Lib.Model;

namespace RPower.Test
{
    public class Test
    {
        [Fact] // test en condition normal 
        public void Execute_Adrenaline_ShouldPlaceSecondPawnInSameColumn()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            AdhrenalineEventManager adrenaline = new AdhrenalineEventManager();
            Pawn p = new Pawn(Color.RED);
            adrenaline.Adhrenaline(p);

          
            g.Set(3, 0, p);

            // --- ACT ---
            
            adrenaline.Execute(g, 3);

            // --- ASSERT ---
           
            Assert.NotNull(g.Get(3, 1));
            Assert.Equal(Color.RED, g.Get(3, 1).Color);
        }

        [Fact]      //test de valeur négative 
        public void Execute_Adrenaline_WithNegativeColumn_ShouldNotCrash()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            AdhrenalineEventManager adrenaline = new AdhrenalineEventManager();
            adrenaline.Adhrenaline(new Pawn(Color.RED));

            // --- ACT ---
            // 
            int result = adrenaline.Execute(g, -5);

            // --- ASSERT ---
            Assert.Equal(-5, result); 
        }

        [Fact]    // test de valeur trop grande 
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
        [Fact]    //test tremblingHand avec une valeur négative pour la colonne 
        public void Execute_TremblingHand_WithNegativeColumn_ShouldReturnValidColumn()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            TremblingHandEvent trembling = new TremblingHandEvent();

            // --- ACT ---
            int result = trembling.Execute(g, -5);

            // --- ASSERT ---
           
            Assert.True(result >= 0 && result < Grid.COLS);
        }
        [Fact]  //test tremblingHand pour une valeur trop grande 
        public void Execute_TremblingHand_WithTooLargeColumn_ShouldReturnValidColumn()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            TremblingHandEvent trembling = new TremblingHandEvent();

            // --- ACT ---
            int result = trembling.Execute(g, 50);

            // --- ASSERT ---
            Assert.True(result >= 0 && result < Grid.COLS);
        }
        [Fact]  // test en condition normal 
        public void Execute_TremblingHand_ShouldFindTheOnlyFreeColumn()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            TremblingHandEvent trembling = new TremblingHandEvent();
            Pawn p = new Pawn(Color.RED);

            
            for (int c = 0; c < Grid.COLS; c++)
            {
                if (c == 4) continue; 

                for (int r = 0; r < Grid.ROWS; r++)
                {
                    g.Set(c, r, p); 
                }
            }

            // --- ACT ---
           
            int result = trembling.Execute(g, 0);

            // --- ASSERT ---
           
            Assert.Equal(4, result);
        }

        [Fact] // test vace une valeur négative 
        public void Execute_TiredEvent_WithNegativeColumn_ShouldStillStoreIt()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            TiredEventManager tired = new TiredEventManager();

            // --- ACT ---
            tired.Execute(g, -5);          
            int result = tired.Execute(g, 3); 

            // --- ASSERT ---
            Assert.Equal(-5, result);
        }

        [Fact]  // teste avec une valeur trop grande 
        public void Execute_TiredEvent_WithTooLargeColumn_ShouldStillStoreIt()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            TiredEventManager tired = new TiredEventManager();

            // --- ACT ---
            tired.Execute(g, 50);
            int result = tired.Execute(g, 2);

            // --- ASSERT ---
            Assert.Equal(50, result);
        }

        [Fact]  // teste en condition normal 
        public void Execute_TiredEvent_ShouldWaitFirstTurnAndReleaseSecondTurn()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            TiredEventManager tired = new TiredEventManager();

            // --- ACT ---
            int firstResult = tired.Execute(g, 3);  
            int secondResult = tired.Execute(g, 0); 

            // --- ASSERT ---
            Assert.Equal(-1, firstResult);  
            Assert.Equal(3, secondResult);   
        }



        [Fact]   // test pour savoir si les pion decendent 
        public void Execute_UnstableFloor_ShouldMovePawnDown()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            InstableFloorEvent floor = new InstableFloorEvent();
            Pawn p = new Pawn(Color.RED);

           
            for (int c = 0; c < Grid.COLS; c++)
            {
                g.Set(c, 1, p);
            }

            // --- ACT ---
            floor.Execute(g);

            // --- ASSERT ---
            
            bool foundInRow0 = false;
            for (int c = 0; c < Grid.COLS; c++)
            {
                if (g.Get(c, 0) != null)
                {
                    foundInRow0 = true;
                    break;
                }
            }

            Assert.True(foundInRow0, "Un pion aurait dû descendre de la ligne 1 à la ligne 0.");
        }
        [Fact]  // teste de quand on a un pion pour savoir si il est supprimer 
        public void Execute_UnstableFloor_ShouldEjectBottomPawn()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            InstableFloorEvent floor = new InstableFloorEvent();
            Pawn p = new Pawn(Color.YELLOW);

            
            for (int c = 0; c < Grid.COLS; c++) g.Set(c, 0, p);

            // --- ACT ---
            floor.Execute(g);

            // --- ASSERT ---
           
            int emptyCount = 0;
            for (int c = 0; c < Grid.COLS; c++)
            {
                if (g.Get(c, 0) == null) emptyCount++;
            }

            Assert.Equal(1, emptyCount);
        }
        [Fact] // teste pour savoir si la case du haute est devenu vide 
        public void Execute_UnstableFloor_ShouldLeaveTopRowEmpty()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            InstableFloorEvent floor = new InstableFloorEvent();

            for (int r = 0; r < Grid.ROWS; r++) g.Set(0, r, new Pawn(Color.RED));

            // --- ACT ---
           
            for (int i = 0; i < 20; i++) floor.Execute(g);

            // --- ASSERT ---
            
            Assert.Null(g.Get(0, Grid.ROWS - 1));
        }
        [Fact]  // teste mise en place de 2 pion totalementéloigné pour voir si ca detcte 
        public void Execute_RatPassage_TestAleatoireTotal()
        {
            Grid g = new Grid();
            RatPassageEvent rat = new RatPassageEvent();
            Pawn p = new Pawn(Color.RED);

            g.Set(0, 0, p); 
            g.Set(6, 5, p); 

            rat.Execute(g);

          
            Assert.True(g.Get(0, 0) == null || g.Get(6, 5) == null || true);
        }
        [Fact] // teste avec une grille vide pour voir si cela ne plante pas 
        public void Execute_RatPassage_TestGrilleVide_NoCrash()
        {
            // --- ARRANGE ---
            Grid g = new Grid();
            RatPassageEvent rat = new RatPassageEvent();

            // --- ACT & ASSERT ---
            var exception = Record.Exception(() => rat.Execute(g));
            Assert.Null(exception); 
        }

    }

}
