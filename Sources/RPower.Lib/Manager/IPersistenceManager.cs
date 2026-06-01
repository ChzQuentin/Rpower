using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Interface for managing the loading and saving of game states, including saving and loading games to specific slots, listing saved games, and maintaining a history of player rankings.
    /// Interface pour gérer le chargement et la sauvegarde des états de jeu, y compris la sauvegarde et le chargement des jeux dans des emplacements spécifiques, la liste des jeux sauvegardés et le maintien d'un historique des classements des joueurs.
    /// </summary>
    
    
    public interface ILoadManager
    {
        Game LoadGame(int slot);
        List<Game> ListGames();
        GameHistory? GetPlayerRanking();
    }

    // Interface for managing the saving of game states, including saving games to specific slots and maintaining a history of player rankings based on wins and losses.
    public interface ISaveManager
    {
        void SaveGame(int slot, Game game);
        void AddGameToHistory(string winner, string loser);
    }
}
