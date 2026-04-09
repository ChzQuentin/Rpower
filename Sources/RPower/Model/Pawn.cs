using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;


namespace RPowerApp.Model
{
    public class Pawn
    {
       
        public Color Color { get; set; }

        public Pawn(Color c)
        {
            this.Color = c;
        }
    }
}