using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Model
{
    public class InstableFloorEvent : EnvironmentalEvent
    {
        public static readonly Random random = new Random();
        public override int Weight => 8;

        public override void Execute (Grid g)
        {
            int TargetCol = random.Next(0, Grid.COLS);
            for (int r = 0; r < Grid.ROWS - 1; r++)
            {
                g.Set(TargetCol, r, g.Get(TargetCol, r + 1));
            }
            g.Set(TargetCol, Grid.ROWS - 1, null);
        }
    }
}
