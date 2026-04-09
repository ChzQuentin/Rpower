using System;
using System.Collections.Generic;
using System.Text;


namespace RPowerApp.Model
{
    public class Pawn
    {
       
        public colors Color { get; set; }

        public Pawn(colors c)
        {
            this.Color = c;
        }
    }
}