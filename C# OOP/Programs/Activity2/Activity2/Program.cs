using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity2
{
    internal class Program
    {
        static void Main()
        {
            //array to store numbers
            int[] number = new int[5];

            //ask the user to enter five numbers to average
            Console.WriteLine("Plese enter five numbers: ");

            //Loop to read numbers and to store them in an arry
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Number {i + 1}: ");
                number[i] = Convert.ToInt32(Console.ReadLine());
            }    

        }
    }
}
