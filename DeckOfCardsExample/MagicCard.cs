using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeckOfCardsExample
{
    public class MagicCard : Card
    {
        public string Name { get; set; }
        public int Power { get; set; }
        public int Toughness { get; set; }

        public MagicCard(string name, int power, int toughness)
        {
            Name = name;
            Power = power;
            Toughness = toughness;
        }

        public void Attack()
        {
            // do attack stuff
        }

        public override string? ToString()
        {
            return $"{Name}: {Power}/{Toughness}";
        }
    }
}
