namespace Fibonacci_serias
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Hello, in fibonacci serias Orograme\n" +
                $"please enter your start number  ");
           
            int UserStart;
           bool  isConverted = int.TryParse(Console.ReadLine(), out UserStart);
            if (!isConverted)
            {
                Console.WriteLine("please enter Valide number ");
                return;
            }
            Console.WriteLine("please enter your range ");
            int UserRange;

             isConverted = int.TryParse(Console.ReadLine(), out UserRange);
            if (!isConverted)
            {
                Console.WriteLine("please enter Valide number ");
                return;
            }
            int firstNumber = UserStart;
            int secondNumber = 1;
            int Result;
            for (int i = 2; i < UserRange; i++) {

                int result = firstNumber + secondNumber;
                Console.WriteLine(result );

                firstNumber = secondNumber;
                secondNumber = result;

            }

            
        }
    }
}
