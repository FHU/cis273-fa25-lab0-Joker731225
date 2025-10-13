namespace Uno
{


  
    public class Player {
    public string Name { get; set; }
    public List<Card> Hand { get; set; } = new List<Card>();

    //TODO
    public bool HasPlayableCard(Card Card)
    {
        return true;

    }








    public Card GetFirstPlayableCard(Card card)
    {
        return null;
    }

    public Color MostCommonColor()
    {
        return Color.Red;
    }


    }
}