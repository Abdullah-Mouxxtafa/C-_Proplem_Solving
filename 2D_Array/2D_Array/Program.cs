namespace _2D_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            static void Prent_Array()
            {
                Console.WriteLine("Hello in Array programe  ");
                Console.WriteLine("please enter the number of rows ");
                int rows = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("please enter the number of coloumns  ");
                int cols = Convert.ToInt32(Console.ReadLine());

                int[,] _2D_Array = new int[rows, cols];
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < rows; j++)
                    {
                        Console.WriteLine($"arr[{i},{j}]=");
                        _2D_Array[i, j] = Convert.ToInt32(Console.ReadLine());
                    }

                }
                Console.WriteLine("Array is ");

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < rows; j++)
                    {
                        Console.Write(_2D_Array[i, j] + "\t");

                    }
                    Console.WriteLine();
                }
            }



            Console.WriteLine("hello in find elment in 2d Array programe ");

            Console.WriteLine("Hello in Array programe  ");
            Console.WriteLine("please enter the number of rows ");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("please enter the number of coloumns  ");
            int cols = Convert.ToInt32(Console.ReadLine());

            int[,] _2D_Array = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.WriteLine($"arr[{i},{j}]=");
                    _2D_Array[i, j] = Convert.ToInt32(Console.ReadLine());
                }


            }
            void SearcheIn2DArray(){
            Console.WriteLine("please enter the element you want to searche");
            int elemnte = Convert.ToInt32(Console.ReadLine());
            // int[,] _2D_Array = new int[rows, cols];
            bool found = false;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (elemnte == _2D_Array[i, j])
                    {
                        Console.WriteLine($"The element is at [{i}, {j}]");
                        found = true;
                    }



                }


            }
            if (found == false)
            {
                Console.WriteLine("element is not found ");
            }

        }


        }


    }

    }



