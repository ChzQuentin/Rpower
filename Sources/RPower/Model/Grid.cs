
using RPowerApp.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace RPowerApp.Model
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

        public bool IsGridFull()
        {
            for (int y = 0; y < 6; y++)
            {
                for (int x = 0; x < 7; x++)
                {
                    if (Get(x, y) == null)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
