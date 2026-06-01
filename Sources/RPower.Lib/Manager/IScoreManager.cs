using RPower.Lib.Model;

namespace RPower.Lib.Persistance
{
    /// <summary>
    /// Interface for managing player scores and rankings, allowing for the retrieval of player rankings based on game history and the addition of game results to the history for future ranking calculations.
    /// Interface pour gérer les scores et les classements des joueurs, permettant la récupération des classements des joueurs basés sur l'historique des jeux et l'ajout des résultats de jeu à l'historique pour les calculs de classement futurs.
    /// </summary>
    public interface IScoreManager
    {
        string GetPlayerRanking(GameHistory[] gameHistory);
        void AddGameToHistory(GameHistory[] gameHistory, string winner, string loser);
    }
}
