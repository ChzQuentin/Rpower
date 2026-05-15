using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Manager pour gérer la logique de gestion des scores et du classement des joueurs,
    /// permettant de suivre les performances des joueurs au fil du temps et de déterminer leur position dans un classement basé sur leurs victoires et défaites.
    /// Ce manager est responsable de fournir des méthodes pour ajouter les résultats d'une partie à l'historique des jeux,
    /// de calculer le classement actuel des joueurs en fonction de cet historique,
    /// et de fournir une représentation du classement qui peut être affichée aux joueurs.
    /// Il peut également inclure des fonctionnalités pour réinitialiser l'historique des jeux ou pour gérer plusieurs classements
    /// (par exemple, un classement global et un classement local).
    /// </summary>
    public interface IScoreManager
    {
        string GetPlayerRanking(GameHistory[] gameHistory);
        void AddGameToHistory(GameHistory[] gameHistory, string winner, string loser);
    }
}
