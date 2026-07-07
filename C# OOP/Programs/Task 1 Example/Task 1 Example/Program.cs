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
            Console.Write("Enter an integer value: ");
            int firstNum = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter an operator [Subtract - , Plus + , Multiply * , Division / ]: ");
            char chosenOperator = Convert.ToChar(Console.ReadLine());
            Console.Write("Enter another integer value: ");
            int secondNum = Convert.ToInt32(Console.ReadLine());
            switch (chosenOperator)
            {
                case '-':
                    int resultSub = firstNum - secondNum;
                    Console.WriteLine($"{firstNum} minus {secondNum} equals {resultSub}");
                    break;

                case '+':

                    int resultAdd = firstNum + secondNum;
                    Console.WriteLine($"{firstNum} plus {secondNum} equals {resultAdd}");
                    break;

                case '*':

                    int resultMultiply = firstNum * secondNum;
                    Console.WriteLine($"{firstNum} times {secondNum} equals {resultMultiply}");
                    break;

                case '/':
                    if (secondNum == 0)
                    {
                        Console.WriteLine("Second number cannot be '0'");
                    }
                    else
                    {
                        double resultDiv = firstNum / secondNum;
                        Console.WriteLine($"{firstNum} divided {secondNum} equals {resultDiv}");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid Operator Selected");
                    break;
            }
            Console.WriteLine();
            Console.Write("Do you want to exit? Type Y or N :");
            char exitChoice = Convert.ToChar(Console.ReadLine().ToUpper());
        }
    }
}