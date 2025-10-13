
namespace Uno
{

    public enum CardType{
        Number,
        Skip,
        Reverse,
        Draw2,
        Wild,
        WildDraw4
    }

    public enum Color{
        Red,
        Blue,
        Green,
        Yellow,
        Wild
    }
    public class Card
    {
        public CardType Type { get; set; }
        public Color Color { get; set; }
        public int? Number { get; set; }  // Nullable type

        public static bool PlaysOn(Card card1, Card card2)
        {
            return true;
        }

        public override string ToString()
        {

            switch( Type )
            {
                case CardType.Number:
                    return $"{this.Color} {this.Number}";
                case CardType.Skip:
//                    return $"{this.Color} {this.Type}";
                case CardType.Reverse:
//                    return $"{this.Color} {this.Type}";
                case CardType.Draw2:
//                    return $"{this.Color} {this.Type}";
                case CardType.Wild:
                    return $"Wild";
                case CardType.WildDraw4:
                    return $"{this.Type}";

                default:
                    return "INVALID CARD TYPE";
            }
        }

    }
        }