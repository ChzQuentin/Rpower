using System;


using System.Text;

namespace RPowerApp.Model
{
    public class Player 
    {
        public string Name { get; set; }
        public Colors Color { get; set; }
        public Player(string Name , Colors c)
        {
            this.Name = Name;
            this.Color = c;
            
        }
    }
}
