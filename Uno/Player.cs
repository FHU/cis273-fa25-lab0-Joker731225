namespace Uno
{


  
    public class Player {
    public string Name { get; set; } = "";
    public List<Card> Hand { get; set; } = new List<Card>();

    //TODO
    public bool HasPlayableCard(Card card)
    {
        foreach (Card handCard in Hand)
        {
            if (Card.PlaysOn(handCard, card))
                return true;
        }
        return false;
    }








    public Card? GetFirstPlayableCard(Card card)
    {
        foreach (Card handCard in Hand)
        {
            if (Card.PlaysOn(handCard, card))
                return handCard;
        }
        return null;
    }

    public Color MostCommonColor()
    {
        return Color.Red;
    }


    }
}