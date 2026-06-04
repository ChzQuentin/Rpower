using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using RPower.Lib.EventArgs;
using RPower.Lib.Managers;
using RPower.Lib.Models;
using RPower.Lib.Persistence;
using RPower.Xml;
using RPower.Stub;

namespace RPower.Console
{
    /// <summary>
    /// Entry point for the RPower console application. Orchestration of the game loop, management of GameManager events and user interactions via the console.
    /// </summary>
    [ExcludeFromCodeCoverage]
    internal static class Program
    {
        private const string PION_ROUGE = " R ";
        private const string PION_JAUNE = " Y ";
        private const string PION_VIDE = " . ";
        private const string PION_SCARRED = " X ";
        private const string SEPARATOR = "+---+---+---+---+---+---+---+";
        private const string HIGH_PART = "╔══════════════════════════════╗";
        private const string LOW_PART = "╚══════════════════════════════╝\n";
        private const string SEPARATION = "==============================";

        private static GameManager GameManager = new GameManager();
        private static ILoadManager LoadManager = new XmlLoadManager();
        private static ISaveManager SaveManager = new XmlSaveManager();

        private static void Main(string[] args)
        {
            // Event subscription
            GameManager.TurnChanged += OnTurnChanged;
            GameManager.EventManager.GameEventPlayed += OnGameEventPlayed;

            ShowTitle();

            Menu();
        }

        private static void PlayGame()
        {
            int col = -1;

            if (GameManager.Game == null) throw new ArgumentNullException(nameof(GameManager.Game));

            System.Console.Clear();
            System.Console.WriteLine("Game Started!");
            System.Console.WriteLine(GameManager.Game.Players[0].Name + " vs " + GameManager.Game.Players[1].Name + "\n");

            while (!GameManager.IsGameOver())
            {
                ShowGrid();

                col = PlayerChooseColumn();

                // If the choice is -1, the player want to exit the party
                if (col == -1)
                {
                    EndGame();
                    break;
                }

                GameManager.PlayTurn(col);

                if (GameManager.IsGameOver())
                {
                    string loserName = string.Empty;
                    string winnerName = GameManager.WinManager.GetWinnerName(GameManager.Game) ?? "";

                    if (GameManager.WinManager.IsWinner(GameManager.Game.Grid))
                    {
                        foreach (Player p in GameManager.Game.Players) if (p.Name != winnerName) { loserName = p.Name; break; }
                        SaveHistory(winnerName, loserName);
                    }

                    string message = string.IsNullOrEmpty(winnerName) ? "No winner, it's a draw!" : $"{winnerName} Wins!\nAnd {loserName} loses...";
                    ShowEnd(message);
                }
            }
        }

        private static void Menu()
        {
            while (WhatToDo())
            {
                try
                {
                    PlayGame();
                }
                catch(Exception e)
                {
                    System.Console.WriteLine("Error: ", e.Message);
                    System.Console.WriteLine("\nPress ENTER to continue...");
                    System.Console.ReadLine();
                }
            }

            System.Console.WriteLine("\nThanks for playing RPower!");
        }

        private static void OnTurnChanged(object? sender, TurnChangedEventArgs e)
        {
            System.Console.Clear();
            System.Console.WriteLine($"\nTurn of {e.CurrentPlayer.Name} ({ColorLabel(e.CurrentPlayer.Color)})");
        }

        private static void OnGameEventPlayed(object? sender, GameEventPlayedEventArgs e)
        {
            (string Name, string effect) = GetEventInfo(e.Name);

            System.Console.WriteLine();
            System.Console.ForegroundColor = ConsoleColor.Cyan;
            System.Console.WriteLine($"Event: {Name}");
            System.Console.ResetColor();

            if (e.Player != null) System.Console.WriteLine($"Affected player: {e.Player.Name} ({ColorLabel(e.Player.Color)})");

            System.Console.WriteLine($"Effect: {effect}");
            System.Console.WriteLine("\nPress ENTER to continue...");
            System.Console.ReadLine();
        }

        private static (string name, string effet) GetEventInfo(string eventName) => eventName switch
        {
            nameof(RatPassageEvent) => ("Rat Passage", "A rat crosses the grid and ejects 1 to 3 random pawns."),
            nameof(SteamLeakEvent) => ("Steam Leak", "3 consecutive columns become invisible."),
            nameof(UnstableFloorEvent) => ("Unstable Floor", "A random column shakes: all its pawns move down one space (the bottom one is ejected)."),
            nameof(StormEvent) => ("Storm", "An entire column is cleared."),
            nameof(TremblingHandEvent) => ("Trembling Hand", "The active player might drop their pawn in a column adjacent to the intended one."),
            nameof(AdrenalineEvent) => ("Adrenaline", "The player had two pawn"),
            nameof(PanicEvent) => ("Panic", "The player cannot play in the central columns."),
            nameof(FatigueEvent) => ("Fatigue", "The player skips their turn."),
            _ => (eventName, "Unknown effect.")
        };

        private static bool WhatToDo()
        {
            System.Console.Clear();
            System.Console.WriteLine("=== Action ===\n");
            System.Console.WriteLine("1. Play Game");
            System.Console.WriteLine("2. View History");
            System.Console.WriteLine("3. Game rules");
            System.Console.WriteLine("4. Exit\n");

            int choice = ReadIntChoice("Your choice", 1, 4);

            if (choice == 3)
            {
                ShowRules();
                return WhatToDo();
            }
            else if (choice == 2)
            {
                ShowHistory();
                return WhatToDo();
            }
            else if (choice == 1)
            {
                ShowGameMode();
                System.Console.Clear();
                return true;
            }

            return false;
        }

        private static void EndGame()
        {
            if (GameManager.Game == null) throw new ArgumentNullException(nameof(GameManager.Game));

            System.Console.Clear();
            if(ReadBoolChoice("Do you want to save the game"))
            {
                ShowGames();
                System.Console.WriteLine();
                int slot = ReadIntChoice("Choose a game slot", 1, 5) - 1;
                SaveManager.SaveGame(slot, GameManager.Game);
                System.Console.WriteLine("Game saved.");
            }
        }

        private static void SaveHistory(string winner, string loser)
        {
            int id = 0;
            GameHistory[]? gameHistories = LoadManager.LoadHistory();

            if (! (gameHistories == null || gameHistories.Length == 0))
            {
                foreach(GameHistory history in gameHistories)
                {
                    if(history != null) id++;
                }
                gameHistories[id % GameHistory.HISTORY_SIZE] = new GameHistory(id, winner, loser);
                SaveManager.SaveHistory(gameHistories);
            }
            else
            {
                gameHistories = new GameHistory[GameHistory.HISTORY_SIZE];
                gameHistories[0] = new GameHistory(id, winner, loser);
                SaveManager.SaveHistory(gameHistories);
            }
        }

        private static void ShowHistory()
        {
            System.Console.Clear();

            GameHistory[]? gameHistories = LoadManager.LoadHistory();

            if (gameHistories == null || gameHistories.Length == 0)
            {
                System.Console.WriteLine("No history available.");
                Thread.Sleep(1250);
                return;
            }

            System.Console.WriteLine("=== Game History ===\n");

            foreach (GameHistory history in gameHistories)
            {
                if(history != null)
                {
                    System.Console.WriteLine($"Game #{history.Id + 1}:\t\tWinner: {history.WinnerName}\tLoser: {history.LoserName}");
                }
            }

            System.Console.WriteLine("\nPress ENTER to continue...");
            System.Console.ReadLine();
        }

        private static void ShowGameMode()
        {
            System.Console.Clear();
            System.Console.WriteLine("=== Game Mode ===\n");
            System.Console.WriteLine("1. Player against Player");
            System.Console.WriteLine("2. Player against Bot");
            System.Console.WriteLine("3. Load Game\n");

            int choice = ReadIntChoice("Your choice", 1, 3);

            if(choice == 3)
            {
                ShowGames();

                Game[]? games = LoadManager.ListGames();
                if (games == null || games.Length == 0)
                {
                    ShowGameMode();
                    return;
                }

                int slot = ReadIntChoice("Choose a game slot", 1, 5) - 1;

                Game? game = LoadManager.LoadGame(slot);

                if (game == null)
                {
                    System.Console.WriteLine("\nNo saved game in this slot.");
                    Thread.Sleep(1250);
                    ShowGameMode();
                    return;
                }
                GameManager.StartGame(game);
                return;
            }

            string p1 = ReadString("Player 1 - Enter your name");
            string p2 = "Bot";
            string[] players = { p1, p2 };
            bool isBot = true;

            if(choice == 1)
            {
                p2 = ReadString("Player 2 - Enter your name");
                isBot = false;
                players = [p1, p2];
                GameManager.NewGame(players, isBot);
                return;
            }

            GameManager.NewGame(players, isBot);
        }

        private static void ShowGames()
        {
            System.Console.Clear();

            Game[]? games = LoadManager.ListGames();

            if (games == null || games.Length == 0)
            {
                System.Console.WriteLine("No saved games available.");
                Thread.Sleep(1250);
                return;
            }

            System.Console.WriteLine("=== Saved Games ===\n");

            foreach (Game game in games)
            {
                if (game == null) break;
                string player1 = game.Players.Length > 0 ? game.Players[0].Name : "Unknown";
                string player2 = game.Players.Length > 1 ? game.Players[1].Name : "Unknown";

                System.Console.WriteLine($"Slot: {game.Slot + 1}\t\tPlayers: {player1} vs {player2}\tTurns: {game.Turn}");
            }
        }

        private static int ChooseColumnBot()
        {
            if (GameManager.Game == null) throw new ArgumentNullException(nameof(GameManager.Game));

            int col = GameManager.BotManager.ChooseColumn(GameManager.Game.Grid, GameManager.Game.Players[1].Color);

            if (BlockedColumnVerification(col))
            {
                for (int i = 0; i < Grid.COLUMNS; i++)
                {
                    if (!BlockedColumnVerification(i) && !GameManager.Game.Grid.IsColumnFull(i))
                    {
                        col = i;
                        break;
                    }
                }
            }
            System.Console.WriteLine($"\n{GameManager.Game.Players[1].Name} chooses column {col + 1}.");
            Thread.Sleep(1250);
            return col;
        }

        private static int PlayerChooseColumn()
        {
            if (GameManager.Game == null) throw new ArgumentNullException(nameof(GameManager.Game));

            int col = 0;

            if(GameManager.Game.Players[1].IsBot && GameManager.Game.CurrentPlayerName == GameManager.Game.Players[1].Name)
            {
                return ChooseColumnBot();
            }

            while(true)
            {
                col = ReadIntChoice($"\nEnter 0 to exit game\n\n{GameManager.Game.CurrentPlayerName} choose a column", 0, Grid.COLUMNS) - 1;

                if (col == -1) return col;

                if(BlockedColumnVerification(col))
                {
                    System.Console.ForegroundColor = ConsoleColor.Magenta;
                    System.Console.WriteLine($"Column {col + 1} is blocked! Try another one.");
                    System.Console.ResetColor();
                }
                if (!GameManager.Game.Grid.IsColumnFull(col))
                {
                    return col;
                }

                System.Console.WriteLine($"Column {col + 1} is full! Try another one.");
            }
        }

        private static void ShowGrid()
        {
            System.Console.WriteLine();

            for(int x = 0; x < Grid.COLUMNS; x++)
            {
                if(BlockedColumnVerification(x))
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
            System.Console.WriteLine("\n " + SEPARATOR);

            for(int y = Grid.ROWS - 1; y >= 0; y--)
            {
                System.Console.Write(" |");
                for (int x = 0; x < Grid.COLUMNS; x++) ShowCell(x, y);
                System.Console.WriteLine("\n " + SEPARATOR);
            }
        }

        private static void ShowCell(int x, int y)
        {
            if (GameManager.Game == null)
                throw new ArgumentNullException(nameof(GameManager.Game));

            if (BlockedColumnVerification(x))
            {
                ShowBlockedCell();
                return;
            }

            ShowPawnCell(x, y);
        }

        private static void ShowPawnCell(int x, int y)
        {
            Pawn? pion = GameManager.Game!.Grid.Pawns[x, y];

            if (pion == null)
            {
                ShowScarredCell(x, y);
                System.Console.Write("|");
                return;
            }

            System.Console.ForegroundColor = pion.Color == Color.RED ? ConsoleColor.Red : ConsoleColor.Yellow;

            System.Console.Write(
                pion.Color == Color.RED ? PION_ROUGE : PION_JAUNE
            );

            System.Console.ResetColor();
            System.Console.Write("|");
        }

        private static void ShowBlockedCell()
        {
            System.Console.ForegroundColor = ConsoleColor.Magenta;
            System.Console.Write(" X ");
            System.Console.ResetColor();
            System.Console.Write("|");
        }

        private static void ShowScarredCell(int x, int y)
        {
            if (GameManager.Game!.Grid.ScarredPawns[x, y])
            {
                System.Console.ForegroundColor = ConsoleColor.DarkBlue;
                System.Console.Write(PION_SCARRED);
                System.Console.ResetColor();
            }
            else
            {
                System.Console.Write(PION_VIDE);
            }
        }

        private static void ShowEnd(string message)
        {
            if (GameManager.Game == null) throw new ArgumentNullException(nameof(GameManager.Game));

            System.Console.Clear();
            ShowGrid();

            System.Console.WriteLine(SEPARATION);
            System.Console.WriteLine(message);
            System.Console.WriteLine(SEPARATION);

            if (ReadBoolChoice("\nDo you want to see the replay"))
            {
                ReplayGame();
                System.Console.WriteLine("\nPress ENTER to continue...");
                System.Console.ReadLine();
            }
        }

        private static bool BlockedColumnVerification(int col)
        {
            if (GameManager.Game == null) throw new ArgumentNullException(nameof(GameManager.Game));

            return GameManager.Game.BlockedColumns[col];
        }

        private static void ShowTitle()
        {
            System.Console.Clear();
            System.Console.WriteLine(HIGH_PART);
            System.Console.WriteLine("║            RPOWER            ║");
            System.Console.WriteLine(LOW_PART);
            Thread.Sleep(1250);
        }

        private static void ShowRules()
        {
            System.Console.Clear();

            System.Console.WriteLine(HIGH_PART);
            System.Console.WriteLine("║         GENERAL RULES        ║");
            System.Console.WriteLine(LOW_PART);

            System.Console.WriteLine("RPower is inspired by Connect Four, with unique mechanics");
            System.Console.WriteLine("designed to make each match more strategic and immersive.\n");

            System.Console.WriteLine("Objective:");
            System.Console.WriteLine("- Align 4 pawns of your color before your opponent.\n");

            System.Console.WriteLine("Board:");
            System.Console.WriteLine("- 6 rows × 7 columns.\n");

            System.Console.WriteLine("Players:");
            System.Console.WriteLine("- 2 players.\n");

            System.Console.WriteLine("Pawns:");
            System.Console.WriteLine("- 21 pawns per player.");
            System.Console.WriteLine("- One player uses Iron Pawns, the other Copper Pawns.\n");

            System.Console.WriteLine("A. Match Flow");
            System.Console.WriteLine("- Players take turns.");
            System.Console.WriteLine("- On their turn, a player chooses a column and inserts a pawn.");
            System.Console.WriteLine("- The pawn falls to the lowest available position in that column.");
            System.Console.WriteLine("- The turn then passes to the other player.\n");

            System.Console.WriteLine("B. Important Rules");
            System.Console.WriteLine("- Pawns can only be placed in non-full columns.");
            System.Console.WriteLine("- Pawns never float: they always rest on the bottom");
            System.Console.WriteLine("  of the board or on top of another pawn");
            System.Console.WriteLine("  (unless modified by an event).");
            System.Console.WriteLine("- A line of 4 pawns can be horizontal, vertical,");
            System.Console.WriteLine("  or diagonal.\n");

            System.Console.WriteLine(HIGH_PART);
            System.Console.WriteLine("║         RANDOM EVENTS        ║");
            System.Console.WriteLine(LOW_PART);

            System.Console.WriteLine("To make every match unique, random events may occur.");
            System.Console.WriteLine("- Chance per turn: 30%");
            System.Console.WriteLine("- Events can affect the board, one player,");
            System.Console.WriteLine("  or both players for a single turn.\n");

            System.Console.WriteLine("=== Environmental Events ===\n");
            System.Console.WriteLine("Rat Passage        (Weight: 14)");
            System.Console.WriteLine("  A rat crosses the board and ejects");
            System.Console.WriteLine("  1 to 3 random pawns.\n");

            System.Console.WriteLine("Steam Leak         (Weight: 8)");
            System.Console.WriteLine("  3 consecutive columns become unavailable.\n");

            System.Console.WriteLine("Unstable Floor     (Weight: 8)");
            System.Console.WriteLine("  A random column shakes.");
            System.Console.WriteLine("  All pawns in that column move down by one cell,");
            System.Console.WriteLine("  and the bottom pawn is ejected.\n");

            System.Console.WriteLine("Storm              (Weight: 4)");
            System.Console.WriteLine("  An entire column is emptied.\n");

            System.Console.WriteLine("=== Player Events ===\n");
            System.Console.WriteLine("Trembling Hand         (Weight: 8)");
            System.Console.WriteLine("  The active player's pawn may land");
            System.Console.WriteLine("  in a neighboring column instead.\n");

            System.Console.WriteLine("Adrenaline         (Weight: 6)");
            System.Console.WriteLine("  The player may place 2 pawns");
            System.Console.WriteLine("  in the same column.\n");

            System.Console.WriteLine("Panic              (Weight: 8)");
            System.Console.WriteLine("  The player cannot place a pawn");
            System.Console.WriteLine("  in the central columns.\n");

            System.Console.WriteLine("Fatigue            (Weight: 6)");
            System.Console.WriteLine("  The player skips their turn.\n");

            System.Console.WriteLine(HIGH_PART);
            System.Console.WriteLine("║   PAWN AND EVENT MANAGEMENT  ║");
            System.Console.WriteLine(LOW_PART);

            System.Console.WriteLine("- Events may move or destroy pawns.");
            System.Console.WriteLine("- If an affected cell is empty, the event");
            System.Console.WriteLine("  has no effect.");
            System.Console.WriteLine("- Events do not instantly validate a winning line.");
            System.Console.WriteLine("- Victory conditions are checked only after");
            System.Console.WriteLine("  the player's entire turn has been completed.\n");

            System.Console.WriteLine(HIGH_PART);
            System.Console.WriteLine("║       END OF THE GAME        ║");
            System.Console.WriteLine(LOW_PART);

            System.Console.WriteLine("- A player wins by aligning 4 pawns.");
            System.Console.WriteLine("- The winner receives one victory point.");
            System.Console.WriteLine("- If the board becomes completely full,");
            System.Console.WriteLine("  the match is considered a draw.");
            System.Console.WriteLine("- A special event is then triggered to continue");
            System.Console.WriteLine("  the game until a winner is determined.");
            System.Console.WriteLine("- The losing player's character plays a defeat");
            System.Console.WriteLine("  animation where the opponent neutralizes them.\n");

            System.Console.WriteLine("Press ENTER to continue...");
            System.Console.ReadLine();
        }

        private static void ReplayGame()
        {
            if (GameManager.Game == null) throw new ArgumentNullException(nameof(GameManager.Game));

            System.Console.Clear();

            if (GameManager.Game.Moves.Count == 0)
            {
                System.Console.WriteLine("No moves recorded.");
                return;
            }

            System.Console.WriteLine("=== Replay ===\n");
            for (int i = 0; i < GameManager.Game.Moves.Count; i++)
            {
                if(GameManager.Game.Moves[i] != null) System.Console.WriteLine($"Turn {i + 1}\t\tPlayer: {GameManager.Game.Moves[i].PlayerName}\tColumn: {GameManager.Game.Moves[i].YAxis + 1}");
            }
        }

        private static int ReadIntChoice(string message, int min, int max)
        {
            while (true)
            {
                System.Console.Write($"{message} ({min}-{max}): ");
                if (int.TryParse(System.Console.ReadLine(), out int input) && input >= min && input <= max)
                    return input;
                System.Console.WriteLine("Invalid entry.");
            }
        }

        private static string ReadString(string message)
        {
            System.Console.Write($"{message}: ");
            string? input = System.Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                input = Regexes.NonAlphaNumeric().Replace(input, " ");

                return string.Concat(input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(w => char.ToUpper(w[0], CultureInfo.InvariantCulture) + w.Substring(1).ToLower(CultureInfo.InvariantCulture)));
            }

            System.Console.WriteLine("Invalid entry.");
            return ReadString(message);
        }

        private static bool ReadBoolChoice(string message)
        {
            System.Console.Write($"{message} (y/n): ");
            string? input = System.Console.ReadLine()?.ToLower();

            if (input == "y" || input == "yes") return true;
            else if (input == "n" || input == "no") return false;

            System.Console.WriteLine("Invalid entry.");
            return ReadBoolChoice(message);
        }

        private static string ColorLabel(Color c) => c == Color.RED ? "Red" : "Yellow";
    }

    internal static partial class Regexes
    {
        [GeneratedRegex("[^a-zA-Z0-9]+", RegexOptions.None, matchTimeoutMilliseconds: 200)]
        public static partial Regex NonAlphaNumeric();
    }
}