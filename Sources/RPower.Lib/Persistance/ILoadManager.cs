using RPower.Lib.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPower.Lib.Persistance
{
    public interface ILoadManager
    {
        Game? LoadGame(int slot);
       public  Game[]  ListGames();
       public GameHistory[] LoadHistory();
    }
}
