using CasinoGame.Games.Cards;
using CasinoGame.Games.Utils;
using CasinoGames.Games.Casino;
using CasinoGames.Games.Users;
using CasinoGames.Games.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace CasinoGames.Games.CardGames
{
    internal class BlackJack: CasinoGameBase
    {
        const byte StandartCountCards = 36;
        const byte DecksInShoe = 6;
        User? player;
        private Queue<Card> Deck { get; set;  }
       
        public DeckType DeckType { get; }
        public int CardsInDeck { get; }
        public int CardsInShoe { get; }
        public BlackJack() : this(StandartCountCards) {}
        public BlackJack(byte countCards)
        {
            if ((countCards != 36) && (countCards != 52)) countCards = StandartCountCards; 
            CardsInDeck = countCards;
            CardsInShoe = countCards * DecksInShoe;
            DeckType = Enum.IsDefined(typeof(DeckType), countCards) ? (DeckType) countCards: (DeckType) StandartCountCards;
            Deck = new Queue<Card>(CardsInShoe);
            Bet = StandartBet;
            FactoryMethod();
        }
        private void Shuffle()
        {
            Random rnd = new();
            var shuffledList = Deck.OrderBy(x => rnd.Next()).ToList();
            Deck = new Queue<Card>(shuffledList);
        }
        public void ShowDeck()
        {
            foreach (Card card in Deck) { card.Display(); }
        }
        public override void FactoryMethod()
        {
            List<Card> cards = [];
            for (int i = 0; i < DecksInShoe; i++)
            {
                foreach (Suit suit in Enum.GetValues<Suit>())
                {
                    foreach (Rank rank in Enum.GetValues<Rank>())
                    {
                        cards.Add(new Card(suit, rank));
                    }
                }
            }
            if (this.DeckType == DeckType.Russian) CardsUtils.ShorterDeck(ref cards);
            Deck = new Queue<Card>(cards);
        }
        public void placeThePlayerAtTheTable(User user)
        {
            this.player = user;
            /* Запись без лямбды
             * BJ.OnLose += OnLoseHandler;
             * private void OnLoseHandler(object? sender, EventArgs e)
             * {
             *  TextDecor.Error("You lost this round!");
             *  }
             */

            //TextDecor.Error($"{e.Reason}! You lost!"); 
            this.OnLose += (sender, e)  =>  {   this.player.StatsLose += 1; PlaySound.Lose(); };
            this.OnDraw += (sender, e)  =>  {   this.player.StatsDraw += 1; PlaySound.Draw(); };
            this.OnWin  += (sender, e)  =>  {   this.player.StatsWin  += 1; PlaySound.Win(); };
            this.OnPlayerBanrupt += (sender, e) => { PlaySound.Banrupt(); ShowPlayerBanruptMessage(); };
            this.OnBanrupt += (sender, e) => { PlaySound.Banrupt(); ShowBanruptMessage(e.AmountWin); };
        }
        public string WhoWon(List<Card> userCards, List<Card> casinoCards)
        {
            int addBet = Bet;
            bool isPlayerBJ = false;
            bool isCasinoBJ = false;

            
            if (CardsUtils.CountScores(casinoCards) == 21 && casinoCards.Count == 2) { isCasinoBJ = true; }
            if (CardsUtils.CountScores(userCards) == 21 && userCards.Count == 2) { isPlayerBJ = true; addBet = (int)(Bet * 1.5); }

            //////////////////////////////////
            ///////////////Draw///////////////
            //////////////////////////////////
            if (isPlayerBJ && isCasinoBJ || CardsUtils.CountScores(casinoCards) == CardsUtils.CountScores(userCards))
            {
                OnDrawInvoke();
                player.AccountBank += Bet;
                GameStatus = "Draw";
                return "draw";
            }

            //////////////////////////////////
            ////////////Casino Lose////////////
            //////////////////////////////////
            if (CardsUtils.CountScores(casinoCards) > 21)
            {
                OnWinInvoke();
                player.AccountBank += (Bet + addBet);
                GameStatus = CheckBanrupt(Bet + addBet);
                return "player";
            }

            //////////////////////////////////
            ////////////Casino Won////////////
            //////////////////////////////////


            if (CardsUtils.CountScores(casinoCards) > CardsUtils.CountScores(userCards))
            {
                OnLoseInvoke("Less");
                GameStatus = "Casino Won";
                if (player.AccountBank <= 0)
                {
                    OnPlayerBanruptInvoke();
                    GameStatus = "No money? Kicked!";
                }
                else if (player.AccountBank < Bet)
                {
                    GameStatus = "Lower the bet!";
                }

                return "casino";
            }
            if (CardsUtils.CountScores(casinoCards) == CardsUtils.CountScores(userCards) && isCasinoBJ)
            {
                OnLoseInvoke("Casino has Black Jack!");
                GameStatus = "Casino Won";
                if (player.AccountBank <= 0)
                {
                    OnPlayerBanruptInvoke();
                    GameStatus = "No money? Kicked!";
                }
                else if (player.AccountBank < Bet)
                {
                    GameStatus = "Lower the bet!";
                }
                return "casino";
            }


            //////////////////////////////////
            ////////////Player Won////////////
            //////////////////////////////////
            //CardsUtils.CountScores(casinoCards) < CardsUtils.CountScores(userCards)
            //CardsUtils.CountScores(casinoCards) == CardsUtils.CountScores(userCards) && isPlayerBJ)

            OnWinInvoke();
            player.AccountBank += (Bet + addBet);
            GameStatus = CheckBanrupt(Bet + addBet);
            return "player";

        }
        public override void PlayGame()
        {
            List<Card> playerCards = []; 
            List <Card> casinoCards = []; 

            bool exit = false;
            bool afterGame = false;
            bool casinoPlayMode = false;
            bool isStart = true;
            bool needShuffle = true;

            while (!exit)
            {

                if (needShuffle)
                {
                    FactoryMethod();
                    Shuffle();
                    needShuffle = false;
                }

                
                if (isStart)
                {
                    player.AccountBank -= Bet;
                    playerCards.Clear();
                    casinoCards.Clear();

                    for (int i = 0; i < 2; i++)
                    {
                        playerCards.Add(Deck.Dequeue());
                        casinoCards.Add(Deck.Dequeue());
                    }
                    if(Deck.Count <= CardsInShoe * 0.25) needShuffle = true; //Если в башмаке осталось менее 25% карт, надо его заменить
                    isStart = false;
                }

                PrintHead();
                //////////////////////////////////
                ////////////Casino Hand///////////
                //////////////////////////////////
                TextDecor.Caption("Casino Cards");
                if (casinoPlayMode)
                {
                   
                    CardsUtils.DisplayCardsOnHands(casinoCards);
                    while (CardsUtils.CountScores(casinoCards) < 17)
                    {
                        Thread.Sleep(500);
                        casinoCards.Add(Deck.Dequeue());
                        casinoCards.Last().Display();
                    }
                    TextDecor.LightValues($"Sum: <{CardsUtils.CountScores(casinoCards)}>\n");

                }
                else
                {
                    CardsUtils.DisplayCardsOnHands(casinoCards, true);
                    TextDecor.LightValues($"Sum: <??>\n");
                }
                TextDecor.Seporate();

                //////////////////////////////////
                ////////////Player Hand///////////
                //////////////////////////////////
                TextDecor.Caption($"Your Cards:");
                CardsUtils.DisplayCardsOnHands(playerCards);
                TextDecor.LightValues($"Sum: <{CardsUtils.CountScores(playerCards)}>\n");
                TextDecor.Seporate();


                //////////////////////////////////
                ////////////Let's Count///////////
                //////////////////////////////////
                ///

                if(afterGame)
                {
                    GameControls("after-game");
                }
                else if (CardsUtils.CountScores(playerCards) > 21)
                {
                    OnLoseInvoke("Overdoing!");
                    GameStatus = "Overdoing! Casino Won!";
                    if (player.AccountBank < Bet)
                    {
                        GameStatus = "Lower the bet!";
                    }

                    if (player.AccountBank <= 0)
                    {
                        GameStatus = "No money? Kicked!";
                    }
                    GameControls("after-game");
                    afterGame = true;
                }
                else if (CardsUtils.CountScores(casinoCards) >= 17 && casinoPlayMode)
                {
                    WhoWon(playerCards, casinoCards);
                    GameControls("after-game");
                    afterGame = true;
                    casinoPlayMode = false;
                }
                else
                {
                    GameControls("game-mode");
                }

                //////////////////////////////////
                ////////Player Interaction////////
                //////////////////////////////////
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                { 
                    case ConsoleKey.H: 
                        if (afterGame || casinoPlayMode) { Console.Beep(); break; }
                        playerCards.Add(Deck.Dequeue()); 
                        break;
                    case ConsoleKey.S:
                        if (afterGame || casinoPlayMode) { Console.Beep(); break; }
                        casinoPlayMode = true;
                        break;
                    case ConsoleKey.B:
                        if (!afterGame && GameStatus != "Casino Banrupt") { Console.Beep(); break; }
                        if (GameStatus == "Lower the bet!" || GameStatus ==  "No money? Kicked!") { Console.Beep(); break; }
                        isStart = true;
                        afterGame = false;
                        break;
                    case ConsoleKey.OemPlus:
                    case ConsoleKey.Add:
                        if (!afterGame) { Console.Beep(); break; }
                        if (Bet + BetStep > player.AccountBank) { Console.Beep(); break; }
                        Bet += BetStep;
                        break;
                    case ConsoleKey.OemMinus:
                    case ConsoleKey.Subtract:
                        if (!afterGame) { Console.Beep(); break; }
                        if (Bet >= BetStep*2) Bet -= BetStep;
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
                case "game-mode": 
                    TextDecor.LightControls("\nPress <[H]>it to get one more card or <[S]>tand. <[ESC]> to exit."); 
                    break;
                case "after-game":
                    TextDecor.LostMessage($"\n{GameStatus}");
                    if (GameStatus == "Casino Banrupt") TextDecor.LightControls("\nPress <[ESC]> to exit.");
                    else if (GameStatus == "No money? Kicked!") TextDecor.LightControls("\nPress <[ESC]> to exit.");
                    else 
                    { 
                        TextDecor.LightControls("\nPress <[B]>et to play again. <[ESC]> to exit.");
                        TextDecor.LightControls("\nPress <[+]> to up Bet. <[-]> to down.");
                    }
                    break;
            }
        }
        public void ScrRePrint()
        {
            Console.Clear(); 
            PrintHead();
        }
        public static byte GetPoints(Rank rank)
        {
            if (rank == Rank.Jack || rank == Rank.Queen || rank == Rank.King) return 10;
            if (rank == Rank.Ace) return 11;
            return (byte)rank;
        }
        public override void PrintHead()
        {
            Console.Clear();
            TextDecor.LightValues($"Game: BlackJack with bet <{Bet}>       Player: <{player.Name}> with <{player.AccountBank}>$\n");
            TextDecor.LightValues($"Statistic Win <{player.StatsWin}> | Draw <{player.StatsDraw}> | Lose <{player.StatsLose}>\n");
            TextDecor.Seporate();
            
        }

    }
}
