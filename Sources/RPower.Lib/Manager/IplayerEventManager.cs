using System;
using System.Collections.Generic;
using System.Text;
using RPower.Lib.Model;

namespace RPower.Lib.Manager
{
    public abstract class  PlayerEventManager
    {
        public abstract int Execute(Grid g, int clo);
    }
}
