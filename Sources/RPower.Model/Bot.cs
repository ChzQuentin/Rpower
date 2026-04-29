using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Model
{
    public class Bot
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
    }
}
