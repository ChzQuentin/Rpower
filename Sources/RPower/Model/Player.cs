using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace RPowerApp.Model
{
    public class Player 
    {
        public string Name { get; set; }
        public Color Color { get; set; }
        public Player(string Name , Color c)
        {
            this.Name = Name;
            this.Color = c;
            
        }
    }
}
