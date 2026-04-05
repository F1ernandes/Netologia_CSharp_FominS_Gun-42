using System;
using System.Collections.Generic;
using System.Text;

namespace CasinoGames.Games.Interfaces
{
    public interface ISaveLoadService<T>
    {
        void SaveData(T data, string identifier);
        T LoadData(string identifier);
    }
}
