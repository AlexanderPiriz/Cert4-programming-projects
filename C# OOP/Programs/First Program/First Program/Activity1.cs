using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace First_Program
{
    class Activity1
    {
        static void Main()
        {
            //Get first letter
            Console.Write("Enter First Letter: ");
                string firstLetter = Console.ReadLine();

            //Get Second Letter 
            Console.Write("Enter Second Letter :");
                string secondLetter = Console.ReadLine();

            //Get Third Letter 
            Console.Write("Enter Third Letter :");
            string thirdLetter = Console.ReadLine();

            //Print Letters
            Console.Write(thirdLetter + " " + secondLetter + " " + firstLetter);

        }
    }
}
