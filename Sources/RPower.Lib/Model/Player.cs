using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Model
{
    public class Player : IPlayer
    {
        #region Proprietes

        public string Name
        {
            get;
            set;
        }
        public Color Color
        {
            get;
            set
            {
                if (value != Color.YELLOW && value != Color.RED)
                {
                    throw new ArgumentException("Color not valid");
                }
                field = value;
            }
        }

        #endregion

        #region Methodes

        public Player(string n, Color c)
        {
            this.Name = n;
            this.Color = c;
        }

        #endregion
    }
}
