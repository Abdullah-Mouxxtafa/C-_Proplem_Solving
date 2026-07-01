namespace Merg2array2
{
    using System.Linq;
    internal class Program
    {
        static void Main(string[] args)
        {

            //Console.WriteLine("Hello, World!");

            int[] FirstArray = new int[] { 1, 2, 3, 4, 5, 6, 7 };
            int[] SecondArray = new int[] { 1, 2, 3, 4, 5, 6, 7 };
            int[] ThirdArray = Merg(FirstArray, SecondArray);
            foreach (int num in ThirdArray)
            {
                    Console.Write(num + " ");
                }
                //int[] ThirdArray = new int[FirstArray.Length + SecondArray.Length];
                // ThirdArray = FirstArray.Concat(SecondArray).ToArray();
                //foreach(int num in ThirdArray)
                //{
                //    Console.Write(num + " ");
                //}

            }
            static int[] Merg(int[] FirstArray, int[] SecondArray)
        {
            int[] ThirdArray = new int[FirstArray.Length + SecondArray.Length];
            for (int i = 0; i < FirstArray.Length; i++)
            {
                ThirdArray[i] = FirstArray[i];
            }
            int nCount = FirstArray.Length;
            for(int i = 0; i < SecondArray.Length; i++)
            {
                ThirdArray[nCount] = SecondArray[i];
                nCount++;
            }
            return ThirdArray;

        }
    }
}