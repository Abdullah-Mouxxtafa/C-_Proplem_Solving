namespace insertElmentToArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            int[] FirstArray = new int[5] { 1, 2, 3, 4, 5 };
            Console.Write("Please enter the index where you want to insert: ");
            int index = Convert.ToInt32(Console.ReadLine());
            Array.Resize(ref FirstArray, FirstArray.Length + 1);
            foreach ()
            {

            }

        }
    }
}
