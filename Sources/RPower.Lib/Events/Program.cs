using RPower.Lib.Events;
using RPower.Lib.Manager;
using RPower.Lib.Model;

namespace RPower.Console
{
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

        static void Main(string[] args)
        {
            _gameMgr.GameStarted += OnGameStarted;
            _gameMgr.TurnChanged += OnTurnChanged;
            _gameMgr.MoveMade += OnMoveMade;
            _gameMgr.GameEnded += OnGameEnded;

            AfficherTitre();

            bool rejouer = true;
            while (rejouer)
            {
                _tourIndex = 0;
                _partieTerminee = false;

                Game game = SaisirMenu();
                _gameMgr.StartGame(game);

                while (!_partieTerminee)
                {
                    int colonne = ChoisirColonne(_gameMgr.CurrentGame!.Grid, _gameMgr.CurrentGame.Players[_tourIndex % 2]);
                    _gameMgr.PlayTurn(_gameMgr.CurrentGame, colonne, _tourIndex);
                    _tourIndex++;
                }

                rejouer = LireOuiNon("\nNew game?");
            }

            System.Console.WriteLine("\nThanks for playing RPower! See you soon!");
        }

        private static void OnGameStarted(object? sender, GameStartedEventArgs e)
        {
            System.Console.WriteLine($"\n{e.Player1.Name} ({CouleurLabel(e.Player1.Color)}) vs {e.Player2.Name} ({CouleurLabel(e.Player2.Color)})");
            System.Console.WriteLine("Press Enter to start...");
            System.Console.ReadLine();
        }

        private static void OnTurnChanged(object? sender, TurnChangedEventArgs e)
        {
            System.Console.Clear();
            AfficherGrille(_gameMgr.CurrentGame!.Grid);
            System.Console.WriteLine($"\nTurn of {e.CurrentPlayer.Name} ({CouleurLabel(e.CurrentPlayer.Color)})");
        }

        private static void OnMoveMade(object? sender, MoveMadeEventArgs e) { }

        private static void OnGameEnded(object? sender, GameEndedEventArgs e)
        {
            _partieTerminee = true;
            string message = e.IsDraw ? "No winner !" : $"{e.Winner!.Name} Win !";
            AfficherFin(_gameMgr.CurrentGame!.Grid, message);
        }

        private static Game SaisirMenu()
        {
            System.Console.WriteLine("\n1. Player vs Player");
            System.Console.WriteLine("2. Player vs Bot");
            int choix = LireEntier("Choose mode", 1, 2);

            string nom1 = LireChaine("Player 1 name");
            Player p1 = new Player(nom1, Color.RED, false);

            Player p2;
            if (choix == 2)
            {
                string botName = BOT_NAMES[_rng.Next(BOT_NAMES.Length)];
                p2 = new Player(botName, Color.YELLOW, true);
                System.Console.WriteLine($"Bot opponent: {botName}");
            }
            else
            {
                string nom2 = LireChaine("Player 2 name");
                p2 = new Player(nom2, Color.YELLOW, false);
            }

            int gameId = _rng.Next();
            return new Game(gameId, p1, p2);
        }

        private static int ChoisirColonne(Grid grille, Player joueur)
        {
            if (joueur.IsBot)
            {
                int colonne = _gameMgr.BotManager.ChooseColumn(grille, joueur.Color);
                System.Console.WriteLine($"Bot chooses column {colonne + 1}.");
                System.Threading.Thread.Sleep(700);
                return colonne;
            }

            while (true)
            {
                int col = LireEntier($"{joueur.Name}, choose a column", 1, Grid.COLS) - 1;
                if (!grille.IsColumnFull(col)) return col;
                System.Console.WriteLine("Column full. Choose another.");
            }
        }

        static void AfficherTitre()
        {
            System.Console.Clear();
            System.Console.WriteLine("╔══════════════════════════════╗");
            System.Console.WriteLine("║            RPower            ║");
            System.Console.WriteLine("╚══════════════════════════════╝");
            System.Console.WriteLine();
        }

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

        static void AfficherFin(Grid grille, string message)
        {
            System.Console.Clear();
            AfficherGrille(grille);
            System.Console.WriteLine();
            System.Console.WriteLine("══════════════════════════════");
            System.Console.WriteLine($"  {message}");

            if (LireOuiNon("\nDo you want to see the replay?"))
            {
                _gameMgr.ReplayManager.ReplayGame(grille, _gameMgr.ReplayManager.GetMoves());
                System.Console.WriteLine("Press enter to continue...");
                System.Console.ReadLine();
            }
        }

        static string LireChaine(string saisie)
        {
            while (true)
            {
                System.Console.Write($"{saisie}: ");
                string? input = System.Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) return input;
                System.Console.WriteLine("Name cannot be empty.");
            }
        }

        static int LireEntier(string saisie, int min, int max)
        {
            while (true)
            {
                System.Console.Write($"{saisie} ({min}-{max}): ");
                string? input = System.Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max) return value;
                System.Console.WriteLine($"Invalid input. Enter a number between {min} and {max}.");
            }
        }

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
