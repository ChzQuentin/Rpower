using RPower.Lib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Persistance
{
    internal interface ILoadManager
    {
        Game? LoadGame(int slot);
        Game  ListeGames();
        GameHistory GetPlayerRanking();
        
        
    }
}
