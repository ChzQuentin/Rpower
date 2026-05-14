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

            var move = new Move("Joueur1", 3);

            // Act
            replay.RecordMove(move);

            // Assert
            var allMoves = replay.GetMoves();
            Assert.Contains(move, allMoves);
        }

        [Fact] //2
        //Réussite
        public void RecordMove_PlusieursCoups_TousEnregistres()
        {
            // Arrange
            var replay = new ReplayManager();
            var move1 = new Move("Joueur1", 1);
            var move2 = new Move("Joueur2", 4);
            var move3 = new Move("Joueur1", 6);

            // Act
            replay.RecordMove(move1);
            replay.RecordMove(move2);
            replay.RecordMove(move3);

            // Assert
            var results = replay.GetMoves(); // On récupère le tableau de Move[]

            // On vérifie qu'on a bien 3 éléments
            Assert.Equal(3, results.Length);

            // On vérifie que les colonnes enregistrées sont bien 1, 4 et 6
            Assert.Equal(1, results[0].PlayerChoiceColumn);
            Assert.Equal(4, results[1].PlayerChoiceColumn);
            Assert.Equal(6, results[2].PlayerChoiceColumn);
        }

        [Fact] //3
        //Réussite
        public void GetLastMoves_AucunCoup_RetourneListeVide()
        {
            // Arrange
            var replay = new ReplayManager();

            // Act
            var result = replay.GetMoves();

            // Assert
            Assert.Empty(result);
        }

        [Fact] //4
        //Réussite
        public void Replay_AvecCoups_AfficheSansException()
        {
            // Arrange
            var move1 = new Move("Joueur1", 2);
            var move2 = new Move("Joueur2", 5);
            var replay = new ReplayManager();
            var grid = new Grid();
            replay.RecordMove(move1);
            replay.RecordMove(move2);
            
            var game = new Game(1, "Joueur1", "Joueur2", "Red", "Yellow", false, false);

            var movesToReplay = replay.GetMoves();

            // Act & Assert
            var exception = Record.Exception(() => replay.ReplayGame(game, movesToReplay));
            Assert.Null(exception);
        }

        [Fact]
        public void ReplayGame_AucunCoup_AfficheSansException()
        {
            // --- ARRANGE ---
            var replay = new ReplayManager();

            // Ton constructeur demande ces paramètres :
            var game = new Game(1, "J1", "J2", "Red", "Yellow", false, false);

            // --- ACT & ASSERT ---
            // 1. On change le nom par ReplayGame
            // 2. On passe 'game' au lieu de 'grid'
            // 3. On passe un tableau de Move vide (puisqu'il n'y a pas de coups)
            var exception = Record.Exception(() => replay.ReplayGame(game, new Move[0]));

            Assert.Null(exception);
        }
    }
}