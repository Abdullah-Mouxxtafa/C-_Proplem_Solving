namespace RotatArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("Please enter your array:");

            int[] FirstArray = new int[5];

            for (int i = 0; i < FirstArray.Length; i++)
            {
                Console.Write($"Element {i}: ");
                FirstArray[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("please entre the postion you want to rotate ");
            int index = Convert.ToInt32(Console.ReadLine());
            int[] SecondtArray = new int[FirstArray.Length];
            int j = 0;
            for(int i= index; i < FirstArray.Length;  i++)
            {
                
                SecondtArray[j] = FirstArray[i];
                j++;
            }
            for (int i = 0; i < index; i++)
            {

                SecondtArray[j] = FirstArray[i];
                j++;
            }
            Console.WriteLine("_______________");
            for (int i = 0; i < SecondtArray.Length; i++)
            {
               
                Console.WriteLine(SecondtArray[i]);
            }
        }
    }
}
