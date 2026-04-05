using System;
using System.Collections.Generic;
using System.Text;
using CasinoGame.Games.Utils;

namespace CasinoGame.Games.Cards
{
    public readonly struct Card(Suit suit, Rank rank)
    {
        public readonly Suit Suit { get; } = suit;
        public readonly Rank Rank { get; } = rank;

        /*Readonly - гарантирует мне, что метод не изменяет значения полей*/
        public readonly void Display() => CardsUtils.DisplayAsCard(this.Rank, this.Suit);
        public readonly void Display(string isShirt) => CardsUtils.DisplayShirt();
    }
}
