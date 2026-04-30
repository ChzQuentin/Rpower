using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Model
{
    public class Pawn
    {
        #region Proprietes

        public Color Color
        {
            get;
            set
            {
                if(value != Color.YELLOW && value != Color.RED)
                {
                    throw new ArgumentException("Color not valid");
                }
                field = value;
            }
        }

        #endregion

        #region Methodes

        public Pawn(Color c)
        {
            this.Color = c;
        }

        #endregion
    }
}
