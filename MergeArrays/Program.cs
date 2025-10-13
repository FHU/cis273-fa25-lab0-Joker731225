using System.ComponentModel.DataAnnotations;

namespace MergeArrays
{

    public class Program
    {
        public static void Main(string[] args)
        {
            Card card = new Card();

        }

        public static int[] MergeSortedArrays(int[] array1, int[] array2)
        {
            // Check if both arrays are sorted
///            if (!IsSorted(array1) || !IsSorted(array2))
 //           {
                //do a complete sort
 //               int[] result new int[array1.Length + array2.Length];
 //               foreach (int i= 0; i < array1.Length; i++)
 //               {
 //                   result[i] = array1[i];
//                }
//
//                foreach (int i= 0; i < array2.Length; i++)
//                {
//                    result[array1.Length + i] = array2[i];
//                }

///              Array.Sort(result);
//            };
            return MergeSortedArrays(array1, array2);
        }

        private static bool IsSorted(int[] array)
        {
            return true;
        }
    }

    internal class Card
    {
        public Card()
        {
        }
    }
}