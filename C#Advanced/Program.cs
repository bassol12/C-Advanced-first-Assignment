using System;

namespace C_Advanced
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Qyestion 1
            int[] num = { 5, 3, 2, 4, 6, 1, };

            OptimizedBubbleSort.swap(num);
            Console.WriteLine("After sorting: " + string.Join(", ", num));


            #endregion

            #region Question 2


            Range<int> intRange = new Range<int>(10, 20);

            Console.WriteLine("Min: " + intRange.Min);
            Console.WriteLine("Max: " + intRange.Max);

            Console.WriteLine("Is 15 in range? " + intRange.IsInRange(15));
            Console.WriteLine("Is 25 in range? " + intRange.IsInRange(25));

            Console.WriteLine("Length: " + intRange.Length());

            #endregion
        }
    }
}
