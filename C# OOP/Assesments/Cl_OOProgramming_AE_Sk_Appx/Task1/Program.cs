using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    class Program
    {
        static void Main(string[] args)
        {
            {
                //Get number from user
                Console.WriteLine("Please Enter a Number");
                string input1 = Console.ReadLine();

                //Get user to enter a opterator 
                Console.WriteLine("Enter an operator Subtract - , Plus + , Multiply * or Division /");
                string opteraton = Console.ReadLine();

                //Get user to enter a second value
                Console.WriteLine("Please Enter a Second Number");
                string input2 = Console.ReadLine();

                if (int.TryParse(input1, out int num1) && int.TryParse(input2, out int num2))
                {
                    int result = 0;
                    bool validOperation = true;

                    switch (operation)
                    {
                        case "Plus":
                            result = num1 + num2;
                            break;
                        case "Minus":
                            result = num1 - num2;
                            break;
                        case "Multiply":
                            result = num1 * num2;
                            break;
                        case "Division":
                            result = num1 / num2;
                            break;
                    }
                    if (validOperation)
                    {
                        Console.WriteLine($"Result: {result}");
                    }








                }

            }

        }
    }

}
    }
}
