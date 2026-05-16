using System;
using System.Diagnostics.CodeAnalysis;
using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;
using RPower.Stub;

namespace RPower.Console
{
    /// <summary>
    /// Point d'entrée de l'application console RPower. Orchestration de la boucle de jeu, gestion des événements de
    /// GameManager et des interactions utilisateur via la console.
    /// </summary>
    /// <remarks>S'abonne aux événements du GameManager, maintient l'état de la partie (_tourIndex,
    /// _partieTerminee) et fournit des utilitaires pour l'affichage de la grille, la saisie utilisateur et la gestion
    /// du replay. Conçu pour une application console monopolisant le thread principal ; non thread-safe.</remarks>
    [ExcludeFromCodeCoverage]
    internal class Program
    {
        private const string PION_ROUGE = " R "; // Représentation textuelle d'un pion rouge dans la console
        private const string PION_JAUNE = " Y ";// Représentation textuelle d'un pion jaune dans la console
        private const string PION_VIDE = " . "; // Représentation d'une case vide dans la console
        private const string PION_SCARRED = " X ";// Représentation d'une case scarred (endommagée) dans la console
        private const string SEPARATEUR = "+---+---+---+---+---+---+---+"; // Ligne de séparation pour l'affichage de la grille dans la console

        private static readonly string[] BOT_NAMES =
        {
            "Wall-E", "R2-D2", "Terminator", "C3PO",
            "Goldorak", "Astro Boy", "Ultron", "EVA", "JARVIS"
        }; /// Liste de noms de bots célèbres

        private static readonly Random _rng = new Random(); // Générateur d'aléatoires pour les événements et les bots
        private static readonly GameManager _gameMgr = new GameManager();
        private static int _tourIndex = 0;
        private static bool _partieTerminee = false;

        /// <summary>
        /// Démarre l'application et exécute la boucle principale du jeu en orchestrant les événements, la saisie
        /// utilisateur, la gestion des tours et la logique de rejouer.
        /// </summary>
        /// <remarks>Enregistre les gestionnaires d'événements, affiche le titre et lance une boucle de
        /// parties. Pour chaque partie, initialise _tourIndex et _partieTerminee, obtient les joueurs via SaisirMenu,
        /// crée une nouvelle Game avec un identifiant aléatoire et appelle _gameMgr.StartGame. Dans la boucle de tours,
        /// choisit une colonne, appelle _gameMgr.PlayTurn, incrémente le tour et capture les exceptions en affichant un
        /// message d'erreur. Propose de rejouer via LireOuiNon et affiche un message d'au revoir. Utilise
        /// l'entrée/sortie console et a des effets de bord via le gestionnaire de jeu et les événements.</remarks>
        /// <param name="args">Arguments de la ligne de commande (non utilisés).</param>
        internal static void Main(string[] args)
        {
            // Abonnements aux événements d'origine (inchangé)
            _gameMgr.GameStarted += OnGameStarted;
            _gameMgr.TurnChanged += OnTurnChanged;
            _gameMgr.MoveMade += OnMoveMade;
            _gameMgr.GameEnded += OnGameEnded;
            _gameMgr.EventManager.GameEventTriggered += OnGameEventTriggered;

            AfficherTitre();

            // 1. On instancie le manager (qui est notre Stub)
            SaveManager stubManager = new RPower.Stub.StubSaveManager();

            bool rejouer = true;
            while (rejouer)
            {
                _tourIndex = 0;
                _partieTerminee = false;

                Game nouvellePartie;

                // 2. On laisse le choix à l'utilisateur à chaque partie
                if (stubManager.UseStub())
                {
                    // MODE STUB : On charge directement la partie de test
                    System.Console.WriteLine("\n Chargement de la partie du Stub (MonsieurBatache vs RPowerIA)...");
                    nouvellePartie = stubManager.LoadGame(1)!;
                }
                else
                {
                    // MODE NORMAL : Saisie manuelle à la main comme avant !
                    System.Console.WriteLine("\nPour tester le stub de sauvgarde de partie il faut l'activer dans le code (true dans StubSaveManager)");
                    (Player p1, Player p2) = SaisirMenu();
                    nouvellePartie = new Game(_rng.Next(1000, 9999), p1, p2);
                }

                // Le reste de la boucle de jeu ne bouge pas d'un poil
                nouvellePartie.ResetGrid();
                _gameMgr.StartGame(nouvellePartie);

                while (!_partieTerminee)
                {
                    Player joueurActuel = nouvellePartie.Players[_tourIndex % 2];
                    int colonne = ChoisirColonne(nouvellePartie, joueurActuel);

                    try
                    {
                        _gameMgr.PlayTurn(nouvellePartie, colonne, _tourIndex);
                        _tourIndex++;
                    }
                    catch (Exception ex)
                    {
                        System.Console.WriteLine($"Erreur : {ex.Message}");
                    }
                }

                rejouer = LireOuiNon("\nNew game?");
            }

            System.Console.WriteLine("\nThanks for playing RPower! See you soon!");
        }
        /// <summary>
        /// Affiche sur la console les noms et les couleurs des deux joueurs, puis attend que l'utilisateur appuie sur
        /// Entrée.
        /// </summary>
        /// <remarks>Effet de bord : écrit sur la console et bloque le thread courant en attendant l'appui
        /// sur Entrée.</remarks>
        /// <param name="sender">L'objet émetteur de l'événement.</param>
        /// <param name="e">Arguments de l'événement fournissant Player1 et Player2 ainsi que leurs couleurs.</param>
        private static void OnGameStarted(object? sender, GameStartedEventArgs e)
        {
            System.Console.WriteLine($"\n{e.Player1.Name} ({CouleurLabel(e.Player1.Color)}) vs {e.Player2.Name} ({CouleurLabel(e.Player2.Color)})");
            System.Console.WriteLine("Press Enter to start...");
            System.Console.ReadLine();
        }
        /// <summary>
        /// Gère l'événement TurnChanged : efface la console, affiche la grille et indique le joueur courant ainsi que
        /// sa couleur.
        /// </summary>
        /// <param name="sender">Objet ayant déclenché l'événement.</param>
        /// <param name="e">Données de l'événement contenant le joueur courant et les informations associées.</param>
        private static void OnTurnChanged(object? sender, TurnChangedEventArgs e)
        {
            System.Console.Clear();
            AfficherGrille(_gameMgr.CurrentGame!);
            System.Console.WriteLine($"\nTurn of {e.CurrentPlayer.Name} ({CouleurLabel(e.CurrentPlayer.Color)})");
        }
        /// <summary>
        /// Gére les movements
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private static void OnMoveMade(object? sender, MoveMadeEventArgs e)
        {
            System.Console.Clear();
            AfficherGrille(_gameMgr.CurrentGame!);
            System.Console.WriteLine($"\n{e.Player.Name} played column {e.Column + 1}.");
            System.Threading.Thread.Sleep(500);
        }
        /// <summary>
        /// Gère la fin de la partie en marquant l'état comme terminé et en affichant le message de résultat.
        /// </summary>
        /// <remarks>Met à jour le drapeau de fin de partie et appelle AfficherFin avec la grille courante
        /// pour afficher le résultat.</remarks>
        /// <param name="sender">Expéditeur de l'événement.</param>
        /// <param name="e">Arguments d'événement indiquant si la partie est nulle et, le cas échéant, le joueur vainqueur.</param>
        private static void OnGameEnded(object? sender, GameEndedEventArgs e)
        {
            _partieTerminee = true;
            string message = e.IsDraw ? "No winner (Draw)!" : $"{e.Winner!.Name} Wins!";
            AfficherFin(_gameMgr.CurrentGame!.Grid, message);
        }
        /// <summary>
        /// Affiche les informations d'un événement de jeu dans la console, indique le joueur affecté si présent et
        /// suspend l'exécution pendant 9 secondes.
        /// </summary>
        /// <remarks>Modifie la couleur de la console puis la réinitialise; bloque le thread courant avec
        /// Thread.Sleep(9000). Éviter d'appeler depuis l'interface utilisateur ou un thread critique.</remarks>
        /// <param name="sender">Source de l'événement.</param>
        /// <param name="e">Arguments de l'événement (GameEventTriggeredEventArgs) contenant notamment le nom de l'événement et le joueur
        /// affecté.</param>
        private static void OnGameEventTriggered(object? sender, GameEventTriggeredEventArgs e)
        {
            (string nom, string effet) = GetEventInfo(e.EventName);// Récupère le nom lisible et la description de l'effet associés au nom de l'événement

            System.Console.WriteLine();
            System.Console.ForegroundColor = ConsoleColor.Cyan;// Change la couleur de la console pour mettre en évidence l'affichage de l'événement
            System.Console.WriteLine($" EVENT : {nom}");
            System.Console.ResetColor();

            if (e.Player != null)
                System.Console.WriteLine($"  Affected player : {e.Player.Name} ({CouleurLabel(e.Player.Color)})");// Affiche le joueur affecté par l'événement, s'il y en a un

            System.Console.WriteLine($"  Effet : {effet}");
            System.Console.WriteLine("Press Enter to continue...");
            System.Console.ReadLine();
        }
        /// <summary>
        /// Récupère le nom lisible et la description de l'effet associés à un nom d'événement.
        /// </summary>
        /// <remarks>La correspondance est faite via une expression switch sur les noms de types
        /// d'événement ; étendre le switch pour prendre en charge de nouveaux événements.</remarks>
        /// <param name="eventName">Nom du type d'événement (généralement obtenu avec nameof).</param>
        /// <returns>Un tuple (nom, effet) : nom lisible de l'événement et description de son effet. Si le nom est inconnu,
        /// retourne le nom fourni et "Unknown effect.".</returns>
        private static (string nom, string effet) GetEventInfo(string eventName) => eventName switch
        {
            nameof(RatPassageEvent) => ("Rat Scurry", "A rat crosses the grid and ejects 1 to 3 random pawns."),
            nameof(SteamLeakEvent) => ("Steam Leak", "3 consecutive columns become inaccessible."),
            nameof(InstableFloorEvent) => ("Unstable Floor", "A random column shakes: all its pawns move down one space (the bottom one is ejected)."),
            nameof(StormEvent) => ("Storm", "An entire column is cleared."),
            nameof(TremblingHandEvent) => ("Trembling Hand", "The active player might drop their pawn in a column adjacent to the intended one."),
            nameof(AdrenalineEvent) => ("Adrenaline", "The player can play twice in a row."),
            nameof(PanicEvent) => ("Panic", "The player cannot play in the central columns."),
            nameof(FatigueEvent) => ("Fatigue", "The player skips their turn."),
            _ => (eventName, "Unknown effect.")
        };

        /// <summary>
        /// Sert à afficher le menu de sélection du mode de jeu, à créer les joueurs (humains ou bot) et à retourner les instances de Player.
        /// </summary>
        /// <returns>
        /// retourne un tuple (Player, Player) contenant les deux joueurs créés en fonction du choix de l'utilisateur dans le menu.
        /// Le premier joueur est toujours humain et le second peut être soit humain soit bot selon le choix. Si l'utilisateur choisit d'afficher les règles,
        /// la méthode se rappelle récursivement après l'affichage.
        /// </returns>
        static (Player, Player) SaisirMenu()
        {
            System.Console.WriteLine("=== Game mode ===");
            System.Console.WriteLine("1. Player against Player");
            System.Console.WriteLine("2. Player against Bot");
            System.Console.WriteLine("3. Game rules");

            int choix = LireEntier("Your choice", 1, 3);

            if (choix == 3)
            {
                AfficherRegles();
                return SaisirMenu();
            }

            Player p1 = CreerJoueur("Player 1", Color.RED);
            Player p2;

            if (choix == 2)
            {
                string botName = BOT_NAMES[_rng.Next(BOT_NAMES.Length)];
                p2 = new Player(botName, Color.YELLOW, true);
            }
            else
            {
                p2 = CreerJoueur("Player 2", Color.YELLOW);
            }

            return (p1, p2);
        }
        /// <summary>
        /// Récupère le nom du joueur via la console et crée une instance de Player avec ce nom, la couleur spécifiée et
        /// </summary>
        /// <param name="etiquette"></param>
        /// <param name="couleur"></param>
        /// <returns></returns>
        static Player CreerJoueur(string etiquette, Color couleur)
        {
            string nom = LireChaine($"{etiquette} - enter your name");
            return new Player(nom, couleur, false);
        }

        /// <summary>
        /// Sert à demander au joueur courant de choisir une colonne pour jouer son pion.
        /// Si le joueur est un bot, utilise BotManager pour choisir la colonne,
        /// </summary>
        /// <param name="game"></param>
        /// <param name="joueur"></param>
        /// <returns> 
        /// Retourne l'indice de la colonne choisie par le joueur (0-based). Si le joueur est un bot, utilise BotManager pour choisir la colonne,
        /// en vérifiant qu'elle n'est pas bloquée. Si elle est bloquée, choisit la première colonne non bloquée et non pleine.
        /// Affiche le choix du bot dans la console. Si le joueur est humain, demande une entrée jusqu'à ce qu'une colonne valide soit choisie (non bloquée et non pleine)
        /// en affichant des messages d'erreur appropriés.
        /// </returns>
        static int ChoisirColonne(Game game, Player joueur)
        {
            if (joueur.IsBot)
            {
                int col = _gameMgr.BotManager.ChooseColumn(game.Grid, joueur.Color);// Demande au BotManager de choisir une colonne pour le bot
                if (game.IsColumnBlocked(col))
                {
                    for (int i = 0; i < Grid.COLS; i++)
                    {
                        if (!game.IsColumnBlocked(i) && !game.Grid.IsColumnFull(i))// Si la colonne choisie par le bot est bloquée, cherche la première colonne non bloquée et non pleine
                        {
                            col = i;
                            break;
                        }
                    }
                }
                System.Console.WriteLine($"{joueur.Name} (Bot) chooses column {col + 1}.");
                System.Threading.Thread.Sleep(1000);
                return col;
            }

            while (true)
            {
                int col = LireEntier($"{joueur.Name}, choose a column (1-{Grid.COLS})", 1, Grid.COLS) - 1;
                if (game.IsColumnBlocked(col))
                {
                    System.Console.ForegroundColor = ConsoleColor.Magenta;
                    System.Console.WriteLine($"Column {col + 1} is blocked by steam! Choose another one.");// Si la colonne est bloquée, affiche un message d'erreur en magenta et continue à demander une colonne
                    System.Console.ResetColor();
                    continue;
                }
                if (!game.Grid.IsColumnFull(col))
                    return col;
                System.Console.WriteLine("This column is full! Try another one.");// Si la colonne est pleine, affiche un message d'erreur et continue à demander une colonne
            }
        }
        /// <summary>
        /// Affiche la grille de jeu dans la console, en utilisant des symboles pour représenter les pions rouges, jaunes, vides et scarred.
        /// </summary>
        /// <param name="game"></param>
        static void AfficherGrille(Game game)
        {
            Grid grille = game.Grid;
            System.Console.WriteLine();
            for (int x = 0; x < Grid.COLS; x++)
            {
                if (game.IsColumnBlocked(x))
                {
                    System.Console.ForegroundColor = ConsoleColor.Magenta;
                    System.Console.Write($"  {x + 1} ");
                    System.Console.ResetColor();
                }
                else
                {
                    System.Console.Write($"  {x + 1} ");
                }
            }
            System.Console.WriteLine("\n " + SEPARATEUR);

            for (int y = Grid.ROWS - 1; y >= 0; y--)
            {
                System.Console.Write(" |");
                for (int x = 0; x < Grid.COLS; x++)
                {
                    if (game.IsColumnBlocked(x))
                    {
                        System.Console.ForegroundColor = ConsoleColor.Magenta;
                        System.Console.Write(" X ");
                        System.Console.ResetColor();
                        System.Console.Write("|");
                    }
                    else
                    {
                        Pawn? pion = grille.Get(x, y);
                        if (pion == null)
                        {
                            if (grille.IsScarred(x, y))
                            {
                                System.Console.ForegroundColor = ConsoleColor.Magenta;
                                System.Console.Write(PION_SCARRED);
                                System.Console.ResetColor();
                            }
                            else
                            {
                                System.Console.Write(PION_VIDE);
                            }
                            System.Console.Write("|");
                        }
                        else
                        {
                            System.Console.ForegroundColor = (pion.Color == Color.RED) ? ConsoleColor.Red : ConsoleColor.Yellow;
                            System.Console.Write(pion.Color == Color.RED ? PION_ROUGE : PION_JAUNE);
                            System.Console.ResetColor();
                            System.Console.Write("|");
                        }
                    }
                }
                System.Console.WriteLine("\n " + SEPARATEUR);
            }
        }
        /// <summary>
        /// Affiche la grille finale de la partie avec un message indiquant le résultat (gagnant ou match nul) et propose au joueur de revoir l'historique des coups.
        /// Si le joueur accepte, utilise le ReplayManager pour rejouer la partie en affichant chaque coup.
        /// </summary>
        /// <param name="grille"></param>
        /// <param name="message"></param>
        static void AfficherFin(Grid grille, string message)
        {
            System.Console.Clear();
            AfficherGrille(_gameMgr.CurrentGame!);
            System.Console.WriteLine("\n" + new string('═', 30));
            System.Console.WriteLine($"  {message}");
            System.Console.WriteLine(new string('═', 30));

            if (LireOuiNon("\nDo you want to see the moves history?"))
            {
                Move[] moves = _gameMgr.ReplayManager.GetMoves();
                _gameMgr.ReplayManager.ReplayGame(_gameMgr.CurrentGame!, moves);
                System.Console.WriteLine("Press Enter to continue...");
                System.Console.ReadLine();
            }
        }
        /// <summary>
        /// Affiche le titre du jeu "RPOWER" dans la console avec un encadrement décoratif, puis efface la console avant d'afficher le titre.
        /// </summary>
        static void AfficherTitre()
        {
            System.Console.Clear();
            System.Console.WriteLine("╔══════════════════════════════╗");
            System.Console.WriteLine("║            RPOWER            ║");
            System.Console.WriteLine("╚══════════════════════════════╝\n");
        }
        /// <summary>
        /// Affiche les règles du jeu dans la console, expliquant les conditions de victoire et la probabilité d'événements aléatoires,
        /// puis attend que l'utilisateur appuie sur Entrée pour revenir au menu.
        /// </summary>
        static void AfficherRegles()
        {
            System.Console.Clear();
            System.Console.WriteLine("# RPower — Game Rules");
            System.Console.WriteLine();
            System.Console.WriteLine("## 1. General Rules");
            System.Console.WriteLine();
            System.Console.WriteLine("RPower is based on Connect 4, with several unique elements to make the game more complex and immersive.");
            System.Console.WriteLine();
            System.Console.WriteLine("### Objective");
            System.Console.WriteLine("Align 4 tokens of your color before your opponent does.");
            System.Console.WriteLine();
            System.Console.WriteLine("### Basic Information");
            System.Console.WriteLine();
            System.Console.WriteLine("- Grid: 6 rows × 7 columns");
            System.Console.WriteLine("- Players: 2");
            System.Console.WriteLine("- Tokens: 21 per player");
            System.Console.WriteLine("  - Player 1: Iron tokens");
            System.Console.WriteLine("  - Player 2: Copper tokens");
            System.Console.WriteLine();
            System.Console.WriteLine("---");
            System.Console.WriteLine();
            System.Console.WriteLine("## Game Flow");
            System.Console.WriteLine();
            System.Console.WriteLine("Players take turns.");
            System.Console.WriteLine();
            System.Console.WriteLine("On their turn, a player:");
            System.Console.WriteLine();
            System.Console.WriteLine("1. Chooses a column");
            System.Console.WriteLine("2. Drops a token into that column");
            System.Console.WriteLine("3. The token falls to the lowest available position");
            System.Console.WriteLine();
            System.Console.WriteLine("Once the turn is over, control passes to the other player.");
            System.Console.WriteLine();
            System.Console.WriteLine("---");
            System.Console.WriteLine();
            System.Console.WriteLine("## Important Rules");
            System.Console.WriteLine();
            System.Console.WriteLine("- Tokens can only be placed in columns that are not full.");
            System.Console.WriteLine("- Tokens do not float: they always fall to the bottom or onto another token (unless counteracted by events).");
            System.Console.WriteLine("- A 4-token alignment can be:");
            System.Console.WriteLine("  - Horizontal");
            System.Console.WriteLine("  - Vertical");
            System.Console.WriteLine("  - Diagonal");
            System.Console.WriteLine();
            System.Console.WriteLine("---");
            System.Console.WriteLine();
            System.Console.WriteLine("# 2. Random Events");
            System.Console.WriteLine();
            System.Console.WriteLine("To make each game unique, random events can occur at every turn.");
            System.Console.WriteLine();
            System.Console.WriteLine("## How It Works");
            System.Console.WriteLine();
            System.Console.WriteLine("- Every turn, there is a 30% chance that an event will trigger.");
            System.Console.WriteLine("- An event can affect:");
            System.Console.WriteLine("  - The board");
            System.Console.WriteLine("  - A single player");
            System.Console.WriteLine("  - Both players");
            System.Console.WriteLine("- Effects usually last for a single turn.");
            System.Console.WriteLine();
            System.Console.WriteLine("---");
            System.Console.WriteLine();
            System.Console.WriteLine("## Environmental Events");
            System.Console.WriteLine();
            System.Console.WriteLine("| Event           | Effect                                                                   | Weight |");
            System.Console.WriteLine("|-----------------|--------------------------------------------------------------------------|--------|");
            System.Console.WriteLine("| Rat Infestation | A rat runs across the grid and ejects 1 to 3 random tokens               | 14     |");
            System.Console.WriteLine("| Steam Leak      | 3 consecutive columns become inaccessible                                | 8      |");
            System.Console.WriteLine("| Unstable Floor  | A random column shakes: all its tokens drop by one space (last is ejected)| 8      |");
            System.Console.WriteLine("| Storm           | An entire column is cleared                                              | 4      |");
            System.Console.WriteLine();
            System.Console.WriteLine("---");
            System.Console.WriteLine();
            System.Console.WriteLine("## Player-Related Events");
            System.Console.WriteLine();
            System.Console.WriteLine("| Event           | Effect                                                                   | Weight |");
            System.Console.WriteLine("|-----------------|--------------------------------------------------------------------------|--------|");
            System.Console.WriteLine("| Shaky Hand      | The active player might drop their token into an adjacent column          | 8      |");
            System.Console.WriteLine("| Adrenaline      | The player can take 2 consecutive turns                                  | 6      |");
            System.Console.WriteLine("| Panic           | The player cannot place tokens in the central columns                    | 8      |");
            System.Console.WriteLine("| Fatigue         | The player skips their turn                                              | 6      |");
            System.Console.WriteLine();
            System.Console.WriteLine("---");
            System.Console.WriteLine();
            System.Console.WriteLine("## Draw/Tie-Breaker Events");
            System.Console.WriteLine();
            System.Console.WriteLine("| Event           | Effect                                                                   | Weight |");
            System.Console.WriteLine("|-----------------|--------------------------------------------------------------------------|--------|");
            System.Console.WriteLine("| Sudden Death    | The grid resets, and the next 3-token alignment wins the game            | 1      |");
            System.Console.WriteLine("| Ship's Judgment | The game randomly removes tokens until a winner emerges                  | 1      |");
            System.Console.WriteLine("| Partial Reset   | The upper half of the grid is cleared                                    | 1      |");
            System.Console.WriteLine();
            System.Console.WriteLine("---");
            System.Console.WriteLine();
            System.Console.WriteLine("# 3. Token and Event Management");
            System.Console.WriteLine();
            System.Console.WriteLine("- An event can move or destroy tokens depending on its effect.");
            System.Console.WriteLine("- If an affected space is empty, the event has no impact.");
            System.Console.WriteLine("- An event does not directly trigger a win by alignment.");
            System.Console.WriteLine("- Alignments are verified only after the player's full turn is completed.");
            System.Console.WriteLine();
            System.Console.WriteLine("---");
            System.Console.WriteLine();
            System.Console.WriteLine("# 4. End of Game");
            System.Console.WriteLine();
            System.Console.WriteLine("- A player wins when they align 4 tokens.");
            System.Console.WriteLine("- The winner adds a victory to their score.");
            System.Console.WriteLine();
            System.Console.WriteLine("## In Case of a Draw");
            System.Console.WriteLine();
            System.Console.WriteLine("If the grid is completely filled:");
            System.Console.WriteLine();
            System.Console.WriteLine("1. The game is declared a tie");
            System.Console.WriteLine("2. A special tie-breaker event is triggered");
            System.Console.WriteLine("3. Gameplay continues until a winner emerges");
            System.Console.WriteLine();
            System.Console.WriteLine("---");
            System.Console.WriteLine();
            System.Console.WriteLine("## End Animation");
            System.Console.WriteLine();
            System.Console.WriteLine("The losing player's character undergoes an animation where the opponent neutralizes them.");
            System.Console.WriteLine("\nPress ENTER to return to menu...");
            System.Console.ReadLine();
        }
        /// <summary>
        /// Lit une chaîne de caractères non vide depuis la console en affichant une invite.
        /// Continue à demander tant que l'entrée est vide ou ne contient que des espaces.
        /// </summary>
        /// <param name="invite"></param>
        /// <returns></returns>
        static string LireChaine(string invite)
        {
            while (true)
            {
                System.Console.Write($"{invite}: ");
                string? input = System.Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) return input;// Si l'entrée n'est pas vide ou ne contient pas que des espaces, la retourne; sinon, continue à demander
            }
        }
        /// <summary>
        /// Lit un entier depuis la console en affichant une invite, et continue à demander tant que l'entrée n'est pas un entier valide
        /// ou n'est pas dans la plage spécifiée (min-max).
        /// </summary>
        /// <param name="invite"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        static int LireEntier(string invite, int min, int max)
        {
            while (true)
            {
                System.Console.Write($"{invite}: ");
                if (int.TryParse(System.Console.ReadLine(), out int val) && val >= min && val <= max)// Si l'entrée peut être convertie en entier et est dans la plage min-max, la retourne; sinon, continue à demander
                    return val;
                System.Console.WriteLine($"Please enter a number between {min} and {max}.");
            }
        }

        /// <summary>
        /// Lit une réponse yes/no depuis la console en affichant une invite, et continue à demander tant que l'entrée n'est pas "y" ou "n".
        /// </summary>
        /// <param name="invite"></param>
        /// <returns></returns>
        static bool LireOuiNon(string invite)
        {
            while (true)
            {
                System.Console.Write($"{invite} (y/n): ");
                string? input = System.Console.ReadLine()?.ToLower();
                if (input == "y") return true;
                if (input == "n") return false;
            }
        }
        /// Les méthodes utilitaires suivantes fournissent des fonctionnalités d'affichage et de saisie pour la console,
        /// ainsi que des conversions de données spécifiques au jeu (comme CouleurLabel pour afficher les couleurs des joueurs).
        /// Elles sont utilisées à travers le code pour maintenir une interface utilisateur cohérente et gérer les interactions avec l'utilisateur.
        static string CouleurLabel(Color c) => c == Color.RED ? "Red" : "Yellow";
    }
}
