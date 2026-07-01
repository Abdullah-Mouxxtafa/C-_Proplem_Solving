namespace Copy_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Hello, brother \n" +
                
                $"");

            int[] originalArray = new int[4] { 1, 2, 3, 4 };
            int[] CopyArray = copy(originalArray);
            foreach (int num in CopyArray)
            {
                Console.Write(num + " ");
            }

        }
        static int[] copy(int[]array)
        {
            int[] result = new int[array.Length];
            for(int i = 0; i < array.Length; i++)
            {
                result[i] = array[i];
            }
            return result;
        }
    }
}
