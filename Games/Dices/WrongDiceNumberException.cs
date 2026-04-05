using System;
using System.Collections.Generic;
using System.Text;

namespace CasinoGames.Games.Dices
{
    public class WrongDiceNumberException(int wrongNumber, int minAllowed, int maxAllowed) : Exception($"Number {wrongNumber} is invalid. Allowed range: {minAllowed} to {maxAllowed}")
    {
    }

}
