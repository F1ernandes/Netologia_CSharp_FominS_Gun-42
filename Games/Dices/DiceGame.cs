using CasinoGames.Games.Casino;
using CasinoGames.Games.Users;
using CasinoGames.Games.Utils;
using System;
using System.Collections.Generic;
using System.Text;
using CasinoGames.Games.Dices;

namespace CasinoGames.Games.Dice
{
    internal class DiceGame : CasinoGameBase
    {
        private List<Die> _dices;

        private int _diceCount;
        private int _minValue;
        private int _maxValue;

        const int StandartAmoundDice = 2;
        const int StandartMinValueofDice = 1;
        const int StandartMaxValueofDice = 1;
        User? player;
        public DiceGame() : this(StandartAmoundDice, StandartMinValueofDice, StandartMaxValueofDice) { } 
        public DiceGame(int diceCount, int minValue, int maxValue)
        {
            _diceCount = diceCount;
            _minValue = minValue;
            _maxValue = maxValue;   
            Bet = StandartBet;
        }
        public override void FactoryMethod()
        {
            _dices = new List<Die>();
            for (int i = 0; i < _diceCount; i++)
            {
                _dices.Add(new Die(_minValue, _maxValue));
            }
        }
        public void placeThePlayerAtTheTable(User user)
        {
            this.player = user;
            this.OnLose += (sender, e) => { this.player.StatsLose += 1; PlaySound.Lose(); };
            this.OnDraw += (sender, e) => { this.player.StatsDraw += 1; PlaySound.Draw(); };
            this.OnWin += (sender, e) => { this.player.StatsWin += 1; PlaySound.Win(); };
            this.OnPlayerBanrupt += (sender, e) => { PlaySound.Banrupt(); ShowPlayerBanruptMessage(); };
            this.OnBanrupt += (sender, e) => { PlaySound.Banrupt(); ShowBanruptMessage(e.AmountWin); };
        }

        public override void PlayGame()
        {
            bool exit = false;
            bool isStart = false;
            List<Die> playerDices = [];
            List<Die> casinoDices = [];

            while (!exit)
            {

  
                if (isStart)
                {
                    isStart = false;
                    player.AccountBank -= Bet;
                  
                    FactoryMethod();
                    playerDices = _dices;
                    FactoryMethod();
                    casinoDices = _dices;

                    GameStatus = "Game Mode";

                }


                /*****************Display on screen**********/
                PrintHead();
                if (GameStatus == "Game Mode")
                {
                    int playerScore = DiceUtils.CountHand(playerDices);
                    int casinoScore = DiceUtils.CountHand(casinoDices);
                    string playerStatus, casinoStatus;

                    if (playerScore == casinoScore)
                    {
                        playerStatus = casinoStatus = "Draw";
                        player.AccountBank += Bet;
                    }
                    else if (playerScore > casinoScore)
                    {
                        playerStatus = "Won!";
                        casinoStatus = "Lost";
                        player.AccountBank += Bet*3;
                    }
                    else
                    {
                        playerStatus = "Lost!";
                        casinoStatus = "Won";
                    }

                    TextDecor.LightValues($"\nYou <{playerStatus}>\n");
                    DiceUtils.DisplayDiceOnHands(playerDices);
                    TextDecor.LightValues($"Sum: <{playerScore}>\n");
                    TextDecor.Seporate();

                    TextDecor.LightValues($"\nCasino <{casinoStatus}>\n");
                    DiceUtils.DisplayDiceOnHands(casinoDices);
                    TextDecor.LightValues($"Sum: <{casinoScore}>\n");
                    TextDecor.Seporate();

                }
                GameControls("game-mode");
                /*****************Display on screen**********/


                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.B:
                        isStart = true;
                        break;
                    case ConsoleKey.OemPlus:
                    case ConsoleKey.Add:
                        GameStatus = "Change Bet";
                        if (Bet + BetStep > player.AccountBank) { Console.Beep(); break; }
                        Bet += BetStep;
                        break;
                    case ConsoleKey.OemMinus:
                    case ConsoleKey.Subtract:
                        GameStatus = "Change Bet";
                        if (Bet >= BetStep * 2) Bet -= BetStep;
                        else Console.Beep();
                        break;
                    case ConsoleKey.Escape: exit = true; break;
                    default: Console.Beep(); break;
                }


            }

        }
        public void GameControls(string mode)
        {
            switch (mode)
            {
                default: 
                    TextDecor.LightControls("\nPress <[B]>et to throw dices. <[ESC]> to exit.");
                    TextDecor.LightControls("\nPress <[+]> to up Bet. <[-]> to down.");
                    break;

            }
            
        }
        public override void PrintHead()
        {
            Console.Clear();
            TextDecor.LightValues($"Game: Dice with bet <{Bet}>       Player: <{player.Name}> with <{player.AccountBank}>$\n");
            TextDecor.LightValues($"Statistic Win <{player.StatsWin}> | Draw <{player.StatsDraw}> | Lose <{player.StatsLose}>\n");
            TextDecor.Seporate();

        }
    }
}
