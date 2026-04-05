using System;
using System.Collections.Generic;
using System.Text;

namespace CasinoGames.Games.Utils
{
    static public class PlaySound
    {
        public static void Win()
        {
            Console.Beep(1000, 200);
            Console.Beep(1200, 200);
            Console.Beep(1500, 400);
        }
        public static void Lose()
        {
            Console.Beep(500, 300);
            Console.Beep(400, 300);
            Console.Beep(300, 500);
        }
        public static void Draw()
        {
            Console.Beep(800, 150);
            Console.Beep(600, 150);
            Console.Beep(800, 400);
        }
        public static void Banrupt()
        {
            Console.Beep(400, 300);
            Thread.Sleep(100);
            Console.Beep(350, 300);
            Thread.Sleep(100);
            Console.Beep(300, 400);
            Thread.Sleep(150);
            Console.Beep(250, 500);
            Thread.Sleep(200);
            Console.Beep(200, 600);
        }
        
    }
}
