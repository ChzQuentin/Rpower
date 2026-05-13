using System;
using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;

namespace RPower.Console
{
    /// <summary>
    /// Contient le point d'entrée principal de l'application RPower et gère le flux global du jeu, y compris
    /// l'initialisation, la boucle de jeu, la gestion des événements et l'affichage de l'interface utilisateur en
    /// console.
    /// </summary>

    /// <remarks>Cette classe configure les gestionnaires d'événements pour le moteur de jeu, orchestre
    /// l'interaction entre les joueurs (humains ou bots), et assure la gestion des tours, de la saisie utilisateur et
    /// de l'affichage du plateau. Elle ne doit pas être utilisée directement pour la logique métier du jeu, mais sert
    /// de contrôleur principal pour l'exécution de l'application en mode console.
    /// </remarks>
    internal class Program
    {
        private const string PION_ROUGE = " R ";
        private const string PION_JAUNE = " Y ";
        private const string PION_VIDE = " . ";
        private const string SEPARATEUR = "+---+---+---+---+---+---+---+";

        private static readonly string[] BOT_NAMES =
        {
            "Wall-E", "R2-D2", "Terminator", "C3PO",
            "Goldorak", "Astro Boy", "Ultron", "EVA", "JARVIS"
        };

        private static readonly Random _rng = new Random();
        private static readonly GameManager _gameMgr = new GameManager();

        private static int _tourIndex = 0;
        private static bool _partieTerminee = false;
        /// <summary>
        /// Sert comme point d'entrée principal de l'application RPower.
        /// </summary>
        /// <remarks> Initialise le jeu, gère la boucle principale du jeu et gère l'interaction avec l'utilisateur pour
        /// démarrer et rejouer des parties
        /// </remarks>
        /// <param name="args">Un tableau d'arguments de ligne de commande fourni à l'application. Ce paramètre n'est pas utilisé.</param>
        static void Main(string[] args)
        {
            _gameMgr.GameStarted += OnGameStarted;
            _gameMgr.TurnChanged += OnTurnChanged;
            _gameMgr.MoveMade += OnMoveMade;
            _gameMgr.GameEnded += OnGameEnded;
            _gameMgr.PlayerEventTriggered += OnPlayerEventTriggered;

            AfficherTitre();

            bool rejouer = true;
            while (rejouer)
            {
                _tourIndex = 0;
                _partieTerminee = false;

                (IPlayer p1, IPlayer p2) = SaisirMenu();
                _gameMgr.StartGame(p1, p2);

                while (!_partieTerminee)
                {
                    int colonne = ChoisirColonne(_gameMgr.CurrentGame!.Grid, _gameMgr.CurrentGame.Players[_tourIndex % 2]);
                    _gameMgr.PlayMove(_tourIndex, colonne);
                    _tourIndex++;
                }

                rejouer = LireOuiNon("\nNew game?");
            }

            System.Console.WriteLine("\nThanks for playing RPower! See you soon!");
        }

        /// <summary>
        ///  Gère l'événement qui se produit lorsqu'une nouvelle partie commence en affichant les informations des joueurs et en invitant l'utilisateur
        /// à commencer.
        /// </summary>
        /// <param name="sender">La source de l'événement. Ce paramètre est généralement l'objet qui a déclenché l'événement.</param>
        /// <param name="e">Un objet GameStartedEventArgs qui contient les données de l'événement, y compris des informations sur les joueurs participants.</param>
        private static void OnGameStarted(object? sender, GameStartedEventArgs e)
        {
            System.Console.WriteLine($"\n{e.Player1.Name} ({CouleurLabel(e.Player1.Color)}) vs {e.Player2.Name} ({CouleurLabel(e.Player2.Color)})");
            System.Console.WriteLine("Press Enter to start...");
            System.Console.ReadLine();
        }

        /// <summary>
        /// Gère la mise à jour de l'affichage lors d'un changement de tour dans la partie.
        /// </summary>
        /// <remarks>Cette méthode est conçue pour être utilisée comme gestionnaire d'événement lors d'un
        /// changement de tour dans le jeu. Elle met à jour la grille affichée et indique le joueur dont c'est le
        /// tour.</remarks>
        /// <param name="sender">L'objet source de l'événement. Généralement, il s'agit de l'instance qui déclenche le changement de tour.</param>
        /// <param name="e">Les données associées à l'événement de changement de tour, incluant le joueur courant.</param>
        private static void OnTurnChanged(object? sender, TurnChangedEventArgs e)
        {
            System.Console.Clear();
            AfficherGrille(_gameMgr.CurrentGame!.Grid);
            System.Console.WriteLine($"\nTurn of {e.CurrentPlayer.Name} ({CouleurLabel(e.CurrentPlayer.Color)})");
        }

        /// <summary>
        /// Gère l'événement qui se produit lorsqu'un coup est joué dans le jeu.
        /// </summary>
        /// <param name="sender">La source de l'événement, généralement l'objet qui a déclenché l'événement. Peut être null.</param>
        /// <param name="e">Un objet contenant les données de l'événement pour le coup qui a été joué.</param>
        private static void OnMoveMade(object? sender, MoveMadeEventArgs e)
        {

        }

        /// <summary>
        /// Gère l'événement qui se produit lorsqu'une partie se termine, mettant à jour l'état de l'application et affichant le résultat final à l'utilisateur.
        /// </summary>
        /// <param name="sender">La source de l'événement. Il s'agit généralement de l'objet qui a déclenché l'événement.</param>
        /// <param name="e">Un objet GameEndedEventArgs qui contient des données sur le résultat de la partie, y compris si la partie s'est terminée par un match nul et les informations sur le gagnant.</param>
        private static void OnGameEnded(object? sender, GameEndedEventArgs e)
        {
            _partieTerminee = true;
            string message = e.IsDraw ? "No winner !" : $"{e.Winner!.Name} Win !";
            AfficherFin(_gameMgr.CurrentGame!.Grid, message);
        }

        /// <summary>
        // Gère l'événement déclenché lorsqu'un événement spécifique au joueur survient, comme une crise de panique ou une montée d'adrénaline.
        // </summary>
        // <remarks>Cette méthode affiche un message dans la console indiquant le type d'événement du joueur qui
        // a été déclenché. La méthode introduit un délai après la gestion de l'événement, ce qui peut affecter la réactivité si
        // elle est appelée sur le thread principal.</remarks>
        // <param name="sender">La source de l'événement. Il s'agit généralement de l'objet qui a déclenché l'événement, ou de null si non applicable.</param>
        // <param name="e">Un objet PlayerEvent contenant les données de l'événement, y compris le joueur et le nom de l'événement.
        private static void OnPlayerEventTriggered(object? sender, PlayerEvent e)
        {
            string nom = e.EventName switch
            {
                "PanicManager" => "Panic ! (The player cannot play in the columns number 4)",
                "AdhrenalineEventManager" => "Adrenaline !(The player has 2 pawns that fall in the same column)",
                "TiredEventManager" => "Tired ! (The player's move is delayed, it will be applied next turn)",
                "TremblingHandEventManager" => "Trembling Hand ! (The player's hand is shaking, the move might be inaccurate)",
                _ => e.EventName
            };
            System.Console.WriteLine($"\n[EVENT] {e.Player.Name} : {nom}");
            System.Threading.Thread.Sleep(4500);
        }

        /// <summary>
        /// Demande à l'utilisateur de sélectionner un mode de jeu et crée les deux joueurs en conséquence.
        /// </summary>
        /// <remarks>Le mode de jeu proposé permet de jouer soit en mode joueur contre joueur, soit en
        /// mode joueur contre bot. Le joueur 1 est toujours un joueur humain. Le joueur 2 est un joueur humain ou un
        /// bot selon le choix de l'utilisateur.</remarks>
        /// <returns>Un tuple contenant les deux joueurs créés. Le premier élément représente le joueur 1 (toujours humain), et
        /// le second élément représente soit un joueur humain, soit un bot, selon le mode de jeu choisi.</returns>
        static (IPlayer, IPlayer) SaisirMenu()
        {
            System.Console.WriteLine("=== Game mode ===");
            System.Console.WriteLine("1. Player against Player");
            System.Console.WriteLine("2. Player against Bot");
            System.Console.WriteLine("3. Game rules");

            int choix = LireEntier("Your choice", 1, 3);

            if (choix == 3)
            {
                System.Console.Clear();
                System.Console.WriteLine("## 1. General Rules");
                System.Console.WriteLine("RPower is based on Connect 4, with unique elements to make the game more complex and immersive.");
                System.Console.WriteLine();
                System.Console.WriteLine("- Objective: Align 4 pawns of your color before your opponent.");
                System.Console.WriteLine("- Grid: 6 rows x 7 columns.");
                System.Console.WriteLine("- Players: 2");
                System.Console.WriteLine("- pawns: 21 per player (Iron pawns vs. Copper pawns).");
                System.Console.WriteLine();
                System.Console.WriteLine("### Gameplay");
                System.Console.WriteLine("- Players take turns.");
                System.Console.WriteLine("- On your turn, choose a column to drop a pawns.");
                System.Console.WriteLine("- The pawns falls to the lowest available position in that column.");
                System.Console.WriteLine("- Turn passes to the other player.");
                System.Console.WriteLine();
                System.Console.WriteLine("### Important Rules");
                System.Console.WriteLine("- pawns can only be placed in non-full columns.");
                System.Console.WriteLine("- pawns do not float: they always fall to the bottom or onto another pawns (unless an event says otherwise).");
                System.Console.WriteLine("- A 4-pawns alignment can be horizontal, vertical, or diagonal.");
                System.Console.WriteLine("--------------------------------------------------");

                System.Console.WriteLine("## 2. Random Events");
                System.Console.WriteLine("To make every game unique, random events can occur at each turn.");
                System.Console.WriteLine();
                System.Console.WriteLine("- Probability: 30% chance per turn.");
                System.Console.WriteLine("- Effects: Events can affect the board, one player, or both, and last for one or more turns.");
                System.Console.WriteLine();

                System.Console.WriteLine("### Environmental Events");
                System.Console.WriteLine("| Event            | Effect                                              | Weight | Duration |");
                System.Console.WriteLine("|------------------|-----------------------------------------------------|--------|----------|");
                System.Console.WriteLine("| Rat Infestation  | A rat crosses the grid and ejects 1-3 random pawns  | 14     | 1        |");
                System.Console.WriteLine("| Steam Leak       | A 3x3 area becomes inaccessible                     | 8      | 2        |");
                System.Console.WriteLine("| Unstable Floor   | A random column shakes: all pawns drop one row      | 8      | 1        |");
                System.Console.WriteLine("| Storm            | An entire column is emptied                         | 4      | 1        |");
                System.Console.WriteLine();
                System.Console.WriteLine("### Player Events");
                System.Console.WriteLine("| Event            | Effect                                              | Weight | Duration |");
                System.Console.WriteLine("|------------------|-----------------------------------------------------|--------|----------|");
                System.Console.WriteLine("| Shaky Hand       | Player might drop the token in an adjacent column   | 8      | 3        |");
                System.Console.WriteLine("| Adrenaline       | Player can take 2 turns in a row                    | 6      | 1        |");
                System.Console.WriteLine("| Panic            | Player cannot play in the central columns           | 8      | 3        |");
                System.Console.WriteLine("| Fatigue          | The move is delayed (applied next turn)             | 6      | 1        |");
                System.Console.WriteLine("--------------------------------------------------");

                System.Console.WriteLine("## 3. Draw Events (Tie-Breakers)");
                System.Console.WriteLine("If the grid is full, a special event is triggered to determine a winner:");
                System.Console.WriteLine();
                System.Console.WriteLine("- Sudden Death: Grid is reset; the next 3-token alignment wins.");
                System.Console.WriteLine("- Ship's Judgment: pawns are removed randomly until a winner emerges.");
                System.Console.WriteLine("- Partial Reset: The top half of the grid is cleared.");
                System.Console.WriteLine("--------------------------------------------------");

                System.Console.WriteLine("## 4. Victory & End of Game");
                System.Console.WriteLine("- A player wins by aligning 4 pawns and earns a point in the score.");
                System.Console.WriteLine("- If the grid is full (Draw), a Tie-Breaker event starts until a winner is found.");
                System.Console.WriteLine("- The losing character undergoes a 'neutralization' animation by the opponent.");
                System.Console.WriteLine("Press ENTER to return to menu...");
                while (System.Console.ReadKey(true).Key != ConsoleKey.Enter) { }
                System.Console.Clear();
                System.Console.WriteLine("=== Game mode ===");
                System.Console.WriteLine("1. Player against Player");
                System.Console.WriteLine("2. Player against Bot");

                choix = LireEntier("Your choice", 1, 2);
            }

            IPlayer p1 = CreerJoueur("Player 1", Color.RED);
            IPlayer p2 = choix == 2
                ? new Bot(BOT_NAMES[_rng.Next(0, BOT_NAMES.Length)], Color.YELLOW)
                : CreerJoueur("Player 2", Color.YELLOW);

            return (p1, p2);
        }

        /// <summary>
        /// Crée une nouvelle instance de joueur avec le nom saisi et la couleur spécifiée. 
        /// </summary>
        /// <param name="saisie">Le texte d'invite affiché à l'utilisateur lors de la saisie du nom du joueur. Ne peut pas être null.</param>
        /// <param name="couleur">La couleur attribuée au joueur créé.</param>
        /// <returns>Une instance de type IPlayer représentant le joueur nouvellement créé.</returns>
        static IPlayer CreerJoueur(string saisie, Color couleur)
        {
            string nom = LireChaine($"{saisie} - enter your name");
            return new Player(nom, couleur);
        }

        /// <summary>
        /// Détermine la colonne sélectionnée par le joueur spécifié pour effectuer un coup sur la grille.
        /// </summary>
        /// <remarks>Si le joueur est un bot, la sélection de la colonne est effectuée automatiquement
        /// selon la logique du bot ; sinon, la sélection est effectuée par un joueur humain.</remarks>
        /// <param name="grille">La grille de jeu sur laquelle le joueur doit choisir une colonne.</param>
        /// <param name="joueur">Le joueur qui effectue le choix de la colonne. Peut être un joueur humain ou un bot.</param>
        /// <returns>L'indice de la colonne choisie par le joueur pour jouer son coup.</returns>
        static int ChoisirColonne(Grid grille, IPlayer joueur)
        {
            if (joueur is Bot bot)
                return ChoisirColonneBot(grille, bot);
            return ChoisirColonneHumain(grille);
        }

        /// <summary>
        /// Demande à l'utilisateur de sélectionner une colonne valide dans la grille pour y jouer un coup.
        /// </summary>
        /// <remarks>La méthode invite l'utilisateur à saisir un numéro de colonne tant qu'une colonne
        /// valide et non pleine n'est pas sélectionnée. Affiche un message d'erreur si la colonne choisie est
        /// pleine.</remarks>
        /// <param name="grille">La grille de jeu dans laquelle la colonne sera sélectionnée. Ne doit pas être null.</param>
        /// <returns>L'indice de la colonne choisie par l'utilisateur, compris entre 0 et Grid.COLS - 1, correspondant à une
        /// colonne non pleine.</returns>
        static int ChoisirColonneHumain(Grid grille)
        {
            while (true)
            {
                int col = LireEntier($"Column (1-{Grid.COLS})", 1, Grid.COLS) - 1;
                if (!grille.IsColumnFull(col))
                    return col;
                System.Console.WriteLine("You can't play HERE!");
            }
        }

        /// <summary>
        /// Sélectionne la colonne dans laquelle le bot souhaite jouer sur la grille spécifiée.
        /// </summary>
        /// <remarks>Cette méthode affiche dans la console la colonne choisie par le bot (en base 1) et
        /// introduit un délai pour simuler la réflexion du bot.</remarks>
        /// <param name="grille">La grille de jeu actuelle sur laquelle le bot doit choisir une colonne.</param>
        /// <param name="bot">Le bot qui effectue la sélection de la colonne.</param>
        /// <returns>L'indice de la colonne choisie par le bot, basé sur l'état actuel de la grille.</returns>
        static int ChoisirColonneBot(Grid grille, Bot bot)
        {
            int colonne = bot.ChooseColumn(grille);
            System.Console.WriteLine($"Bot chooses column {colonne + 1}.");
            System.Threading.Thread.Sleep(700);
            return colonne;
        }


        static void AfficherTitre()
        {
            System.Console.Clear();
            System.Console.WriteLine("╔══════════════════════════════╗");
            System.Console.WriteLine("║            RPower            ║");
            System.Console.WriteLine("╚══════════════════════════════╝");
            System.Console.WriteLine();
        }

        /// <summary>
        /// Affiche la grille de jeu spécifiée dans la console, en représentant visuellement l'état actuel de chaque
        /// case.
        /// </summary>
        /// <remarks>Les pions rouges et jaunes sont affichés en couleur dans la console pour distinguer
        /// les joueurs. Cette méthode est destinée à une utilisation dans des applications console et n'a pas d'effet
        /// dans d'autres environnements.</remarks>
        /// <param name="grille">La grille à afficher. Ne peut pas être null. Représente l'état courant du plateau de jeu à afficher.</param>
        static void AfficherGrille(Grid grille)
        {
            System.Console.WriteLine();
            System.Console.Write(" ");
            for (int x = 0; x < Grid.COLS; x++)
                System.Console.Write($"  {x + 1} ");
            System.Console.WriteLine();
            System.Console.WriteLine(" " + SEPARATEUR);

            for (int y = Grid.ROWS - 1; y >= 0; y--)
            {
                System.Console.Write(" |");
                for (int x = 0; x < Grid.COLS; x++)
                {
                    Pawn? pion = grille.Get(x, y);
                    if (pion == null)
                        System.Console.Write(PION_VIDE + "|");
                    else if (pion.Color == Color.RED)
                    {
                        System.Console.ForegroundColor = ConsoleColor.Red;
                        System.Console.Write(PION_ROUGE);
                        System.Console.ResetColor();
                        System.Console.Write("|");
                    }
                    else
                    {
                        System.Console.ForegroundColor = ConsoleColor.Yellow;
                        System.Console.Write(PION_JAUNE);
                        System.Console.ResetColor();
                        System.Console.Write("|");
                    }
                }
                System.Console.WriteLine();
                System.Console.WriteLine(" " + SEPARATEUR);
            }
        }

        /// <summary>
        /// Affiche l'écran de fin de partie avec le message spécifié et propose à l'utilisateur de visionner le replay
        /// de la partie.
        /// </summary>
        /// <remarks>Si l'utilisateur choisit de voir le replay, la méthode lance la lecture du replay
        /// associé à la grille fournie. L'utilisateur est ensuite invité à appuyer sur Entrée pour continuer.</remarks>
        /// <param name="grille">La grille de jeu à afficher lors de l'écran de fin de partie. Ne doit pas être null.</param>
        /// <param name="message">Le message à afficher pour indiquer le résultat ou l'état final de la partie. Ne doit pas être null ou vide.</param>
        static void AfficherFin(Grid grille, string message)
        {
            System.Console.Clear();
            AfficherGrille(grille);
            System.Console.WriteLine();
            System.Console.WriteLine("══════════════════════════════");
            System.Console.WriteLine($"  {message}");

            if (LireOuiNon("\nDo you want to see the replay?"))
            {
                _gameMgr.ReplayManager.Replay(grille);
                System.Console.WriteLine("Press enter to continue...");
                System.Console.ReadLine();
            }
        }

        /// <summary>
        /// Lit une chaîne de caractères saisie par l'utilisateur via la console, en affichant un message d'invite
        /// personnalisé. La saisie est répétée jusqu'à ce qu'une entrée non vide soit fournie.
        /// </summary>
        /// <remarks>La méthode continue de demander une saisie tant qu'une chaîne non vide n'est pas
        /// fournie. Elle affiche un message d'erreur si l'utilisateur entre une valeur vide ou uniquement des
        /// espaces.</remarks>
        /// <param name="saisie">Le texte du message d'invite affiché à l'utilisateur avant la saisie. Ne doit pas être null ou vide.</param>
        /// <returns>La chaîne de caractères saisie par l'utilisateur. Cette valeur ne sera jamais vide ou composée uniquement
        /// d'espaces blancs.</returns>
        static string LireChaine(string saisie)
        {
            while (true)
            {
                System.Console.Write($"{saisie}: ");
                string? input = System.Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;
                System.Console.WriteLine("Name cannot be empty.");
            }
        }

        /// <summary>
        /// Lit un entier à partir de la console en demandant à l'utilisateur une valeur comprise dans une plage
        /// spécifiée.
        /// </summary>
        /// <remarks>La méthode continue de demander une saisie tant qu'une valeur valide n'est pas
        /// fournie. Elle garantit que la valeur retournée est toujours dans la plage spécifiée.</remarks>
        /// <param name="saisie">Le texte affiché à l'utilisateur pour indiquer la saisie attendue.</param>
        /// <param name="min">La valeur minimale autorisée pour l'entier saisi.</param>
        /// <param name="max">La valeur maximale autorisée pour l'entier saisi.</param>
        /// <returns>L'entier saisi par l'utilisateur, compris entre la valeur minimale et maximale spécifiée.</returns>
        static int LireEntier(string saisie, int min, int max)
        {
            while (true)
            {
                System.Console.Write($"{saisie} ({min}-{max}): ");
                string? input = System.Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;
                System.Console.WriteLine($"Invalid input. Enter a number between {min} and {max}.");
            }
        }

        /// <summary>
        /// Lit une réponse de l'utilisateur à une question fermée et détermine s'il a répondu par l'affirmative ou la
        /// négative.
        /// </summary>
        /// <remarks>La méthode continue de demander une saisie tant qu'une réponse valide ('y' ou 'n')
        /// n'est pas fournie. La comparaison n'est pas sensible à la casse.</remarks>
        /// <param name="saisie">Le texte de la question à afficher à l'utilisateur avant de demander une réponse. Ce texte doit clairement
        /// indiquer le choix attendu (oui/non).</param>
        /// <returns>true si l'utilisateur saisit 'y' ; sinon, false si l'utilisateur saisit 'n'.</returns>
        static bool LireOuiNon(string saisie)
        {
            while (true)
            {
                System.Console.Write($"{saisie} (y/n): ");
                string? input = System.Console.ReadLine()?.ToLower();
                if (input == "y") return true;
                if (input == "n") return false;
                System.Console.WriteLine("Invalid input. Enter 'y' or 'n'.");
            }
        }


        static string CouleurLabel(Color c) => c == Color.RED ? "Red" : "Yellow";
    }
}