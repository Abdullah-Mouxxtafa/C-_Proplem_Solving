namespace Remov_elementFromArray
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            Console.WriteLine("Hello, World!");
            int[] FirstArray = new int[5] {1,2,3,4,5 };
            Console.WriteLine("Please enter index you want to remove ");
            int index = Convert.ToInt32(Console.ReadLine());
            for(int i = 0;i < FirstArray.Length; i++){
                if(index-1 == i)
                {
                    FirstArray[i] = 0;
                }
            }
            foreach(int i in FirstArray)
            {
                Console.WriteLine(i);
            }
        }
    }
}
