using System;
using System.Collections.Generic;
using System.Text;
using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    internal interface IPlayerEventManager
    {
        public int Execute(Grid g, int clo); 
    }
}
