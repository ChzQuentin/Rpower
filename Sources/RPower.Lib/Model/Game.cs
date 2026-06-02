using System.Runtime.Serialization;

namespace RPower.Lib.Model
{
    /// <summary>
    /// Represents the state of a Connect Four game, including the grid, players, current player, winner, and move history. This class is used to manage the game state and facilitate interactions between the game logic and the user interface.
    /// Represente l'état d'un jeu de Puissance 4, y compris la grille, les joueurs, le joueur actuel, le gagnant et l'historique des mouvements. Cette classe est utilisée pour gérer l'état du jeu et faciliter les interactions entre la logique du jeu et l'interface utilisateur.
    /// </summary>
    [DataContract(Name = "game")]
    public class Game
    {
        [DataMember(Name = "slot", Order = 0)] // Sert à identifier l'emplacement de sauvegarde du jeu, permettant de charger ou de sauvegarder le jeu dans un emplacement spécifique.
        public int Slot { get; set; } // Used to identify the save slot for the game, allowing loading or saving the game in a specific location.

        [DataMember(Name = "tour", Order = 1)]
        public int Tour { get; set; }

        [DataMember(Name = "currentPlayerName", Order = 2)]
        public string CurrentPlayerName { get; set; }

        [DataMember(Name = "winnerName", Order = 3)]
        public string WinnerName { get; set; } = string.Empty;

        [DataMember(Name = "grid", Order = 4)]
        public Grid Grid { get; private set; }

        [DataMember(Name = "players", Order = 5)]
        public Player[] Players { get; private set; }

        [DataMember(Name = "moves", Order = 6)]
        public Dictionary<int, Move> Moves { get; private set; }

        [DataMember(Name = "blockedColumns", Order = 7)]
        public Dictionary<int, bool> BlockedColumns { get; private set; }

        public Game(string[] playerNames, bool isBot)
        {
            Grid = new Grid();

            Moves = new Dictionary<int, Move>();

            BlockedColumns = new Dictionary<int, bool>();
            for(int i = 0; i < Grid.COLUMNS; i++)
            {
                BlockedColumns[i] = false;
            }

            Players = new Player[2];

            Players[0] = new Player(playerNames[0], Color.RED, false);

            Players[1] = new Player(playerNames[1], Color.YELLOW, isBot);

            Tour = 0;

            CurrentPlayerName = Players[0].Name;
        }
    }
}
