using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    class Program
    {
        static void Main(string[] args)
        {
            char exitChoice;

            do
            {
                Console.WriteLine("Please Enter a Number");
                int firstNum = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter an operator: Subtract (-), Plus (+), Multiply (*), or Division (/)");
                char chosenOperator = Convert.ToChar(Console.ReadLine());

                Console.WriteLine("Please Enter a Second Number");
                int secondNum = Convert.ToInt32(Console.ReadLine());

                switch (chosenOperator)
                {
                    case '+':
                        int resultAdd = firstNum + secondNum;
                        Console.WriteLine($"{firstNum} plus {secondNum} equals {resultAdd}");
                        break;

                    case '-':
                        int resultSub = firstNum - secondNum;
                        Console.WriteLine($"{firstNum} minus {secondNum} equals {resultSub}");
                        break;

                    case '*':
                        int resultMultiply = firstNum * secondNum;
                        Console.WriteLine($"{firstNum} times {secondNum} equals {resultMultiply}");
                        break;

                    case '/':
                        if (secondNum == 0)
                        {
                            Console.WriteLine("Second number cannot be 0");
                        }
                        else
                        {
                            double resultDiv = (double)firstNum / secondNum;
                            Console.WriteLine($"{firstNum} divided by {secondNum} equals {resultDiv}");
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid Operator Selected");
                        break;
                }

                Console.WriteLine();
                Console.Write("Do you want to exit? Type Y or N: ");
                exitChoice = Convert.ToChar(Console.ReadLine().ToUpper());

                Console.WriteLine();

            } while (exitChoice != 'Y');
        }
    }
}