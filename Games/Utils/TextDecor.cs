using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace CasinoGames.Games.Utils
{
    internal class TextDecor
    {
        /*Black, Blue, Cyan, DarkBlue, DarkCyan, DarkGray, DarkGreen, DarkMagenta, DarkRed, DarkYellow, Gray, Green, Magenta, Red, White, Yellow
         */
        public static void Caption(string text) => YellowWrite(text);
        public static void Error(string text) => RedWrite(text);
        public static void LostMessage(string text) => RedWrite(text);
        public static void QuestToUser(string text) => GreenWrite(text);
        public static void QuestToUserComment(string text) => LightText(text, ConsoleColor.DarkGreen, ConsoleColor.Green); 
        public static void Comment(string text) => GrayWrite(text);
        public static void Files(string text) => CyanWrite(text);
        public static void Seporate () => Caption("_____________________________________________________________________");

        public static void Tab() => Console.Write("\n\n\n");

        private static void RedWrite(string text) => CaptionWrite(text, ConsoleColor.Red);
        private static void WhiteWrite(string text) => CaptionWrite(text, ConsoleColor.White);
        private static void GreenWrite(string text) => CaptionWrite(text, ConsoleColor.Green);
        private static void DarkGreenWrite(string text) => CaptionWrite(text, ConsoleColor.DarkGreen);
        private static void YellowWrite(string text) => CaptionWrite(text, ConsoleColor.Yellow);
        private static void GrayWrite(string text) => CaptionWrite(text, ConsoleColor.Gray);
        private static void CyanWrite(string text) => CaptionWrite(text, ConsoleColor.Cyan);

        private static void CaptionWrite(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
        public static void LightControls(string message) => LightText(message, ConsoleColor.White, ConsoleColor.Green);
        public static void LightValues(string message) => LightText(message, ConsoleColor.Yellow, ConsoleColor.Green);
        public static void LightText(string message, ConsoleColor defaultColor, ConsoleColor lightColor)
        {
            Console.ForegroundColor = defaultColor;
            foreach (char c in message)
            {
                if (c == '<') Console.ForegroundColor = lightColor;
                else if (c == '>') Console.ForegroundColor = defaultColor;
                else Console.Write(c);
            }
            Console.ResetColor();
        }
    }
}
