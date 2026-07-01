namespace Convert_binary_to_decimal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine(To_decimal("011100010101010"));
        }

        static double To_decimal(string binnary)
        {
            double decimal_Value = 0;
            int BaseBinnary = 0;

            for (int i = binnary.Length - 1; i >= 0; i--)
            {
                if (binnary[i] == '1')
                {
                    decimal_Value += Math.Pow(2, BaseBinnary);
                }

                BaseBinnary++;
            }

            return decimal_Value;
        }
    }
}
