using RPower.Lib.Manager;
using RPower.Lib.Model;

namespace RPower.Test
{
    public class Test
    {
        [Fact] // test en condition normale
        public void Execute_Adrenaline_ShouldPlaceSecondPawnInSameColumn()
        {
            // --- ARRANGE ---
            // On utilise ton constructeur exact : ID, Nom1, Nom2, Couleur1, Couleur2, Bot1, Bot2
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            game.CurrentPlayerName = "Joueur1";

            game.LastMoveColumn = 3;

            // On récupère le joueur pour avoir sa couleur (Red ici)
            Player p = game.GetCurrentPlayerObject();
            game.Grid.Set(3, 0, new Pawn(p.Color));

            AdrenalineEvent adrenaline = new AdrenalineEvent();

            // --- ACT ---
            adrenaline.Execute(game);

            // --- ASSERT ---
            Assert.NotNull(game.Grid.Get(3, 1));
            Assert.Equal(p.Color, game.Grid.Get(3, 1).Color);
        }

        [Fact] // test de valeur négative
        public void Execute_Adrenaline_WithNegativeColumn_ShouldNotCrash()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            game.LastMoveColumn = -5;

            AdrenalineEvent adrenaline = new AdrenalineEvent();

            // --- ACT ---
            adrenaline.Execute(game);

            // --- ASSERT ---
            Assert.Equal(-5, game.LastMoveColumn);
        }

        [Fact] // test de valeur trop grande
        public void Execute_Adrenaline_WithTooLargeColumn_ShouldNotCrash()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            game.LastMoveColumn = 20;

            AdrenalineEvent adrenaline = new AdrenalineEvent();

            // --- ACT ---
            adrenaline.Execute(game);

            // --- ASSERT ---
            Assert.Equal(20, game.LastMoveColumn);
        }










        [Fact] // test tremblingHand avec une valeur négative pour la colonne
        public void Execute_TremblingHand_WithNegativeColumn_ShouldReturnValidColumn()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            game.LastMoveColumn = -5; // Valeur initiale invalide
            TremblingHandEvent trembling = new TremblingHandEvent();

            // --- ACT ---
            trembling.Execute(game);

            // --- ASSERT ---
            // On vérifie que LastMoveColumn a été corrigée vers une colonne valide (0 à 6)
            Assert.True(game.LastMoveColumn >= 0 && game.LastMoveColumn < Grid.COLS);
        }

        [Fact] // test tremblingHand pour une valeur trop grande
        public void Execute_TremblingHand_WithTooLargeColumn_ShouldReturnValidColumn()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            game.LastMoveColumn = 50; // Valeur initiale invalide
            TremblingHandEvent trembling = new TremblingHandEvent();

            // --- ACT ---
            trembling.Execute(game);

            // --- ASSERT ---
            Assert.True(game.LastMoveColumn >= 0 && game.LastMoveColumn < Grid.COLS);
        }

        [Fact] // test en condition normale : devrait trouver la seule colonne libre
        public void Execute_TremblingHand_ShouldFindTheOnlyFreeColumn()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            TremblingHandEvent trembling = new TremblingHandEvent();
            Pawn p = new Pawn(Color.RED);

            // On remplit toutes les colonnes sauf la colonne 4
            for (int c = 0; c < Grid.COLS; c++)
            {
                if (c == 4) continue;

                for (int r = 0; r < Grid.ROWS; r++)
                {
                    game.Grid.Set(c, r, p);
                }
            }

            // Le joueur essaie de jouer dans la colonne 0 (qui est pleine)
            game.LastMoveColumn = 0;

            // --- ACT ---
            trembling.Execute(game);

            // --- ASSERT ---
            // L'événement doit avoir "tremblé" et déplacé le pion vers la seule colonne libre : la 4
            Assert.Equal(4, game.LastMoveColumn);
        }





        [Fact] // test avec une valeur négative
        public void Execute_TiredEvent_WithNegativeColumn_ShouldCancelMove()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            game.LastMoveColumn = -5;
            FatigueEvent tired = new FatigueEvent();

            // --- ACT ---
            tired.Execute(game);

            // --- ASSERT ---
            // L'événement force la colonne à -1 pour annuler le tour
            Assert.Equal(-1, game.LastMoveColumn);
        }

        [Fact] // teste avec une valeur trop grande
        public void Execute_TiredEvent_WithTooLargeColumn_ShouldCancelMove()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            game.LastMoveColumn = 50;
            FatigueEvent tired = new FatigueEvent();

            // --- ACT ---
            tired.Execute(game);

            // --- ASSERT ---
            Assert.Equal(-1, game.LastMoveColumn);
        }

        [Fact] // teste en condition normale
        public void Execute_TiredEvent_ShouldCancelCurrentTurn()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            game.LastMoveColumn = 3;
            FatigueEvent tired = new FatigueEvent();

            // --- ACT ---
            tired.Execute(game);

            // --- ASSERT ---
            // Le joueur a choisi 3, mais la fatigue le force à -1
            Assert.Equal(-1, game.LastMoveColumn);
        }








        [Fact] // test pour savoir si les pions descendent
        public void Execute_UnstableFloor_ShouldMovePawnDown()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            InstableFloorEvent floor = new InstableFloorEvent();
            Pawn p = new Pawn(Color.RED);

            // On remplit toute la ligne 1
            for (int c = 0; c < Grid.COLS; c++)
            {
                game.Grid.Set(c, 1, p);
            }

            // --- ACT ---
            floor.Execute(game);

            // --- ASSERT ---
            // Puisque l'événement choisit une colonne au hasard, 
            // on vérifie si au moins un pion est descendu en ligne 0
            bool foundInRow0 = false;
            for (int c = 0; c < Grid.COLS; c++)
            {
                if (game.Grid.Get(c, 0) != null)
                {
                    foundInRow0 = true;
                    break;
                }
            }

            Assert.True(foundInRow0, "Un pion aurait dû descendre de la ligne 1 à la ligne 0 dans la colonne choisie.");
        }

        [Fact] // teste quand on a un pion pour savoir s'il est supprimé (éjecté par le bas)
        public void Execute_UnstableFloor_ShouldEjectBottomPawn()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            InstableFloorEvent floor = new InstableFloorEvent();
            Pawn p = new Pawn(Color.YELLOW);

            // On remplit toute la ligne 0 (le sol)
            for (int c = 0; c < Grid.COLS; c++) game.Grid.Set(c, 0, p);

            // --- ACT ---
            floor.Execute(game);

            // --- ASSERT ---
            // L'événement vide une colonne, donc il doit y avoir exactement une case vide en ligne 0
            int emptyCount = 0;
            for (int c = 0; c < Grid.COLS; c++)
            {
                if (game.Grid.Get(c, 0) == null) emptyCount++;
            }

            Assert.Equal(1, emptyCount);
        }

        [Fact] // teste pour savoir si la case du haut est devenue vide après plusieurs secousses
        public void Execute_UnstableFloor_ShouldLeaveTopRowEmpty()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            InstableFloorEvent floor = new InstableFloorEvent();

            // On remplit toute la colonne 0
            for (int r = 0; r < Grid.ROWS; r++) game.Grid.Set(0, r, new Pawn(Color.RED));

            // --- ACT ---
            // On exécute l'événement beaucoup de fois pour être sûr de toucher la colonne 0 
            // et faire descendre tous les pions.
            for (int i = 0; i < 50; i++) floor.Execute(game);

            // --- ASSERT ---
            // La case tout en haut de la colonne 0 doit être vide
            Assert.Null(game.Grid.Get(0, Grid.ROWS - 1));
        }








        [Fact] // teste mise en place de 2 pions éloignés pour voir si ça détecte
        public void Execute_RatPassage_TestAleatoireTotal()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            RatPassageEvent rat = new RatPassageEvent();
            Pawn p = new Pawn(Color.RED);

            game.Grid.Set(0, 0, p);
            game.Grid.Set(6, 5, p);

            // --- ACT ---
            // On l'exécute plusieurs fois si nécessaire ou on vérifie simplement 
            // qu'au moins un pion a été potentiellement touché.
            rat.Execute(game);

            // --- ASSERT ---
            // On compte combien il reste de pions
            int pawnCount = 0;
            if (game.Grid.Get(0, 0) != null) pawnCount++;
            if (game.Grid.Get(6, 5) != null) pawnCount++;

            // Le rat mange entre 1 et 3 pions. S'il y en avait 2, il doit en rester 0 ou 1.
            Assert.True(pawnCount < 2, "Le rat aurait dû manger au moins un des deux pions.");
        }

        [Fact] // teste avec une grille vide pour voir si cela ne plante pas
        public void Execute_RatPassage_TestGrilleVide_NoCrash()
        {
            // --- ARRANGE ---
            Game game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);
            RatPassageEvent rat = new RatPassageEvent();

            // --- ACT & ASSERT ---
            // Record.Exception vérifie si une erreur est lancée
            var exception = Record.Exception(() => rat.Execute(game));
            Assert.Null(exception);
        }

    }

}
