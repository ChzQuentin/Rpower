using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Model
{
    public interface IPlayer
    {
        #region Proprietes

        string Name
        {
            get;
            set;
        }
        Color Color
        {
            get;
            set;
        }

        #endregion
    }
}
