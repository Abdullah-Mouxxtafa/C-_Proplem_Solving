namespace PrimeNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Hello, in prime number programe\n" +
                $"please enter the number  ");
            int number;
            bool isconverted = int.TryParse(Console.ReadLine(), out number);
            if (!isconverted)
            {
                Console.WriteLine("please enter valide number ");
                    return;
            }
            Isprim(number);
            static bool Isprim(int number)
            {

                if (number <= 1) return false;
                for (int i = 2; i*i < number; i++)
                {
                    if (number % i == 2) return false;
                }
                return true;
                }

            


        }
    }
}
