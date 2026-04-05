using System;
using System.Collections.Generic;
using System.Text;
using CasinoGames.Games.Users;
using CasinoGames.Games.Casino.Service;

namespace CasinoGames.Games.Casino
{
    public abstract class CasinoGameBase
    {
        public event EventHandler? OnWin;
        public event EventHandler<LoseEventArgs>? OnLose;
        public event EventHandler? OnDraw;

        protected virtual void OnWinInvoke()
        {
            OnWin?.Invoke(this, EventArgs.Empty);
        }
        protected virtual void OnLoseInvoke(string reason)
        {
            OnLose?.Invoke(this, new LoseEventArgs(reason));
        }
        protected virtual void OnDrawInvoke()
        {
            OnDraw?.Invoke(this, EventArgs.Empty);
        }
        public abstract void PlayGame();
        public abstract void FactoryMethod();
        public abstract void PrintHead();


    }
}
