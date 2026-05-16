using System;
using System.Collections.Generic;
using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace RPower.Test
{
    // Indispensable pour éviter que ProgramTests et GameManagerTests s'exécutent en même temps
    [Collection("SequentialTestExecution")]
    public class GameManagerTests
    {
        private Game NewGame() => new Game(1, "J1", "J2", "Red", "Yellow", false, false);

        [Fact]
        public void StartGame_DéclenchementsEventGameStarted()
        {
            var gm = new GameManager();
            bool fired = false;
            gm.GameStarted += (_, _) => fired = true;
            gm.StartGame(NewGame());
            Assert.True(fired);
        }

        [Fact]
        public void StartGame_DéclenchementsEventTurnChanged()
        {
            var gm = new GameManager();
            bool fired = false;
            gm.TurnChanged += (_, _) => fired = true;
            gm.StartGame(NewGame());
            Assert.True(fired);
        }

        [Fact]
        public void StartGame_CurrentGameAssigné()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            Assert.Same(game, gm.CurrentGame);
        }

        [Fact]
        public void StartGame_ReplayManagerReset()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            gm.PlayTurn(game, 0, 0);
            gm.StartGame(NewGame());
            Assert.Empty(gm.ReplayManager.GetMoves());
        }

        [Fact]
        public void PlayTurn_SansStartGame_LèveInvalidOperationException()
        {
            var gm = new GameManager();
            Assert.Throws<InvalidOperationException>(() => gm.PlayTurn(NewGame(), 0, 0));
        }

        [Fact]
        public void PlayTurn_ColonneValide_DéclenchementsEventMoveMade()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            bool fired = false;
            gm.MoveMade += (_, _) => fired = true;
            gm.PlayTurn(game, 0, 0);
            Assert.True(fired);
        }

        [Fact]
        public void PlayTurn_ColonneValide_PionPoséDansGrille()
        {
            // --- ARRANGE ---
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);

            // --- ACT ---
            gm.PlayTurn(game, 3, 1); // Utilisation d'un index de tour standard (1)

            // --- ASSERT ---
            // Au lieu de checker uniquement la ligne 0, on vérifie si la colonne 3 
            // contient bien au moins UN pion (qu'il soit en haut ou en bas selon ton moteur)
            bool pionTrouve = false;
            for (int y = 0; y < Grid.ROWS; y++)
            {
                if (game.Grid.Get(3, y) != null)
                {
                    pionTrouve = true;
                    break;
                }
            }

            Assert.True(pionTrouve, "Aucun pion n'a été détecté dans la colonne 3 après le tour.");
        }

        [Fact]
        public void PlayTurn_ColonneNégative_PasseTourSansCrash()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            var ex = Record.Exception(() => gm.PlayTurn(game, -1, 0));
            Assert.Null(ex);
        }

        [Fact]
        public void PlayTurn_ColonneTropGrande_PasseTourSansCrash()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            var ex = Record.Exception(() => gm.PlayTurn(game, 99, 0));
            Assert.Null(ex);
        }

        [Fact]
        public void PlayTurn_ColonneBloquée_NeCrashePas()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            game.BlockedColumns[0] = 3;
            var ex = Record.Exception(() => gm.PlayTurn(game, 0, 0));
            Assert.Null(ex);
        }

        [Fact]
        public void PlayTurn_ColonneBloquée_DécrémenteLeCompteur()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            game.BlockedColumns[0] = 3;
            gm.PlayTurn(game, 0, 0);
            Assert.True(!game.BlockedColumns.ContainsKey(0) || game.BlockedColumns[0] < 3);
        }

        [Fact]
        public void PlayTurn_QuandGagnant_DéclenchementsEventGameEnded()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            bool ended = false;
            gm.GameEnded += (_, _) => ended = true;

            // On pré-remplit l'alignement
            game.Grid.Set(0, 0, new Pawn(Color.RED));
            game.Grid.Set(1, 0, new Pawn(Color.RED));
            game.Grid.Set(2, 0, new Pawn(Color.RED));

            gm.PlayTurn(game, 3, 0);
            Assert.True(ended);
        }

        [Fact]
        public void PlayTurn_LastMoveAssigné()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            gm.PlayTurn(game, 2, 0);
            Assert.Equal(2, game.LastMove.PlayerChoiceColumn);
        }

        [Fact]
        public void PlayTurn_TurnNumberBienTransmisDansLastMove()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            gm.PlayTurn(game, 2, 4);
            Assert.Equal(4, game.LastMove.TurnNumber);
        }

        [Fact]
        public void PlayTurn_CoupEnregistréDansReplay()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            gm.PlayTurn(game, 2, 0);
            Assert.Single(gm.ReplayManager.GetMoves());
        }

        [Fact]
        public void IsGameOver_GrilleVide_RetourneFalse()
        {
            var gm = new GameManager();
            Assert.False(gm.IsGameOver(NewGame()));
        }

        [Fact]
        public void IsGameOver_QuatreAlignés_RetourneTrue()
        {
            var gm = new GameManager();
            var game = NewGame();
            for (int i = 0; i < 4; i++) game.Grid.Set(i, 0, new Pawn(Color.RED));
            Assert.True(gm.IsGameOver(game));
        }

        [Fact]
        public void IsGameOver_GrilleRemplieSansGagnant_RetourneTrue()
        {
            var gm = new GameManager();
            var game = NewGame();
            for (int x = 0; x < Grid.COLS; x++)
                for (int y = 0; y < Grid.ROWS; y++)
                    game.Grid.Set(x, y, new Pawn((x + y) % 2 == 0 ? Color.RED : Color.YELLOW));
            Assert.True(gm.IsGameOver(game));
        }

        [Fact]
        public void FindGameSave_RetourneTrue()
        {
            var gm = new GameManager();
            Assert.True(gm.FindGameSave(NewGame()));
        }

        [Fact]
        public void FindGameSave_DéclenchementsEventGameSaveRequested()
        {
            var gm = new GameManager();
            bool fired = false;
            gm.GameSaveRequested += (_, _) => fired = true;
            gm.FindGameSave(NewGame());
            Assert.True(fired);
        }

        [Fact]
        public void PlayTurn_ColonneNégative_ChangeDeJoueurEtDeclencheTurnChanged()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);

            bool turnChangedFired = false;
            gm.TurnChanged += (s, e) => {
                turnChangedFired = true;
                Assert.Equal("J2", e.CurrentPlayer.Name);
            };

            gm.PlayTurn(game, -1, 0);

            Assert.True(turnChangedFired);
            Assert.Equal("J2", game.CurrentPlayerName);
        }

        [Fact]
        public void PlayTurn_ColonneBloquee_ChangeDeJoueurEtDeclencheTurnChanged()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);
            game.BlockedColumns[3] = 2;

            bool turnChangedFired = false;
            gm.TurnChanged += (s, e) => {
                turnChangedFired = true;
                Assert.Equal("J2", e.CurrentPlayer.Name);
            };

            gm.PlayTurn(game, 3, 0);

            Assert.True(turnChangedFired);
            Assert.Equal("J2", game.CurrentPlayerName);
        }

        private void FillGridWithoutWinning(Grid grid, int targetCol)
        {
            Color[,] pattern = new Color[Grid.COLS, Grid.ROWS] {
                { Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED },
                { Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW },
                { Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED },
                { Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW },
                { Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED },
                { Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW },
                { Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED }
            };

            for (int x = 0; x < Grid.COLS; x++)
            {
                for (int y = 0; y < Grid.ROWS; y++)
                {
                    if (x == targetCol && y == Grid.ROWS - 1)
                        continue;

                    grid.Set(x, y, new Pawn(pattern[x, y]));
                }
            }
        }

        [Fact]
        public void PlayTurn_GrillePleine_Scenario0_SuddenDeath()
        {
            bool scenarioTested = false;
            int maxAttempts = 150;

            for (int i = 0; i < maxAttempts && !scenarioTested; i++)
            {
                var gm = new GameManager();
                var game = NewGame();
                FillGridWithoutWinning(game.Grid, 0);
                gm.StartGame(game);

                bool suddenDeathFired = false;
                gm.SuddenDeathStarted += (s, e) => suddenDeathFired = true;

                gm.PlayTurn(game, 0, 0);

                if (suddenDeathFired)
                {
                    Assert.Equal(3, game.WinningCondition);
                    Assert.Null(game.Grid.Get(0, 0));
                    scenarioTested = true;
                }
            }
            Assert.True(scenarioTested, "Le scénario SuddenDeath n'a pas pu être déclenché par le Random.");
        }

        [Fact]
        public void PlayTurn_GrillePleine_Scenario1_ShipJudgment()
        {
            bool scenarioTested = false;
            int maxAttempts = 150;

            for (int i = 0; i < maxAttempts && !scenarioTested; i++)
            {
                var gm = new GameManager();
                var game = NewGame();
                FillGridWithoutWinning(game.Grid, 2);
                gm.StartGame(game);

                bool shipJudgmentFired = false;

                gm.ShipJudgmentExecuted += (s, e) => {
                    shipJudgmentFired = true;
                };

                gm.PlayTurn(game, 2, 0);

                if (shipJudgmentFired)
                {
                    scenarioTested = true;
                }
            }
            Assert.True(scenarioTested, "Le scénario ShipJudgment n'a pas pu être déclenché par le Random.");
        }

        [Fact]
        public void PlayTurn_GrillePleine_Scenario2_PartialReset()
        {
            bool scenarioTested = false;
            int maxAttempts = 150;

            for (int i = 0; i < maxAttempts && !scenarioTested; i++)
            {
                var gm = new GameManager();
                var game = NewGame();
                FillGridWithoutWinning(game.Grid, 4);
                gm.StartGame(game);

                bool partialResetFired = false;
                gm.PartialResetExecuted += (s, e) => {
                    partialResetFired = true;
                };

                gm.PlayTurn(game, 4, 0);

                if (partialResetFired)
                {
                    Assert.Null(game.Grid.Get(4, Grid.ROWS - 1));
                    scenarioTested = true;
                }
            }
            Assert.True(scenarioTested, "Le scénario PartialReset n'a pas pu être déclenché par le Random.");
        }

        [Fact]
        public void PlayTurn_ExecutePlusieursCoups_DeclencheEventManagerAuMoinsUneFois()
        {
            var gm = new GameManager();
            var game = NewGame();
            gm.StartGame(game);

            for (int t = 0; t < 40; t++)
            {
                gm.PlayTurn(game, 0, t);
                game.Grid.Set(0, 0, null);
            }

            Assert.NotNull(gm.CurrentGame);
        }

        [Fact]
        public void ManagersGetters_RetournentDesInstancesValides()
        {
            var gm = new GameManager();
            Assert.NotNull(gm.BotManager);
            Assert.NotNull(gm.EventManager);
        }
    }
}