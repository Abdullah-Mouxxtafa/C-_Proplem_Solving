namespace OrderSceindingArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            int[] DefaultArray = new int[5] { 5, 6, 3, 4, 2 };

            bool result = IsAscending(DefaultArray);

            if (result==true)
            {
                Console.WriteLine("true array");
            }
            else
            {
                Console.WriteLine("false array");
            }

        }
        //static void AscieningArray(int[] arr)
        //{
        //    int[] TemaparoryArray = new int[1];
        //    foreach (int i in arr)
        //    {

        //        if (arr[i]> arr[i + 1])
        //        {
        //            TemaparoryArray[0]= arr[i];
        //            arr[i] = arr[i + 1];
        //            arr[i + 1] = TemaparoryArray[0];

        //        }

        //    }
        //}
        static bool IsAscending(int[] arr)
        {
            if (arr.Length <= 1)
                return true;

            int temp=0;
            bool first = true;

            foreach (int item in arr)
            {
                if (first)
                {
                    temp = item; // أول عنصر
                    first = false;
                    continue;
                }

                if (item < temp)
                {
                    return false;
                }

                temp = item;
            }

            return true;
            if (true)
            {
                Console.WriteLine("true array ");
            }
            else
            {
                Console.WriteLine("false array ");
            }
        }

    }
}
