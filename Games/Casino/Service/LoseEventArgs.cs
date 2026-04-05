using System;
using System.Collections.Generic;
using System.Text;

namespace CasinoGames.Games.Casino.Service
{
    public class LoseEventArgs(string reason) : EventArgs
    {
        public string Reason { get; set; } = reason;
    }
}
