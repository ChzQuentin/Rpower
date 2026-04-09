using Model;
using RPowerApp.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace RPowerApp.Models
{
    public class Grid
    {
    
        public const int COLS = 7;
        public const int ROWS = 6;

     
        private Pawn[,] pawns;

        public Grid(int COLS ,int  ROWS)
        {
            
            this.pawns = new Pawn[COLS, ROWS];
        }


        public Pawn? Get (int x, int y)
        {
          
            if (x >= 0 && x < COLS && y >= 0 && y < ROWS)
            {
                return pawns[x, y];
            }
            return null;
        }

       
        public void Set(int x, int y, Pawn p)
        {
            
            if (x >= 0 && x < COLS && y >= 0 && y < ROWS)
            {
                pawns[x, y] = p;
            }
        }

       
        public Pawn[,] Const()
        {
            return pawns;
        }
    }
}