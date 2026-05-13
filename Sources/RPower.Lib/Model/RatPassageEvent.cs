using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Model
{
    public class RatPassageEvent : EnvironmentalEvent
    {
        public override int Weight => 14;
        public static readonly Random Random = new Random();

        public override void Execute(Grid g)
        {
            int nbPionsAManger = Random.Next(1, 4);
            int mange = 0;
            int tentativesMax = 5; // Pour éviter une boucle infinie si la grille est presque vide
            int essais = 0;
            while (mange < nbPionsAManger && essais < tentativesMax)
            {
                int col = Random.Next(0, Grid.COLS);
                int row = Random.Next(0, Grid.ROWS);
                if (g.Get(col, row) != null)
                {
                    g.Set(col, row, null);
                    mange++;
                }
                essais++;
            }

        }

    }
}
