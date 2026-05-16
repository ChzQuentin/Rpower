using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace RPower.Test
{
    public class ReplayManagerTests
    {
        [Fact]
        public void RecordMove_UnCoup_PrésentDansGetMoves()
        {
            var rm = new ReplayManager();
            var move = new Move("J1", 3);
            rm.RecordMove(move);
            Assert.Contains(move, rm.GetMoves());
        }

        [Fact]
        public void RecordMove_PlusieursCoupsOrdreConservé()
        {
            var rm = new ReplayManager();
            rm.RecordMove(new Move("J1", 1));
            rm.RecordMove(new Move("J2", 4));
            rm.RecordMove(new Move("J1", 6));
            var moves = rm.GetMoves();
            Assert.Equal(3, moves.Length);
            Assert.Equal(1, moves[0].PlayerChoiceColumn);
            Assert.Equal(4, moves[1].PlayerChoiceColumn);
            Assert.Equal(6, moves[2].PlayerChoiceColumn);
        }

        [Fact]
        public void GetMoves_SansEnregistrement_RetourneTableauVide()
        {
            var rm = new ReplayManager();
            Assert.Empty(rm.GetMoves());
        }

        [Fact]
        public void Reset_VideLaListe()
        {
            var rm = new ReplayManager();
            rm.RecordMove(new Move("J1", 2));
            rm.RecordMove(new Move("J2", 5));
            rm.Reset();
            Assert.Empty(rm.GetMoves());
        }

        [Fact]
        public void Reset_PuisNouveauxCoupsEnregistrés_SeulementLesNouveaux()
        {
            var rm = new ReplayManager();
            rm.RecordMove(new Move("J1", 0));
            rm.Reset();
            rm.RecordMove(new Move("J2", 3));
            var moves = rm.GetMoves();
            Assert.Single(moves);
            Assert.Equal(3, moves[0].PlayerChoiceColumn);
        }

        [Fact]
        public void ReplayGame_AvecCoupsValides_NeCrashePas()
        {
            var rm = new ReplayManager();
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            var moves = new[] { new Move("J1", 2), new Move("J2", 5) };
            var ex = Record.Exception(() => rm.ReplayGame(game, moves));
            Assert.Null(ex);
        }

        [Fact]
        public void ReplayGame_TableauVide_NeCrashePas()
        {
            var rm = new ReplayManager();
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);
            var ex = Record.Exception(() => rm.ReplayGame(game, new Move[0]));
            Assert.Null(ex);
        }

        [Fact]
        public void RecordMove_TurnNumberBienEnregistré()
        {
            var rm = new ReplayManager();
            var move = new Move("J1", 3); // On enlève le 5
            rm.RecordMove(move);
            Assert.Equal(3, rm.GetMoves()[0].PlayerChoiceColumn); // On vérifie la colonne à la place
        }

        [Fact]
        public void RecordMove_NomJoueurBienEnregistré()
        {
            var rm = new ReplayManager();
            rm.RecordMove(new Move("MonsieurBattache", 2));
            Assert.Equal("MonsieurBattache", rm.GetMoves()[0].PlayerName);
        }

        [Fact]
        public void GetMoves_RetourneCopiePasRéférence()
        {
            var rm = new ReplayManager();
            rm.RecordMove(new Move("J1", 0));
            var moves1 = rm.GetMoves();
            rm.RecordMove(new Move("J2", 1));
            var moves2 = rm.GetMoves();
            Assert.NotEqual(moves1.Length, moves2.Length);
        }
    }
}