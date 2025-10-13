namespace Vector
{
    public class Program
    {
        static void Main(string[] args)
        {

            Vector v1 = new Vector();
            v1.X = 4;
            v1.Y = 3;

            Vector v2 = new Vector();
            v2.X = 2;
            v2.Y = 5;

            Vector result = v1.Add(v2);

            Vector sum = Vector.Add(v1, v2);
            result = v1 + v2;   


            // Console.WriteLine( result.ToString() );
        }
    }

}