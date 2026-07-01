namespace Copy_Half_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Hello, brother \n" +

                $"");

            int[] originalArray = new int[9] { 1, 2, 3, 4,5,6,7,8,9 };
            int[] CopyHalfArray = copy(originalArray);
            foreach (int num in CopyHalfArray)
            {
                Console.Write(num + " ");
            }

        }
        static int[] copy(int[] array)
        {
            int[] result;
            if (array.Length % 2 == 0) {

               result = new int[array.Length / 2];
                for (int i = 0; i < (array.Length / 2); i++)
                {
                    result[i] = array[i];
                }
                return result; }
            else {
             result = new int[(array.Length / 2)+1] ;
                for (int i = 0; i < ((array.Length / 2)+1) ; i++)
                {
                    result[i] = array[i];
                }
            }
            return result;
        }
    }
}
