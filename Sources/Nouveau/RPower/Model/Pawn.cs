using System;
using System.Collections.Generic;
using System.Text;


namespace RPower.Model
{
    public class Pawn
    {
        public Colors Color { get; set; }

        public Pawn(Colors c)
        {
            this.Color = c;
        }
    }
}