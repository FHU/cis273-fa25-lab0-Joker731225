namespace Prayer;

public class Program
{
    static void Main(string[] args)
    {
        Prayer prayer = new Prayer();
        prayer.Body = "In a world so wired and interconnected,\nour anxious hearts are pummeled by\nan endless barrage of troubling news.\nWe are daily aware of more grief, O Lord,\nthan we can rightly consider,\nof more suffering and scandal\nthan we can respond to, of more\nhostility, hatred, horror, and injustice\nthan we can engage with compassion.\nBut you, O Jesus, are not disquieted\nby such news of cruelty and terror and war.\nYou are neither anxious nor overwhelmed.\nYou carried the full weight of the suffering\nof a broken world when you hung upon\nthe cross, and you carry it still.\nWhen the cacophony of universal distress\nunsettles us, remind us that we are but small\nand finite creatures, never designed to carry\nthe vast abstractions of great burdens,\nfor our arms are too short and our strength\nis too small. Justice and mercy, healing and\nredemption, are your great labors.\nAnd yes, it is your good pleasure to accomplish\nsuch works through your people,\nbut you have never asked any one of us\nto undertake more than your grace\nwill enable us to fulfill.\nGuard us then from shutting down our empathy\nor walling off our hearts because of the glut of\nunactionable misery that floods our awareness.\nYou have many children in many places\naround this globe. Move each of our hearts\nto compassionately respond to those needs\nthat intersect our actual lives, that in all places\nyour body might be actively addressing\nthe pain and brokenness of this world,";
        prayer.Title = "A LITURGY FOR\nTHOSE FLOODED BY\nToo Much\nInformation";
        //prayer.scripture = "PSALM 29:3-4";
        prayer.Scripture.Book = "PSALM";
        prayer.Scripture.Chapter = 29;
        prayer.Scripture.StartVerse = 3;
        prayer.Scripture.EndVerse = 4;
        prayer.Author.FirstName = "Douglas";
        prayer.Author.LastName = "McKelvey";

        prayer.CreatedAt = new DateTime(2017, 1, 1);
        prayer.UpdatedAt = new DateTime(2017, 1, 1);

        
        prayer.Tags.Add( new Tag("tech") );
        prayer.Tags.Add(new Tag("worry"));
        prayer.Tags.Add(new Tag("empathy"));
        prayer.Tags.Add(new Tag("iphone"));


    }

}