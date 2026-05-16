using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace RPower.Test
{
    [Collection("SequentialTestExecution")]
    public class ProgramCoverageTests
    {

        [Fact]
        public void GameStartedEventArgs_Player1_Stored()
        {
            var p1 = new Player("Alice", Color.RED);
            var p2 = new Player("Bob", Color.YELLOW);
            var args = new GameStartedEventArgs(p1, p2);
            Assert.Equal(p1, args.Player1);
        }

        [Fact]
        public void GameStartedEventArgs_Player2_Stored()
        {
            var p1 = new Player("Alice", Color.RED);
            var p2 = new Player("Bob", Color.YELLOW);
            var args = new GameStartedEventArgs(p1, p2);
            Assert.Equal(p2, args.Player2);
        }


        [Fact]
        public void TurnChangedEventArgs_CurrentPlayer_Stored()
        {
            var p = new Player("Alice", Color.RED);
            var args = new TurnChangedEventArgs(p);
            Assert.Equal(p, args.CurrentPlayer);
        }


        [Fact]
        public void MoveMadeEventArgs_Player_Stored()
        {
            var p = new Player("Alice", Color.RED);
            var args = new MoveMadeEventArgs(p, 3, 2);
            Assert.Equal(p, args.Player);
        }

        [Fact]
        public void MoveMadeEventArgs_Column_Stored()
        {
            var p = new Player("Alice", Color.RED);
            var args = new MoveMadeEventArgs(p, 3, 2);
            Assert.Equal(3, args.Column);
        }

        [Fact]
        public void MoveMadeEventArgs_Row_Stored()
        {
            var p = new Player("Alice", Color.RED);
            var args = new MoveMadeEventArgs(p, 3, 2);
            Assert.Equal(2, args.Row);
        }


        [Fact]
        public void GameEndedEventArgs_Winner_Stored()
        {
            var p = new Player("Alice", Color.RED);
            var args = new GameEndedEventArgs(p);
            Assert.Equal(p, args.Winner);
        }

        [Fact]
        public void GameEndedEventArgs_IsDraw_FalseWhenWinnerPresent()
        {
            var p = new Player("Alice", Color.RED);
            var args = new GameEndedEventArgs(p);
            Assert.False(args.IsDraw);
        }

        [Fact]
        public void GameEndedEventArgs_IsDraw_TrueWhenWinnerNull()
        {
            var args = new GameEndedEventArgs(null);
            Assert.True(args.IsDraw);
        }

        [Fact]
        public void GameEndedEventArgs_RequiresSpecialResolution_DefaultFalse()
        {
            var p = new Player("Alice", Color.RED);
            var args = new GameEndedEventArgs(p);
            Assert.False(args.RequiresSpecialResolution);
        }

        [Fact]
        public void GameEndedEventArgs_RequiresSpecialResolution_TrueWhenSet()
        {
            var args = new GameEndedEventArgs(null, true);
            Assert.True(args.RequiresSpecialResolution);
        }


        [Fact]
        public void GameEventTriggeredEventArgs_EventName_Stored()
        {
            var args = new GameEventTriggeredEventArgs("StormEvent", null);
            Assert.Equal("StormEvent", args.EventName);
        }

        [Fact]
        public void GameEventTriggeredEventArgs_Player_NullWhenEnvironmental()
        {
            var args = new GameEventTriggeredEventArgs("StormEvent", null);
            Assert.Null(args.Player);
        }

        [Fact]
        public void GameEventTriggeredEventArgs_Player_StoredWhenProvided()
        {
            var p = new Player("Alice", Color.RED);
            var args = new GameEventTriggeredEventArgs("FatigueEvent", p);
            Assert.Equal(p, args.Player);
        }


        [Fact]
        public void GameSaveRequestedEventArgs_Game_Stored()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow");
            var args = new GameSaveRequestedEventArgs(game);
            Assert.Equal(game, args.Game);
        }


        [Fact]
        public void GameLoadRequestedEventArgs_Slot_Stored()
        {
            var args = new GameLoadRequestedEventArgs(3);
            Assert.Equal(3, args.Slot);
        }


        [Fact]
        public void GameHistoryRequestedEventArgs_History_Stored()
        {
            var h = new GameHistory { Winner = "J1", Loser = "J2" };
            var args = new GameHistoryRequestedEventArgs(h);
            Assert.Equal(h, args.History);
        }


        [Fact]
        public void PlayerRankingRequestedEventArgs_PlayerName_Stored()
        {
            var args = new PlayerRankingRequestedEventArgs("Alice");
            Assert.Equal("Alice", args.PlayerName);
        }


        [Fact]
        public void GameReplayRequestedEventArgs_Moves_Stored()
        {
            var moves = new[] { new Move("J1", 2), new Move("J2", 4) };
            var args = new GameReplayRequestedEventArgs(moves);
            Assert.Equal(moves, args.Moves);
        }

        [Fact]
        public void GameReplayRequestedEventArgs_EmptyMoves_Stored()
        {
            var args = new GameReplayRequestedEventArgs(Array.Empty<Move>());
            Assert.Empty(args.Moves);
        }


        [Fact]
        public void SuddenDeathStartedEventArgs_NewWinningCondition_Is3()
        {
            var args = new SuddenDeathStartedEventArgs();
            Assert.Equal(3, args.NewWinningCondition);
        }

        [Fact]
        public void SuddenDeathStartedEventArgs_GridReset_IsTrue()
        {
            var args = new SuddenDeathStartedEventArgs();
            Assert.True(args.GridReset);
        }


        [Fact]
        public void ShipJudgmentExecutedEventArgs_RemovedPieces_Stored()
        {
            var pieces = new List<(int, int)> { (0, 0), (1, 2) };
            var args = new ShipJudgmentExecutedEventArgs(pieces);
            Assert.Equal(2, args.RemovedPieces.Count);
        }


        [Fact]
        public void PartialResetEventArgs_StartingRow_Stored()
        {
            var args = new PartialResetEventArgs(3);
            Assert.Equal(3, args.StartingRowToClear);
        }


        [Fact]
        public void GameManager_SuddenDeathStarted_EventFires()
        {
            bool scenarioTested = false;
            for (int attempt = 0; attempt < 200 && !scenarioTested; attempt++)
            {
                var gm = new GameManager();
                var game = new Game(1, "J1", "J2", "Red", "Yellow");
                FillGridAlternating(game.Grid, 0);
                gm.StartGame(game);

                bool fired = false;
                gm.SuddenDeathStarted += (_, _) => fired = true;
                gm.PlayTurn(game, 0, 0);
                if (fired) scenarioTested = true;
            }
            Assert.True(scenarioTested);
        }

        [Fact]
        public void GameManager_PartialResetExecuted_EventFires()
        {
            bool scenarioTested = false;
            for (int attempt = 0; attempt < 200 && !scenarioTested; attempt++)
            {
                var gm = new GameManager();
                var game = new Game(1, "J1", "J2", "Red", "Yellow");
                FillGridAlternating(game.Grid, 1);
                gm.StartGame(game);

                bool fired = false;
                gm.PartialResetExecuted += (_, _) => fired = true;
                gm.PlayTurn(game, 1, 0);
                if (fired) scenarioTested = true;
            }
            Assert.True(scenarioTested);
        }

        [Fact]
        public void GameManager_ShipJudgmentExecuted_EventFires()
        {
            bool scenarioTested = false;
            for (int attempt = 0; attempt < 200 && !scenarioTested; attempt++)
            {
                var gm = new GameManager();
                var game = new Game(1, "J1", "J2", "Red", "Yellow");
                FillGridAlternating(game.Grid, 2);
                gm.StartGame(game);

                bool fired = false;
                gm.ShipJudgmentExecuted += (_, e) =>
                {
                    fired = true;
                    Assert.NotNull(e.RemovedPieces);
                };
                gm.PlayTurn(game, 2, 0);
                if (fired) scenarioTested = true;
            }
            Assert.True(scenarioTested);
        }


        [Fact]
        public void EventManager_GameEventTriggered_FiresOnTryEvent()
        {
            bool fired = false;
            for (int attempt = 0; attempt < 100 && !fired; attempt++)
            {
                var em = new EventManager();
                var game = new Game(1, "J1", "J2", "Red", "Yellow");
                em.GameEventTriggered += (_, _) => fired = true;
                em.TryEvent(game, 3, 0);
            }
            Assert.True(fired);
        }

        [Fact]
        public void EventManager_TryEvent_DoesNotThrow()
        {
            var em = new EventManager();
            var game = new Game(1, "J1", "J2", "Red", "Yellow");
            var ex = Record.Exception(() =>
            {
                for (int i = 0; i < 20; i++)
                    em.TryEvent(game, 3, i);
            });
            Assert.Null(ex);
        }

        [Fact]
        public void EventManager_TryEvent_PlayerEventSetsPlayerOnArgs()
        {
            Player? capturedPlayer = null;
            bool playerEventFired = false;

            for (int attempt = 0; attempt < 200 && !playerEventFired; attempt++)
            {
                var em = new EventManager();
                var game = new Game(1, "J1", "J2", "Red", "Yellow");
                em.GameEventTriggered += (_, e) =>
                {
                    if (e.Player != null)
                    {
                        capturedPlayer = e.Player;
                        playerEventFired = true;
                    }
                };
                em.TryEvent(game, 3, 0);
            }

            Assert.True(playerEventFired);
            Assert.NotNull(capturedPlayer);
        }


        [Fact]
        public void Game_GetCurrentPlayerObject_ReturnsCorrectPlayer()
        {
            var game = new Game(1, "Alice", "Bob", "Red", "Yellow");
            var player = game.GetCurrentPlayerObject();
            Assert.NotNull(player);
            Assert.Equal("Alice", player!.Name);
        }

        [Fact]
        public void Game_GetCurrentPlayerObject_ReturnsNull_WhenNameNotFound()
        {
            var game = new Game(1, "Alice", "Bob", "Red", "Yellow");
            game.CurrentPlayerName = "Unknown";
            var player = game.GetCurrentPlayerObject();
            Assert.Null(player);
        }

        [Fact]
        public void Game_IsColumnBlocked_ReturnsFalse_WhenNotBlocked()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow");
            Assert.False(game.IsColumnBlocked(3));
        }

        [Fact]
        public void Game_IsColumnBlocked_ReturnsTrue_WhenBlocked()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow");
            game.BlockedColumns[3] = 2;
            Assert.True(game.IsColumnBlocked(3));
        }

        [Fact]
        public void Game_DecrementBlockedColumns_RemovesColumnAtZero()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow");
            game.BlockedColumns[2] = 1;
            game.DecrementBlockedColumns();
            Assert.False(game.IsColumnBlocked(2));
        }

        [Fact]
        public void Game_DecrementBlockedColumns_DecrementsAboveZero()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow");
            game.BlockedColumns[2] = 3;
            game.DecrementBlockedColumns();
            Assert.Equal(2, game.BlockedColumns[2]);
        }

        [Fact]
        public void Game_ResetGrid_ClearsAllPawns()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow");
            game.Grid.Set(0, 0, new Pawn(Color.RED));
            game.ResetGrid();
            Assert.Null(game.Grid.Get(0, 0));
        }

        [Fact]
        public void Game_WinningCondition_DefaultIs4()
        {
            var game = new Game(1, "J1", "J2", "Red", "Yellow");
            Assert.Equal(4, game.WinningCondition);
        }

        [Fact]
        public void Game_ConstructorWithPlayers_SetsCurrentPlayerName()
        {
            var p1 = new Player("Alice", Color.RED);
            var p2 = new Player("Bob", Color.YELLOW);
            var game = new Game(1, p1, p2);
            Assert.Equal("Alice", game.CurrentPlayerName);
        }


        private static void FillGridAlternating(Grid grid, int skipCol)
        {
            Color[,] pattern =
            {
                { Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED },
                { Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW },
                { Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED },
                { Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW },
                { Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED },
                { Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW },
                { Color.RED,    Color.RED,    Color.YELLOW, Color.YELLOW, Color.RED,    Color.RED }
            };

            for (int x = 0; x < Grid.COLS; x++)
                for (int y = 0; y < Grid.ROWS; y++)
                    if (!(x == skipCol && y == Grid.ROWS - 1))
                        grid.Set(x, y, new Pawn(pattern[x, y]));
        }
    }
}
