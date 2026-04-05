using CasinoGame.Games.Cards;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace CasinoGame.Games.Utils
{
    public static class CardsUtils
    {
        static public void DisplayAsCard(Rank rank, Suit suit)
        {

            string space = (rank == Rank.Ten) ? "" : " ";
            char S = (char)suit;
            string R = space + CardsUtils.GetDisplayRank(rank);
            switch (suit)
            {
                case Suit.Diamonds: Console.ForegroundColor = ConsoleColor.Red; break;
                case Suit.Hearts: Console.ForegroundColor = ConsoleColor.Red; break;
                default: Console.ForegroundColor = ConsoleColor.DarkBlue; break;
            }
            Console.WriteLine( "┌───┐");
            Console.WriteLine($"│  {S}│");
            Console.WriteLine($"│{R} │");
            Console.WriteLine($"│{S}  │");
            Console.WriteLine( "└───┘");
            Console.ResetColor();

        }
        static public void DisplayShirt()
        {
            Console.WriteLine("┌───┐");
            Console.WriteLine("│  ?│");
            Console.WriteLine("│ ? │");
            Console.WriteLine("│?  │");
            Console.WriteLine("└───┘");

        }
        static public string GetDisplayRank(Rank rank)
        {
            return rank switch
            {
                Rank.Two        => "2",
                Rank.Three      => "3",
                Rank.Four       => "4",
                Rank.Five       => "5",
                Rank.Six        => "6",
                Rank.Seven      => "7",
                Rank.Eight      => "8",
                Rank.Nine       => "9",
                Rank.Ten        => "10",
                Rank.Jack       => "J",
                Rank.Queen      => "Q",
                Rank.King       => "K",
                Rank.Ace        => "A",
                _ => throw new ArgumentOutOfRangeException(nameof(rank), rank, "Unknown rank")
            }; 
        }
       
        static public void Shuffle(ref List<Card> cards)
        {
            Random rnd = new();
            cards = [.. cards.OrderBy(x => rnd.Next())];
        }
        static public void ShorterDeck(ref List<Card> cards)
        {
            cards.RemoveAll(card => card.Rank == Rank.Two ||
                                    card.Rank == Rank.Three ||
                                    card.Rank == Rank.Four ||
                                    card.Rank == Rank.Five);
        }
        static public int CountScores(List<Card> cardsOnHands, bool hideFirst)
        {
            if (cardsOnHands.Count > 2) return CountScores(cardsOnHands);
            return 0;
        }

        static public int CountScores(List<Card> cardsOnHands)
        {
            int result = 0;
            int aceCount = 0;

            foreach (Card card in cardsOnHands)
            {
                if (card.Rank == Rank.Ace)
                {
                    aceCount++;
                    result += 11;
                }
                else if (card.Rank == Rank.Jack || card.Rank == Rank.Queen || card.Rank == Rank.King)
                {
                    result += 10;
                }
                else
                {
                    result += (int)card.Rank;
                }
            }

            while (result > 21 && aceCount > 0)
            {
                result -= 10; // превращаем туз из 11 в 1
                aceCount--;
            }

            return result;

        }
        static public void DisplayCardsOnHands(List<Card> cards)
        {
            foreach (Card card in cards)
            {
                card.Display();
            }
        }
        static public void DisplayCardsOnHands(List<Card> cards, bool hideFirst)
        {
            foreach (Card card in cards)
            {

                if (hideFirst) { card.Display("shirt"); hideFirst = false; }
                else { card.Display(); }

            }
        }


    }
}
