namespace BUY_ONE_GET_HALF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine($"WELCOME IN GET ONE GET HALF PROGRAME \n" +
            //                  $"the piece price is :32\n" +
            //                  $"please enter the Number of pieces\n");
            //double pieces;
            //int price = 32;
            //bool isconverted = double.TryParse(Console.ReadLine(), out pieces);
            //if (!isconverted)
            //{
            //    Console.WriteLine("please enter valide value ");
            //    return;
            //}
            ////######################################################
            //double bandel = price + (price / 2);
            //if (pieces % 2 == 0)
            //{
            //    double totale_price = bandel * pieces;
            //    Console.WriteLine($"the totaie price is: {totale_price}");
            //    return;
            //}
            //if (pieces % 2 == 1)
            //{
            //    double totale_price =(bandel * pieces)+price;
            //    Console.WriteLine($"the totaie price is: {totale_price}");
            //    return;
            //}

            double ShirtPrice = 32;
            Console.WriteLine($"WELCOME IN GET ONE GET HALF PROGRAME \n" +
                             $"the piece price is :32\n" +
                             $"please enter the Number of pieces\n");
            int NumberOfPurches ;
            bool isconverted = int.TryParse(Console.ReadLine(), out NumberOfPurches);
            if (!isconverted)
            {
                Console.WriteLine("please enter valide value ");
               return;
            }
            int itemsCount = 2;
            double bundelPrice = (ShirtPrice)+(ShirtPrice * 0.5);
            int nbundelCount = NumberOfPurches / itemsCount;
            if (NumberOfPurches % itemsCount == 0)
                Console.WriteLine(bundelPrice * nbundelCount);
            else
                Console.WriteLine((bundelPrice * nbundelCount)+ShirtPrice);

        }
    }
}
