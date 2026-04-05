using CasinoGame;
using CasinoGames.Games.CardGames;
using CasinoGames.Games.Casino;

namespace CasinoGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.SetWindowSize(120, 40);
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Casino DoTheGame = new();
            DoTheGame.Login();
        }
    }
}