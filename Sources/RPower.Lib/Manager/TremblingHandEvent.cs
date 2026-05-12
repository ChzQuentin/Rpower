using RPower.Lib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Manager
{
    public class TremblingHandEvent :PlayerEventManager
    {
        private static readonly System.Random _random = new System.Random();

        public override int Execute(Grid g, int col)
        {
            // Maintenant, _random existe et peut être utilisé ici
            int depart = _random.Next(0, Grid.COLS);

            for (int i = 0; i < Grid.COLS; i++)
            {
                int c = (depart + i) % Grid.COLS;

                // On vérifie si la colonne n'est pas pleine
                if (g.Get(c, Grid.ROWS - 1) == null)
                {
                    return c;
                }
            }
            return col;
        }
    }
}

