using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace CasinoGames.Games.Users
{
    public class User (string name)
    {
        public const int AccountBankForNewUser = 10000;
        public int AccountBank { set; get;}
        public int StatsWin { set; get; }
        public int StatsLose { set; get; }
        public int StatsDraw { set; get; }
        public string Name { set; get; } = name;
        public string? ProfileFileDest { set; get; }
    }
}
