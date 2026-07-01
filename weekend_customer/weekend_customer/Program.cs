namespace weekend_customer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("welcome in weekend customer programe ");
            int NumberOfCustomers;
            Console.WriteLine("please enter number of customer ");
            bool isconverted = int.TryParse(Console.ReadLine(), out NumberOfCustomers);
            if (!isconverted||NumberOfCustomers==0)
            {
                Console.WriteLine("please enter valide input ");
                return;
            }
            double Result = NumberOfCustomers+ (NumberOfCustomers * .1);
            Console.WriteLine($"the End Week Customer Is:{ Result}");

        }
    }
}
