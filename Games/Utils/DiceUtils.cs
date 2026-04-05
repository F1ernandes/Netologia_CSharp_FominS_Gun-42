using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
using CasinoGames.Games.Dices;

namespace CasinoGames.Games.Utils
{
    public static class DiceUtils
    {
        static public int CountHand(List<Die> dices)
        {
            int result = 0;
            foreach (Die dice in dices)
            {
                result += dice.Number;
            }
            return result;
        }
        static public void DisplayDiceOnHands(List<Die> dices)
        {
            foreach (Die dice in dices)
            {
                dice.Display();
            }
        }
        static public void DisplayOneDice(int Number)
        {
            switch (Number)
            {
                case 1:
                    Console.WriteLine("┌───────┐");
                    Console.WriteLine("│       │");
                    Console.WriteLine("│   ●   │");
                    Console.WriteLine("│       │");
                    Console.WriteLine("└───────┘");
                    break;
                case 2:
                    Console.WriteLine("┌───────┐");
                    Console.WriteLine("│ ●     │");
                    Console.WriteLine("│       │");
                    Console.WriteLine("│     ● │");
                    Console.WriteLine("└───────┘");
                    break;
                case 3:
                    Console.WriteLine("┌───────┐");
                    Console.WriteLine("│ ●     │");
                    Console.WriteLine("│   ●   │");
                    Console.WriteLine("│     ● │");
                    Console.WriteLine("└───────┘");
                    break;
                case 4:
                    Console.WriteLine("┌───────┐");
                    Console.WriteLine("│ ●   ● │");
                    Console.WriteLine("│       │");
                    Console.WriteLine("│ ●   ● │");
                    Console.WriteLine("└───────┘");
                    break;
                case 5:
                    Console.WriteLine("┌───────┐");
                    Console.WriteLine("│ ●   ● │");
                    Console.WriteLine("│   ●   │");
                    Console.WriteLine("│ ●   ● │");
                    Console.WriteLine("└───────┘");
                    break;
                case 6:
                    Console.WriteLine("┌───────┐");
                    Console.WriteLine("│ ●   ● │");
                    Console.WriteLine("│ ●   ● │");
                    Console.WriteLine("│ ●   ● │");
                    Console.WriteLine("└───────┘");
                    break;
                default:
                    Console.WriteLine("Be Later");
                    break;
            }
        }
    }
}
