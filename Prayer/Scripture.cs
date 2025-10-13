namespace Prayer {

    public class Scripture
    {
        public string Book { get; set; } = "";
        public int Chapter { get; set; }
        public int StartVerse { get; set; }
        public int EndVerse { get; set; }

        public Scripture(){
            
        }

        public Scripture(string book , int chapter, int verse){
            Book = book;
            Chapter = chapter;
            StartVerse = verse;
            EndVerse = verse;
        }

        public Scripture(string book , int chapter, int startVerse, int endVerse){
            Book = book;
            Chapter = chapter;
            StartVerse = startVerse;
            EndVerse = endVerse;  
        }

        public override string ToString()
        {
            if (StartVerse == EndVerse){
                return $"{Book} {Chapter}:{StartVerse}";
            }
            
            return $"{Book} {Chapter}:{StartVerse}-{EndVerse}";
        }


    }

}