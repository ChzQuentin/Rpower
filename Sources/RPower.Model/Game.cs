using System;

namespace RPower.Model
{
    public class Game
    {
        public Grid Grid
        {
            get;
            set;
        }
        private Player[] Players
        {
            get;
            set;
        }

        public Game(Player p1, Player p2)
        {
            Grid = new Grid();
            Players = new Player[2];
            Players[0] = p1;
            Players[1] = p2;
        }
    }
}
