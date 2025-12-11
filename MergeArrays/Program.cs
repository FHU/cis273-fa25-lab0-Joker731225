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
            int[] result = new int[array1.Length + array2.Length];
            int i = 0, j = 0, k = 0;

            // Merge the two sorted arrays
            while (i < array1.Length && j < array2.Length)
            {
                if (array1[i] <= array2[j])
                {
                    result[k++] = array1[i++];
                }
                else
                {
                    result[k++] = array2[j++];
                }
            }

            // Copy remaining elements from array1
            while (i < array1.Length)
            {
                result[k++] = array1[i++];
            }

            // Copy remaining elements from array2
            while (j < array2.Length)
            {
                result[k++] = array2[j++];
            }

            return result;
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