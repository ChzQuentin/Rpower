using System;
using System.Collections.Generic;
using System.Text;
using RPower.Lib.Model; 

namespace RPower.Lib.Manager
{
    public class PanicManager  : PlayerEventManager
    {
       public override int Execute(Grid g , int col)
        {
            int ColonneCentral = 3;
            if (col != ColonneCentral)
            {
                return col; 
            }
            for (int i = 0; i < Grid.COLS; i++)
            {
                if (i!=ColonneCentral && !g.IsColumnFull(i)){
                    return i;
                }
            }
            return col;
            
        }
    }
}
