using System.Text;

namespace String_Operations
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Please enter your string  ");
            //string output =Reverse(Console.ReadLine());
            //Console.WriteLine(output);
            ///+++++++++++++++++++++++++++++++++++++++++++++++++++++
            //string input = Console.ReadLine();

            //int vowels = NumberOfVowels(input);

            //Console.WriteLine("Number of vowels = " + vowels);

            //_________________________________________________________

            //Console.WriteLine("Please enter your string:");
            //string X_string = ReplaceCharacter(Console.ReadLine());
            //Console.WriteLine(X_string);
            //===========================================================
            //Console.WriteLine("Please enter your string:");
            //string input1 = Console.ReadLine();
            //Console.WriteLine("Please enter your string:");
            //string input2 = Console.ReadLine();
            //string merged_string = Merg2String(input1, input2);
            //Console.WriteLine(merged_string);

            ////////////////////////////////////////////////////////////
            //Console.WriteLine("Please enter your string:");
            //string input1 = Console.ReadLine();
            //string RemoveSpace = Remove_All_Spaces(input1);
            //Console.WriteLine(RemoveSpace);

            //========================================================
            //    Console.WriteLine("Please enter your string:");
            //    string input = Console.ReadLine();
            //    string result = TrimIndex(input);
            //    Console.WriteLine(result);
            //}

            //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++


            static string Reverse(string input)
            {
                StringBuilder stringBuilder = new StringBuilder();
                for (int i = input.Length - 1; i >= 0; i--)
                {
                    stringBuilder.Append(input[i]);
                }
                return stringBuilder.ToString();
            }

            static int NumberOfVowels(string input)
            {
                int count = 0;

                for (int i = 0; i < input.Length; i++)
                {

                    if (input[i] == 'a' || input[i] == 'A' ||
                     input[i] == 'e' || input[i] == 'E' ||
                     input[i] == 'i' || input[i] == 'I' ||
                     input[i] == 'o' || input[i] == 'O' ||
                     input[i] == 'u' || input[i] == 'U')
                    {
                        count++;
                    }
                }
                return count;

            }

            static string ReplaceCharacter(string input)
            {
                StringBuilder sb = new StringBuilder(input);
                for (int i = 0; i < sb.Length; i++)
                {
                    if (sb[i] == 's')
                    {
                        sb[i] = '$';
                    }
                }
                return sb.ToString();
            }

            static string Merg2String(string input1, string input2)
            {
                char[] MergedString = new char[input1.Length + input2.Length];
                for (int i = 0; i < input1.Length; i++)
                {
                    MergedString[i] = input1[i];
                }
                for (int i = 0; i < input2.Length; i++)
                {
                    MergedString[input1.Length + i] = input2[i];
                }
                // return Convert.ToChar (MergedString);
                return new string(MergedString);
            }

            static string Remove_All_Spaces(string input)

            {
                StringBuilder Ab = new StringBuilder();
                for (int i = 0; i < input.Length; i++)
                {
                    if (input[i] == ' ')
                    {
                        continue;

                    }
                    else
                    {
                        Ab.Append(input[i]);

                    }

                }
                return Ab.ToString();

            }

            static string TrimIndex(string input)
            {
                StringBuilder stringBuilder = new StringBuilder();

                int nStartIndex = 0;
                int nEndIndex = 0;
                for (int i = 0; i < input.Length; i++)
                {
                    if (input[i] != ' ')
                    {
                        nStartIndex = i;
                        break;
                    }
                }

                for (int i = input.Length - 1; i >= 0; i--)
                {
                    if (input[i] != ' ')
                    {
                        nEndIndex = i;
                        break;
                    }
                }
                for (int i = nStartIndex; i <= nEndIndex; i++)
                {
                    stringBuilder.Append(input[i]);
                }
                return stringBuilder.ToString();
            }

            static string[] Conver_Two_Words(string input)
            {
                int arrayLength = input.Length / 2;
                string[] words = new string[arrayLength];
                int count = 0;
                StringBuilder stringBuilder = new StringBuilder();

                //for (int i = 0; i < input.Length; i++)
                //{
                //    input = TrimIndex(input);
                //    if (input[i] != ' ')
                //    {

                //    }
                //}
                foreach(Char c in input)
                {
                    if (input[c] == ' ')
                       {
                        stringBuilder.Append(c);
                        count++;

                       }

                }
                return stringBuilder.();
            }
        }
    }
}