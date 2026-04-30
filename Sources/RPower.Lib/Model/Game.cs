using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Model
{
    public class Game
    {
        #region Proprietes

        private static readonly Random random = new Random();
        public int Id
        {
            get;
            private set;
        }
        public Grid Grid
        {
            get;
            private set;
        }
        public Player[] Players
        {
            get;
            private set;
        }

        #endregion

        #region Methodes

        public Game(Player p1, Player p2)
        {
            Id = random.Next();
            Grid = new Grid();
            Players = new Player[2];
            Players[0] = p1;
            Players[1] = p2;
        }

        #endregion
    }
}
