using System;
using RPowerApp.Model;


Player p1 = new Player("Rayane", Colors.BLACK);
Player p2 = new Player("IA ", Colors.WHITE) ;
Game monJeu = new Game(7, 6, p1, p2);
monJeu.Grid.Set(0, 0, new Pawn(Colors.BLACK));
Console.WriteLine($"Joueur1 : {p1.Name}");
Console.WriteLine($"Joueur2 : {p2.Name}");
Console.WriteLine($"Pion en (0,0) : {monJeu.Grid.Get(0, 0).Color}");

Console.WriteLine("\nAppuie sur une touche pour fermer...");
Console.ReadKey();


