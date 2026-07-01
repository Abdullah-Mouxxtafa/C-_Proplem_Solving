namespace Copy_from_start_and_end_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            int[] OriginalArray = new int[9] { 1, 2, 3, 4, 5,6,7,8,9 };
            int[] CopyArray = StartEndArray(OriginalArray,2);
            foreach(int num in CopyArray)
            {
                Console.Write(num + " ");
            }
            //static int[] copyArray(int[]array)
            // {
            //     int[] result = new int[4];
            //     result[0] = array[0];
            //     result[1] = array[1];
            //     result[2] = array[array.Length - 2];
            //     result[3] = array[array.Length - 1];
            //     return result;
            // }
            
        }
        static int[] StartEndArray(int[] array, int elements)
        {
            int[] result = new int[elements + elements];
            for (int i = 0; i < elements; i++)
            {
                result[i] = array[i];
            }
            int index = elements;
            for (int i = array.Length - elements; i < array.Length; i++)
            {
                result[index] = array[i];
                index++;
            }
            return result;
        }
    }
}
