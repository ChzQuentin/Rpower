using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace RPower.Test
{
    public class ScoreManagerTests
    {
        private readonly ScoreManager _sm = new ScoreManager();

        [Fact]
        public void GetPlayerRanking_HistoriqueVide_RetourneStringVide()
        {
            var history = Array.Empty<GameHistory>();
            Assert.Equal(string.Empty, _sm.GetPlayerRanking(history));
        }

        [Fact]
        public void GetPlayerRanking_UnSeulGagnant_ContientSonNom()
        {
            var history = new GameHistory[] { new GameHistory { Winner = "J1", Loser = "J2" } };
            Assert.Contains("J1", _sm.GetPlayerRanking(history));
        }

        [Fact]
        public void GetPlayerRanking_UnSeulGagnant_AffichePremierRang()
        {
            var history = new GameHistory[] { new GameHistory { Winner = "J1", Loser = "J2" } };
            Assert.Contains("1.", _sm.GetPlayerRanking(history));
        }

        [Fact]
        public void GetPlayerRanking_DeuxJoueurs_PremierEnTête()
        {
            var history = new GameHistory[]
            {
                new GameHistory { Winner = "J1", Loser = "J2" },
                new GameHistory { Winner = "J1", Loser = "J2" },
                new GameHistory { Winner = "J2", Loser = "J1" }
            };
            var result = _sm.GetPlayerRanking(history);
            Assert.True(result.IndexOf("J1") < result.IndexOf("J2"));
        }

        [Fact]
        public void GetPlayerRanking_WinnerNull_EntréeIgnorée()
        {
            var history = new GameHistory[]
            {
                new GameHistory { Winner = null, Loser = "J2" },
                new GameHistory { Winner = "J1", Loser = "J2" }
            };
            var result = _sm.GetPlayerRanking(history);
            Assert.Contains("J1", result);
            Assert.DoesNotContain("null", result.ToLower());
        }

        [Fact]
        public void GetPlayerRanking_ToutesEntréesNullWinner_RetourneStringVide()
        {
            var history = new GameHistory[]
            {
                new GameHistory { Winner = null, Loser = "J2" }
            };
            Assert.Equal(string.Empty, _sm.GetPlayerRanking(history));
        }

        [Fact]
        public void GetPlayerRanking_DeuxVictoiresAffichéesCorrectement()
        {
            var history = new GameHistory[]
            {
                new GameHistory { Winner = "J1", Loser = "J2" },
                new GameHistory { Winner = "J1", Loser = "J2" }
            };
            var result = _sm.GetPlayerRanking(history);
            Assert.Contains("2", result);
        }

        [Fact]
        public void AddGameToHistory_PremierSlotLibre_RempliSlot0()
        {
            var history = new GameHistory[5];
            _sm.AddGameToHistory(history, "J1", "J2");
            Assert.NotNull(history[0]);
            Assert.Equal("J1", history[0].Winner);
            Assert.Equal("J2", history[0].Loser);
        }

        [Fact]
        public void AddGameToHistory_DeuxPartiesSuccessives_RemplitSlots0Et1()
        {
            var history = new GameHistory[5];
            _sm.AddGameToHistory(history, "J1", "J2");
            _sm.AddGameToHistory(history, "J2", "J1");
            Assert.Equal("J1", history[0].Winner);
            Assert.Equal("J2", history[1].Winner);
        }

        [Fact]
        public void AddGameToHistory_TableauPlein_NeCrashePas()
        {
            var history = new GameHistory[2];
            _sm.AddGameToHistory(history, "J1", "J2");
            _sm.AddGameToHistory(history, "J2", "J1");
            var ex = Record.Exception(() => _sm.AddGameToHistory(history, "J1", "J2"));
            Assert.Null(ex);
        }

        [Fact]
        public void AddGameToHistory_Loser_BienEnregistré()
        {
            var history = new GameHistory[5];
            _sm.AddGameToHistory(history, "J1", "J2");
            Assert.Equal("J2", history[0].Loser);
        }
    }
}
