
using RPowerApp.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace RPowerApp.Model
{
    public class Game
    {
        public Grid Grid { get; }
        private Player[] player;
        public Game(int x, int y, Player p1, Player p2)
        {

            Grid = new Grid(x, y);
            player = new Player[2];
            player[0] = p1;
            player[1] = p2;
        }
    }
}
