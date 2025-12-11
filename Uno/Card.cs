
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
            // Wild and WildDraw4 can play on anything
            if (card1.Type == CardType.Wild || card1.Type == CardType.WildDraw4)
                return true;

            // Anything can play on Wild or WildDraw4
            if (card2.Type == CardType.Wild || card2.Type == CardType.WildDraw4)
                return true;

            // If colors match
            if (card1.Color == card2.Color)
                return true;

            // If both are numbers and numbers match
            if (card1.Type == CardType.Number && card2.Type == CardType.Number && card1.Number == card2.Number)
                return true;

            // If types match (Skip, Reverse, Draw2)
            if (card1.Type == card2.Type && card1.Type != CardType.Number)
                return true;

            return false;
        }

        public override string ToString()
        {

            switch( Type )
            {
                case CardType.Number:
                    return $"{this.Color} {this.Number}";
                case CardType.Skip:
                    return $"{this.Color} {this.Type}";
                case CardType.Reverse:
                    return $"{this.Color} {this.Type}";
                case CardType.Draw2:
                    return $"{this.Color} {this.Type}";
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