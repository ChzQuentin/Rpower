using RPower.Lib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Manager
{
    public  class TiredEventManager : PlayerEventManager
    {
        static int? ColonneEnAttente  = null; 
        public override int  Execute (Grid g , int col)
        {
            if (ColonneEnAttente.HasValue)
            {
                int ColonneLiberer = ColonneEnAttente.Value;
                ColonneEnAttente = null;
                return ColonneLiberer;
            }
            ColonneEnAttente = col;
            return -1; 


        }
        
    }
}
