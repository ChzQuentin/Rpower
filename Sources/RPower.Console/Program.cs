using System;
using RPower.Model;

Player p1 = new Player("Humain", RPower.Model.Colors.RED);
Player p2 = new Player("Bot", RPower.Model.Colors.YELLOW);
Game monJeu = new Game(7, 6, p1, p2);
monJeu.Grid.Set(0, 0, new Pawn(RPower.Model.Colors.RED));

Console.WriteLine($"Player 1: {p1.Name}");
Console.WriteLine($"Player 2: {p2.Name}");
Console.WriteLine($"Pawn at (0,0): {monJeu?.Grid?.Get(0, 0)?.Color}");
