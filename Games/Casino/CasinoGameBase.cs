using System;
using System.Collections.Generic;
using System.Text;
using CasinoGames.Games.Users;
using CasinoGames.Games.Casino.Service;
using CasinoGames.Games.Utils;

namespace CasinoGames.Games.Casino
{
    public abstract class CasinoGameBase
    {
        public const int MaxWinAmount = 10000;
        public string GameStatus { get; set; }
        public const byte StandartBet = 100;
        public const byte BetStep = 100;
        public virtual int Bet { get; set; }
        public event EventHandler? OnWin;
        public event EventHandler<LoseEventArgs>? OnLose;
        public event EventHandler? OnDraw;
        public event EventHandler<BanruptEventArgs>? OnBanrupt;
        public event EventHandler? OnPlayerBanrupt;

        protected virtual void OnWinInvoke() => OnWin?.Invoke(this, EventArgs.Empty);
        protected virtual void OnLoseInvoke(string reason) => OnLose?.Invoke(this, new LoseEventArgs(reason));
        protected virtual void OnBanruptInvoke(int amountWin) => OnBanrupt?.Invoke(this, new BanruptEventArgs(amountWin));
        protected virtual void OnDrawInvoke() => OnDraw?.Invoke(this, EventArgs.Empty);
        protected virtual void OnPlayerBanruptInvoke() => OnPlayerBanrupt?.Invoke(this, EventArgs.Empty);

        public abstract void PlayGame();
        public abstract void FactoryMethod();
        public abstract void PrintHead();

        public virtual string CheckBanrupt(int theAmountOfWinnings)
        {
            if (theAmountOfWinnings >= MaxWinAmount) { OnBanruptInvoke(theAmountOfWinnings); return "Casino Banrupt"; }
            return "Player Won";
        }
        public virtual void ShowBanruptMessage(int amountWin)
        {
            Console.Clear();
            TextDecor.Caption("You've ruined the casino. A new one will be built in its place");
            TextDecor.LightValues($"You have won <${amountWin}> once");
        }
        public virtual void ShowPlayerBanruptMessage()
        {
            Console.Clear();
            TextDecor.Caption("No money? Kicked!”");
            
        }

    }
}
