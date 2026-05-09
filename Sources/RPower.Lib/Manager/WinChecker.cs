<<<<<<< HEAD
﻿using RPower.Lib.Model;
=======
﻿// WinChecker.cs
using RPower.Lib.Model;
>>>>>>> d1ea03488eab5824870d2f3c7d43487ae107ffc1

namespace RPower.Lib.Manager
{
    public class WinChecker : IWinChecker
    {
        public IPlayer? CheckWin(Grid g)
        {
            for (int x = 0; x < Grid.COLS; x++)
            {
                for (int y = 0; y < Grid.ROWS; y++)
                {
                    Pawn? p = g.Get(x, y);
                    if (p == null) continue;

                    // Horizontal
                    if (x + 3 < Grid.COLS &&
                        g.Get(x + 1, y)?.Color == p.Color && g.Get(x + 2, y)?.Color == p.Color && g.Get(x + 3, y)?.Color == p.Color)
                    {
                        Console.WriteLine($"Horizontal victory for {p.Color}");
                        return null;
                    }

                    // Vertical
                    if (y + 3 < Grid.ROWS &&
                        g.Get(x, y + 1)?.Color == p.Color && g.Get(x, y + 2)?.Color == p.Color && g.Get(x, y + 3)?.Color == p.Color)
                    {
                        Console.WriteLine($"Vertical victory for  {p.Color}");
                        return null;
                    }

                    // Diagonale bas-droite
                    if (x + 3 < Grid.COLS && y + 3 < Grid.ROWS && g.Get(x + 1, y + 1)?.Color == p.Color && g.Get(x + 2, y + 2)?.Color == p.Color && g.Get(x + 3, y + 3)?.Color == p.Color)
                    {
                        Console.WriteLine($"Bottom diagonal right victory for {p.Color}");
                        return null;
                    }

                    // Diagonale bas-gauche
                    if (x - 3 >= 0 && y + 3 < Grid.ROWS && g.Get(x - 1, y + 1)?.Color == p.Color && g.Get(x - 2, y + 2)?.Color == p.Color && g.Get(x - 3, y + 3)?.Color == p.Color)
                    {   
                        Console.WriteLine($"Bottom diagonal left victory for {p.Color}");
                        return null;
                    }
                }
            }

            Console.WriteLine("No winner detected");
            return null;
        }

        public bool IsGameFull(Grid g)
        {
            bool full = g.IsGridFull();
            Console.WriteLine(full ? "Grid is full :(" : "grid isn't full");
            return full;
        }
    }
}