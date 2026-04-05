using CasinoGames.Games.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasinoGames.Games.Dices
{
    public struct Die
    {
        private readonly int _min;
        private readonly int _max;
        public int Number { get; }

        public Die(int min, int max)
        {
            if (min < 1 || min > int.MaxValue)
                throw new WrongDiceNumberException(min, 1, int.MaxValue);
            if (max < 1 || max > int.MaxValue)
                throw new WrongDiceNumberException(max, 1, int.MaxValue);
            if (min > max)
                throw new WrongDiceNumberException(min, min, max);

            _min = min;
            _max = max;
            Random rnd = new Random();
            Number = rnd.Next(_min, _max + 1);
        }
        public void Display() => DiceUtils.DisplayOneDice(Number);
    }
}
