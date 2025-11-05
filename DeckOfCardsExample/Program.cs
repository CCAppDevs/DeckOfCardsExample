namespace DeckOfCardsExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // inheritance - families of classes
            // encapsulation - hide away inner workings from the public interface
            // polymorphism - we can treat all families the same, but only in certain ways
            // abstraction - we seperate the abstract interface from the
            //    inner workings (we treat the public buttons abstractly)

            Deck myDeck = new Deck();

            PlayingCard[] myHand = new PlayingCard[5];

            // draw five cards
            for (int i = 0; i < 2; i++)
            {
                myHand[i] = myDeck.DrawCard();
            }

            // print hand
            foreach (PlayingCard card in myHand)
            {
                if (card == null)
                {
                    break;
                }

                Console.WriteLine(card);
            }

            myDeck.CreateDeck();
        }
    }
}
