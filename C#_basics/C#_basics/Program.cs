using System.Numerics;
using System.Runtime.CompilerServices;

namespace C__basics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /// this method to create creator name method
            #region Genral
            void printName()
            {
                Console.WriteLine("hello in print name project");
                Console.WriteLine("Hell, i am abdullah ");
                Console.WriteLine("Please enter your name ");
                string username = Convert.ToString(Console.ReadLine());
                printMessage(username);

            }
            // this method for print message
            void printMessage(string message)
            {
                Console.WriteLine("-------------------------");
                Console.WriteLine(message);
                Console.WriteLine("-------------------------");
            }
            // this method to  print_user_name
            void print_user_name()
            {
                Console.WriteLine("welcome in print user name ");
                Console.WriteLine("Please enter your name  ");
                string username = Convert.ToString(Console.ReadLine());
                printMessage(username);

            }
            // this method for welcome app
            void Welcome_app(string appname)
            {
                Console.Clear();
                Console.WriteLine("-------------------------");
                Console.WriteLine(appname);
                Console.WriteLine("-------------------------");
            }
            // this method to read Question 
            bool ReadQuestion(string question, out string choice)
            {
                while (true)
                {
                    Console.WriteLine(question);
                    Console.WriteLine("1- Yes");
                    Console.WriteLine("2- No");

                    choice = Console.ReadLine();

                    if (choice == "1" || choice == "2")
                        return true;

                    Console.WriteLine("Invalid choice");
                }
            }



            #endregion

            #region Apps
            // this method to reaad numbers 
            bool ReadNUMBER(out double num1, string fildname)
            {
                Console.WriteLine($"please enter {fildname}");
                bool isconverted = true;
                isconverted = double.TryParse(Console.ReadLine(), out num1);
                if (!isconverted)
                {
                    Console.WriteLine("please enter  valid number ");
                    num1 = 0;
                    return false;
                }
                return true;
            }
            // this method to sum two numbers 
            void Sum2numbers()
            {
                Welcome_app("welcome in sum 2 numeres programe ");
                double num1 = 0;
                if (!ReadNUMBER(out num1, "please enter the first number "))
                {
                    return;
                }
                double num2 = 0;
                if (!ReadNUMBER(out num2, "please enter the second  number "))
                {
                    return;
                }
                double sum = num1 + num2;
                printMessage("totale number is " + sum);
            }
            // Area of regtangel
            void caculatAreaOfRegtangel()
            {
                Welcome_app("welcome in calculate regtangel area ");
                double num1 = 0;
                if (!ReadNUMBER(out num1, "please enter the hight  "))
                {
                    return;
                }
                double num2 = 0;
                if (!ReadNUMBER(out num2, "please enter the second  width "))
                {
                    return;
                }
                double area = num1 * num2;
                printMessage("totale area is " + area);
            }
            // area of triangele
            void caculatAreaOftriangele()
            {
                Welcome_app("welcome in calculate traingel area ");
                double nbase = 0;
                if (!ReadNUMBER(out nbase, "please enter the base  "))
                {
                    return;
                }
                double hight = 0;
                if (!ReadNUMBER(out hight, "please enter the hight  width "))
                {
                    return;
                }
                double area = (nbase / 2) * hight;
                printMessage("totale area is " + area);
            }
            // this method to calc avarage three numbers
            void avarageThreeNumbers()
            {
                Welcome_app("welcome to calculata avrage app");
                double num1 = 0;
                if (!ReadNUMBER(out num1, "please enter numbwr 1"))
                {
                    return;
                }
                double num2 = 0;
                if (!ReadNUMBER(out num2, "please enter numbwr 2"))
                {
                    return;
                }
                double num3 = 0;
                if (!ReadNUMBER(out num3, "please enter numbwr 3"))
                {
                    return;
                }
                printMessage($"the avarage is " + ((num1 + num2 + num3) / 3));

            }

            string readString(string fildname)
            {
                return Console.ReadLine();
            }
            // this programe to merge text 
            void PrintFullName()
            {
                Welcome_app("welcome in merge text programe ");
                printMessage("please enter first name ");
                string firstname = readString("firstname");
                printMessage("please enter second name  ");
                string Secondname = readString("Secondname");
                printMessage("the merge name is " + firstname + "" + Secondname);
            }
            // this method to calc half number 
            void calculateHalfNumber()
            {
                Welcome_app("welcome to calculat half number app");

                double halfNumber;
                if (!ReadNUMBER(out halfNumber, "please inter first number"))
                {
                    return;
                }

                printMessage($"the half number is {halfNumber / 2}");
            }
            // this method to swap numbers 
            void swap2Numbers()
            {
                Welcome_app("welcome in swap 2 numeres programe ");
                double num1 = 0;
                if (!ReadNUMBER(out num1, "please enter the first number "))
                {
                    return;
                }
                double num2 = 0;
                if (!ReadNUMBER(out num2, "please enter the second  number "))
                {
                    return;
                }
                double num3 = num1;
                num1 = num2;
                num2 = num3;
                printMessage("the number1 is  " + num1);
                printMessage("the number2 is  " + num2);
            }
            // this method to pass or fail programe
            void FailOrpass()
            {
                Welcome_app("welcome to fail or pass programe");
                double degree;
                if (!ReadNUMBER(out degree, "please inter your degree"))
                {
                    return;
                }
                string Result = (degree >= 50) ? "passed" : "failed";
                printMessage(Result);
            }
            //this method to can Entr Coleg
            void canEntrColege()
            {
                Welcome_app("hello in can enter college programe ");
                double grade;
                if (!ReadNUMBER(out grade, "please enter your grade"))
                {
                    return;
                }
                if (grade < 0 || grade > 100)
                {
                    printMessage("Invalid grade");
                    return;
                }
                if (grade >= 90 & grade <= 100)
                {
                    printMessage("passed");
                    return;
                }
                else
                {

                    double result;
                    ReadNUMBER(out result, $"are you afford to pay for a private university?\n" +
                        $"1-yes\n" +
                        $"2-No\n" +
                        $"Please enter your choice as a Number .");
                    switch (result)
                    {
                        case 1:
                            printMessage("you are accept");
                            break;
                        case 2:
                            printMessage("you are rejected");
                            break;
                        default:
                            printMessage("Invalid choice");
                            break;
                    }

                }
            }
            // odd or even programe
            void oddOrEvenProgram()
            {
                Welcome_app("hello in odd or even programe ");
                double number;
                if (!ReadNUMBER(out number, "please enter your number"))
                {
                    return;
                }
                if (number % 2 == 0)
                    printMessage("the number is even");
                else
                    printMessage("the number is odd");


            }
            // centurt programe 
            void CenturyPrograme()
            {
                Welcome_app("hello in CenturyPrograme ");
                double Year;
                if (!ReadNUMBER(out Year, "please  Enter the year you want"))
                {
                    return;
                }
                int yearInt = (int)Year;

                if (yearInt % 100 == 0)
                    printMessage("the centruy is " + (yearInt / 100));
                else
                    printMessage("the centruy is " + ((yearInt / 100) + 1));


            }
            //greater 2 Number
            void Greater2Number()
            {
                Welcome_app("hello in greater Number Programe");
                double number1;
                ReadNUMBER(out number1, "please enter number 1");
                double number2;
                ReadNUMBER(out number2, "please enter number 2");
                string result = (number1 > number2) ? "number1 is greater" : "number2 is greater";
                printMessage(result);

            }
            //greater 3 Number
            void Greater3Number()
            {
                Welcome_app("Hello in Greatest of 3 Numbers Program");

                double number1, number2, number3;

                if (!ReadNUMBER(out number1, "Please enter number 1")) return;
                if (!ReadNUMBER(out number2, "Please enter number 2")) return;
                if (!ReadNUMBER(out number3, "Please enter number 3")) return;

                if (number1 >= number2 && number1 >= number3)
                    printMessage("Number1 is the greatest");
                else if (number2 >= number3)
                    printMessage("Number2 is the greatest");
                else
                    printMessage("Number3 is the greatest");

            }
            // salesManPrograme
            void SelManSalary()
            {
                Welcome_app("welcome in sales man Programe");
                double fixedSalary;
                if (!ReadNUMBER(out fixedSalary, "please enter your salary ")) 
                { 
            return;
                }
                double TotalSales;
                if (!ReadNUMBER(out TotalSales, "please enter your total sales "))
                {
                    return;
                }
                double commission = 0;

                if (TotalSales > 1000000)
                {
                    commission = TotalSales * 0.01; 
                }
                else if (TotalSales > 500000) 
                {
                    commission = TotalSales * 0.0075; 
                }
                else if (TotalSales > 100000) 
                {
                    commission = TotalSales * 0.005; 
                }
                else 
                {
                    printMessage("no commtion for your sales");
                    commission = 0;
                }

                double totalSalary = fixedSalary + commission;

                printMessage($"Fixed Salary: {fixedSalary}");
                printMessage($"Commission: {commission}");
                printMessage($"Total Salary: {totalSalary}");



            }
            // this programe to Print Sum From 1 to 99
            void PrintSumFrom1to99(){
                Welcome_app("Print Sum From 1 to 99");
                int i = 1;
                int sum = 0;
                while (i<=99)
                {
                  
                  
                    printMessage($"{sum} + {i} = { sum + i}");
                    sum += i;
                    i++;
                 
                    
                }
                printMessage($"Total = {sum}");

            }
            // this programe to Multiplication Sum From 1 to 99
            void PrintMultiplayFrom1to99()
            {
                Welcome_app("Print Multiplay From 1 to 99");
                int i = 1;
                BigInteger Multiplication = 1;
                while (i <= 99)
                {
                    printMessage($"{Multiplication} * {i} = {Multiplication * i}");
                    Multiplication *= i;
                    i++;


                }
                printMessage($"Total = {Multiplication}");

            }
            // this programe to Print Sum From N to 1
            void PrintSumFromNto1()
            {
                Welcome_app("Print Sum From N to 1");
                double number;
                if (!ReadNUMBER(out number, "please enter the number"))
                    return;
               
                double sum = 0;
                while (number>0)
                {


                    printMessage($"{sum} + {number} = {sum + number}");
                    sum += number;
                    number--;


                }
                printMessage($"Total = {sum}");

            }

            #endregion
            void mainProgram()
            {
                bool isWorking = true;
                while (isWorking)
                {
                    Welcome_app("welcome to Proplem solving app");
                    printMessage($"please enter your choice you need\n" +
                        $"1-print your name \n" +
                        $"2-print user name \n" +
                        $"3- sum2 numbers\n " +
                        $"4- avarage 3 numbers\n" +
                        $"5- area of regtangel\n" +
                        $"6- areaof traiangel\n" +
                        $"7-merge text programe\n" +
                        $"8- calculate halfnumber\n" +
                        $"9- swap 2 numbers\n" +
                        $"10-fail or pass programe\n" +
                        $"11- can enter college programe\n" +
                        $"12- oddOrEvenProgra\n" +
                        $"13- CenturyPrograme\n" +
                        $"14- greater 2 number programe \n" +
                        $"15- Greater3Number\n" +
                        $"16-SelManSalary\n" +
                        $"17- PrintSumFrom1to99 \n" +
                        $"18- PrintMultiplayFrom1to99\n" +
                        $"19-PrintSumFromNto1\n" +
                        $"0- Exit\n"
                       );
                    double userChoice = 0;
                    if (!ReadNUMBER(out userChoice, " enter your choice "))
                    {
                        return;
                    }
                    switch (userChoice)
                    {

                        case 1:
                            printName();
                            break;

                        case 2:
                            print_user_name();
                            break;
                        case 3:
                            Sum2numbers();
                            break;
                        case 4:
                            avarageThreeNumbers();
                            break;
                        case 5:
                            caculatAreaOfRegtangel();
                            break;
                        case 6:
                            caculatAreaOftriangele();
                            break;
                        case 7:
                            PrintFullName();
                            break;
                        case 8:
                            calculateHalfNumber();
                            break;
                        case 9:
                            swap2Numbers();
                            break;
                        case 10:
                            FailOrpass();
                            break;
                        case 11:
                            canEntrColege();
                            break;
                        case 12:
                            oddOrEvenProgram();
                            break;
                        case 13:
                            CenturyPrograme();
                            break;
                        case 14:
                            Greater2Number();
                            break;
                        case 15:
                            Greater3Number();
                            break;
                        case 16:
                            SelManSalary();
                            break;
                        case 17:
                            PrintSumFrom1to99();
                            break;
                        case 18:
                            PrintMultiplayFrom1to99();
                            break;
                        case 19:
                            PrintSumFromNto1();
                            break;
                        default:
                            printMessage("Invalid choice");
                            break;

                    }
                    string choice = string.Empty;
                    bool Isvalid = ReadQuestion("are you want to continue",out choice);
                    isWorking = (choice == "1");
                }
            }
            
            mainProgram();

        }
    }
}

