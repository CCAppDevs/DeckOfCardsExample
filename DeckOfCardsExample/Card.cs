using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeckOfCardsExample
{
    public class Card
    {
        public int Rank { get; private set; }
        public string Suit { get; private set; }

        public Card(int rank, string suit)
        {
            Rank = rank;
            Suit = suit;
        }

        public Card(int rank, int suitNum)
        {
            Rank = rank;

            Suit = "Spades";

            if (suitNum == 1)
            {
                Suit = "Hearts";
            }
            else if (suitNum == 2)
            {
                Suit = "Clubs";
            }
            else if (suitNum == 3)
            {
                Suit = "Diamonds";
            }
        }

        // actions
        // TODO: Print the card rank and suit as one method

        public string GetValue()
        {
            return $"{Rank} of {Suit}";
        }
    }
}
