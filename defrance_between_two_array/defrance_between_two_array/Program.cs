namespace defrance_between_two_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            int[] SetA = new int[4]{1,2,3,4};
            int[] SetB = new int[4] { 3, 4,5,6 };
            defrance_between_two_array(SetA, SetB);
            defrance_between_two_array(SetB, SetA);


        }
        void MergeTwoArray(int[] Result, int[] SetB, int[] SetA)
        {
            Console.WriteLine("the union of two arrays ");
            defrance_between_two_array(SetA, SetB);
            defrance_between_two_array(SetB, SetA);



        }
        static void defrance_between_two_array(int[] SetA, int[] SetB)
        {
            int[] Result = new int[4];
            int index = 0;
            for (int i = 0; i < SetA.Length; i++)
            {
                bool found = false;
                for (int j = 0; j < SetB.Length; j++)
                {
                    if (SetA[i] == SetB[j])
                    {
                        found = true;
                        break;
                    }
                    

                }
                if (!found)
                {
                    Result[index] = SetA[i];
                    index++;
                }


            }
            Console.WriteLine($"defrance between two Array " );
            for (int i = 0; i < index; i++)
            {
                Console.Write(Result[i]+" ");
            }
        }
    }
}
