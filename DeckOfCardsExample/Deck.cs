using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeckOfCardsExample
{
    public class Deck
    {
        // things it knows
        public List<Card> Cards { get; set; }

        public Deck()
        {
            Cards = new List<Card>();

            for (int suit = 1; suit <= 4; suit++)
            {
                // for each suit
                for (int rank = 1; rank <= 13; rank++)
                {
                    // for each rank
                    Cards.Add(new Card(rank, suit));
                }
            }
        }

        // What does a deck do?

        // TODO: Draw a card
        // TODO: Shuffle the deck
    }
}
