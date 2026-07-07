using System;

namespace Actvity 1 
    {
    class program
    {
    static void Main(string[] args)
    {
        //Ask the user for input
        Console.Write("Enter a number:");
        int number;

        //Validate input
        if (int.TryParse(Console.ReadLine(), out number))

            //Check if the number is between 100 and 200
            if (number > 100 & number < 200)

            {
                Console.WriteLine("True");
            }

            else
            {
                Console.WriteLine("False");

            }

        else
        {
            Console.WriteLine("Invalid Input");

        }
    }

}
