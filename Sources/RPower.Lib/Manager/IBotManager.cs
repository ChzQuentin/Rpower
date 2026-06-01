using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    /// <summary>
    /// Interface for managing the bot's decision-making and strategy for playing the game, including checking for winning conditions and choosing moves.
    /// Interface pour gérer les décisions et la stratégie du bot pour jouer le jeu, y compris vérifier les conditions de victoire et choisir les coups.
    /// </summary>
    public interface IBotManager
    {
        // Le bot fonctionne en vérifiant d'abord s'il peut gagner en plaçant un pion, puis s'il peut bloquer l'adversaire, et enfin en choisissant une colonne aléatoire disponible.
        bool HasThreeInRow(Grid grid, Color botColor);// Regarde si le bot a déjà 3 pions alignés, ce qui signifie qu'il est à une victoire de gagner.
        bool OpponentHasThreeInRow(Grid grid, Color botColor); // Regarde si l'adversaire a déjà 3 pions alignés, ce qui signifie qu'il est à une victoire de gagner.
        int ChooseColumn(Grid grid, Color botColor);// Choisit la meilleure colonne pour le bot en fonction de l'état actuel de la grille et de la couleur du bot. Priorise les coups gagnants, puis les coups pour bloquer l'adversaire, et enfin choisit une colonne aléatoire disponible.
    }
}
