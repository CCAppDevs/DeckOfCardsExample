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

            CreateDeck();
        }

        // What does a deck do?

        public Card DrawCard()
        {
            Card drawnCard = Cards[0];

            Cards.RemoveAt(0);

            return drawnCard;
        }

        public void Shuffle()
        {
            // get a random number generator
            Random rand = new Random();

            Cards = Cards.OrderBy((c) => { return rand.Next(); }).ToList();
        }

        // reset the deck
        public void CreateDeck()
        {
            Cards.Clear();

            for (int suit = 1; suit <= 4; suit++)
            {
                // for each suit
                for (int rank = 1; rank <= 13; rank++)
                {
                    // for each rank
                    Cards.Add(new PlayingCard(rank, suit));
                }
            }
            Shuffle();
        }

        public void CreateMagicDeck()
        {
            Cards.Clear();

            Cards.Add(new MagicCard("Shivan Dragon", 5, 5));
            Cards.Add(new MagicCard("Shivan Dragon", 5, 5));
            Cards.Add(new MagicCard("Shivan Dragon", 5, 5));
            Cards.Add(new MagicCard("Shivan Dragon", 5, 5));
            Cards.Add(new MagicCard("Mountain", 0, 0));

            Shuffle();
        }

        public void CreateMixedPileOfCards()
        {
            Cards.Clear();

            Cards.Add(new PlayingCard(1, 4));
            Cards.Add(new MagicCard("Shivan Dragon", 5, 5));

            Cards.ElementAt(0).ToString();

            try
            {
                MagicCard test = Cards.ElementAt(0) as MagicCard;

                test.Attack();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Action Failed, not a magic card");
            }
            

            Shuffle();
        }
    }
}
