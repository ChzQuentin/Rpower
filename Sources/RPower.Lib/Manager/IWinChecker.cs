<<<<<<< HEAD
﻿using RPower.Lib.Model;
=======
﻿// IWinChecker.cs
using RPower.Lib.Model;
>>>>>>> d1ea03488eab5824870d2f3c7d43487ae107ffc1

namespace RPower.Lib.Manager
{
    public interface IWinChecker
    {
        IPlayer? CheckWin(Grid g);
        bool IsGameFull(Grid g);
    }
}