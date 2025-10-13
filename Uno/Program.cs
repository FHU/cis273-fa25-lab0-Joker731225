namespace Uno;

public class Program
{
    public static void Main(string[] args)
    {
        Card card = new Card();
        card.Type = CardType.Wild;
        card.Color = Color.Wild;
        card.Number = null;

        Console.WriteLine(card);
    }
}
