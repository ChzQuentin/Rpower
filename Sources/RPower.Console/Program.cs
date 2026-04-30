using System;
using RPower.Lib.Model;

Player p1 = new Player("Humain", Color.RED);
Player p2 = new Player("Bot", Color.YELLOW);
Game Game = new Game(p1, p2);
Game.Grid.Set(0, 0, new Pawn(Color.RED));

Console.WriteLine($"Player 1: {p1.Name}");
Console.WriteLine($"Player 2: {p2.Name}");
Console.WriteLine($"Pawn at (0,0): {Game.Grid.Get(0, 0)?.Color}");
