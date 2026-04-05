using System;
using System.Collections.Generic;
using System.Text;

namespace CasinoGames.Games.Casino.Service
{
    public class BanruptEventArgs(int amountWin) : EventArgs
    {
        public int AmountWin { get; set; } = amountWin;
    }
}
