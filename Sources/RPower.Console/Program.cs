using System;
using System.Diagnostics.CodeAnalysis;
using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;

namespace RPower.Console
{
    /// <summary>
    /// Point d'entrée de l'application console RPower. Orchestration de la boucle de jeu, gestion des événements de
    /// GameManager et des interactions utilisateur via la console.
    /// </summary>
    [ExcludeFromCodeCoverage]
    internal static class Program
    {
        private const string PION_ROUGE = " R ";
        private const string PION_JAUNE = " Y ";
        private const string PION_VIDE = " . ";
        private const string PION_SCARRED = " X ";
        private const string SEPARATEUR = "+---+---+---+---+---+---+---+";

        private static readonly string[] BOT_NAMES =
        {
            "Wall-E", "R2-D2", "Terminator", "C3PO",
            "Goldorak", "Astro Boy", "Ultron", "EVA", "JARVIS"
        };

        private static readonly Random _rng = new Random();
        private static readonly GameManager _gameMgr = new GameManager();

        // Constantes de secours pour la taille de la grille (Puissance 4 standard)
        private const int NB_COLONNES = 7;
        private const int NB_LIGNES = 6;

        internal static void Main(string[] args)
        {
            int tourIndex = 0;
            bool partieTerminee = false;
            Game nouvellePartie = null!;

            // Abonnements aux événements
            _gameMgr.GameStarted += OnGameStarted;
            _gameMgr.TurnChanged += OnTurnChanged;
            _gameMgr.MoveMade += OnMoveMade;
            _gameMgr.GameEnded += (s, e) =>
            {
                partieTerminee = true;
                string message = string.IsNullOrEmpty(e.Winner) ? "No winner (Draw)!" : $"{e.Winner} Wins!";
                AfficherFin(nouvellePartie, message);
            };
            _gameMgr.EventManager.GameEventTriggered += OnGameEventTriggered;

            AfficherTitre();

            bool rejouer = true;
            while (rejouer)
            {
                tourIndex = 0;
                partieTerminee = false;

                System.Console.WriteLine("\n[Mode Normal] Initialisation de la partie...");
                (Player p1, Player p2) = SaisirMenu();

                string[] playerNames = { p1.Name, p2.Name };
                nouvellePartie = new Game(playerNames, true);

                _gameMgr.StartGame(nouvellePartie);

                while (!partieTerminee)
                {
                    Player joueurActuel = nouvellePartie.Players[tourIndex % 2];
                    int colonne = ChoisirColonne(nouvellePartie, joueurActuel);

                    try
                    {
                        _gameMgr.PlayTurn(nouvellePartie, colonne);
                        tourIndex++;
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

        private static void OnGameStarted(object? sender, GameStartedEventArgs e)
        {
            System.Console.WriteLine("\nGame Started!");
            System.Console.WriteLine("Press Enter to start...");
            System.Console.ReadLine();
        }

        private static void OnTurnChanged(object? sender, TurnChangedEventArgs e)
        {
            System.Console.Clear();
            System.Console.WriteLine($"\nTurn of {e.CurrentPlayer.Name} ({CouleurLabel(e.CurrentPlayer.Color)})");
        }

        private static void OnMoveMade(object? sender, MoveMadeEventArgs e)
        {
            System.Console.Clear();
            System.Console.WriteLine($"\nA move was made.");
            System.Threading.Thread.Sleep(500);
        }

        private static void OnGameEventTriggered(object? sender, GameEventTriggeredEventArgs e)
        {
            (string nom, string effet) = GetEventInfo(e.EventName);

            System.Console.WriteLine();
            System.Console.ForegroundColor = ConsoleColor.Cyan;
            System.Console.WriteLine($" EVENT : {nom}");
            System.Console.ResetColor();

            if (e.Player != null)
                System.Console.WriteLine($"   Affected player : {e.Player.Name} ({CouleurLabel(e.Player.Color)})");

            System.Console.WriteLine($"   Effet : {effet}");
            System.Console.WriteLine("Press Enter to continue...");
            System.Console.ReadLine();
        }

        private static (string nom, string effet) GetEventInfo(string eventName) => eventName switch
        {
            nameof(RatPassageEvent) => ("Rat Scurry", "A rat crosses the grid and ejects 1 to 3 random pawns."),
            nameof(SteamLeakEvent) => ("Steam Leak", "3 consecutive columns become inaccessible."),
            nameof(InstableFloorEvent) => ("Unstable Floor", "A random column shakes: all its pawns move down one space (the bottom one is ejected)."),
            nameof(StormEvent) => ("Storm", "An entire column is cleared."),
            nameof(TremblingHandEvent) => ("Trembling Hand", "The active player might drop their pawn in a column adjacent to the intended one."),
            nameof(AdrenalineEvent) => ("Adrenaline", "The player had two pawn"),
            nameof(PanicEvent) => ("Panic", "The player cannot play in the central columns."),
            nameof(FatigueEvent) => ("Fatigue", "The player skips their turn."),
            _ => (eventName, "Unknown effect.")
        };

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

        static Player CreerJoueur(string etiquette, Color couleur)
        {
            string nom = LireChaine($"{etiquette} - enter your name");
            return new Player(nom, couleur, false);
        }

        static int ChoisirColonne(Game game, Player joueur)
        {
            if (joueur.IsBot)
                return ChoisirColonnePourBot(game, joueur);

            while (true)
            {
                int col = LireEntier($"{joueur.Name}, choose a column (1-{NB_COLONNES})", 1, NB_COLONNES) - 1;

                // FIX: Appel de la méthode locale VerifierColonneBloquee
                if (VerifierColonneBloquee(col))
                {
                    System.Console.ForegroundColor = ConsoleColor.Magenta;
                    System.Console.WriteLine($"Column {col + 1} is blocked by steam! Choose another one.");
                    System.Console.ResetColor();
                    continue;
                }
                if (!game.Grid.IsColumnFull(col))
                    return col;
                System.Console.WriteLine("This column is full! Try another one.");
            }
        }

        static int ChoisirColonnePourBot(Game game, Player joueur)
        {
            int col = _gameMgr.BotManager.ChooseColumn(game.Grid, joueur.Color);

            // FIX: Appel de la méthode locale VerifierColonneBloquee
            if (VerifierColonneBloquee(col))
            {
                for (int i = 0; i < NB_COLONNES; i++)
                {
                    if (!VerifierColonneBloquee(i) && !game.Grid.IsColumnFull(i))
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

        static void AfficherGrille(Game game)
        {
            Grid grille = game.Grid;
            System.Console.WriteLine();

            for (int x = 0; x < NB_COLONNES; x++)
            {
                // FIX: Appel de la méthode locale VerifierColonneBloquee
                if (VerifierColonneBloquee(x))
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

            for (int y = NB_LIGNES - 1; y >= 0; y--)
            {
                System.Console.Write(" |");
                for (int x = 0; x < NB_COLONNES; x++)
                    AfficherCellule(game, grille, x, y);
                System.Console.WriteLine("\n " + SEPARATEUR);
            }
        }

        static void AfficherCellule(Game game, Grid grille, int x, int y)
        {
            // FIX: Appel de la méthode locale VerifierColonneBloquee
            if (VerifierColonneBloquee(x))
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

        static void AfficherFin(Game game, string message)
        {
            System.Console.Clear();
            AfficherGrille(game);
            System.Console.WriteLine("\n" + new string('═', 30));
            System.Console.WriteLine($"  {message}");
            System.Console.WriteLine(new string('═', 30));

            if (LireOuiNon("\nDo you want to see the moves history?"))
            {
                System.Console.WriteLine("Replay unavailable with current signatures.");
                System.Console.WriteLine("Press Enter to continue...");
                System.Console.ReadLine();
            }
        }

        /// <summary>
        /// FIX: Méthode de secours pour centraliser la vérification des colonnes bloquées.
        /// Si votre bibliothèque stocke cette information ailleurs (ex: _gameMgr.EventManager.IsBlocked(col)),
        /// changez simplement le retour ci-dessous.
        /// </summary>
        private static bool VerifierColonneBloquee(int col)
        {
            // Par défaut renvoie false pour ne bloquer le jeu console à aucun moment.
            // Si vous trouvez la propriété correspondante dans RPower.Lib, liez-la ici.
            return false;
        }

        static void AfficherTitre()
        {
            System.Console.Clear();
            System.Console.WriteLine("╔══════════════════════════════╗");
            System.Console.WriteLine("║            RPOWER            ║");
            System.Console.WriteLine("╚══════════════════════════════╝\n");
        }

        static void AfficherRegles()
        {
            System.Console.Clear();
            System.Console.WriteLine("# RPower — Game Rules\n");
            System.Console.ReadLine();
        }

        private static int LireEntier(string message, int min, int max)
        {
            while (true)
            {
                System.Console.Write($"{message} ({min}-{max}) : ");
                if (int.TryParse(System.Console.ReadLine(), out int resultat) && resultat >= min && resultat <= max)
                    return resultat;
                System.Console.WriteLine("Invalid entry.");
            }
        }

        private static string LireChaine(string message)
        {
            while (true)
            {
                System.Console.Write($"{message} : ");
                string? saisie = System.Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(saisie)) return saisie;
            }
        }

        private static bool LireOuiNon(string message)
        {
            System.Console.Write($"{message} (y/n) : ");
            string? saisie = System.Console.ReadLine()?.ToLower();
            return saisie == "y" || saisie == "yes" || saisie == "o" || saisie == "oui";
        }

        private static string CouleurLabel(Color c) => c == Color.RED ? "Red" : "Yellow";
    }
}