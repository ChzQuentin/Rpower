using RPower.Lib.Manager;
using RPower.Lib.Model;
using Xunit;

namespace TestManagers
{
    public class ReplayManagerTests
    {
        [Fact] //1
        //Réussite
        public void RecordMove_ColonneValide_AjouteDansLaListe()
        {
            // Arrange
            var replay = new ReplayManager();

            // Act
            replay.RecordMove(3);

            // Assert
            Assert.Contains(3, replay.GetLastMoves());
        }

        [Fact] //2
        //Réussite
        public void RecordMove_PlusieursCoups_TousEnregistres()
        {
            // Arrange
            var replay = new ReplayManager();

            // Act
            replay.RecordMove(1);
            replay.RecordMove(4);
            replay.RecordMove(6);

            // Assert
            Assert.Equal(new List<int> { 1, 4, 6 }, replay.GetLastMoves());
        }

        [Fact] //3
        //Réussite
        public void GetLastMoves_AucunCoup_RetourneListeVide()
        {
            // Arrange
            var replay = new ReplayManager();

            // Act
            var result = replay.GetLastMoves();

            // Assert
            Assert.Empty(result);
        }

        [Fact] //4
        //Réussite
        public void Replay_AvecCoups_AfficheSansException()
        {
            // Arrange
            var replay = new ReplayManager();
            var grid = new Grid();
            replay.RecordMove(2);
            replay.RecordMove(5);

            // Act & Assert
            var exception = Record.Exception(() => replay.Replay(grid));
            Assert.Null(exception);
        }

        [Fact] //5
        //Réussite
        public void Replay_AucunCoup_AfficheSansException()
        {
            // Arrange
            var replay = new ReplayManager();
            var grid = new Grid();

            // Act & Assert
            var exception = Record.Exception(() => replay.Replay(grid));
            Assert.Null(exception);
        }
    }
}