using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    class Program
    {
        
        static void Main(string[] args)
        {
            //Paralele Arrays for Rooms and Prices 
            string[] roomNames = { "Single", "Double", "Luxury", "Penthouse" };
            double[] roomPrices = { 45.50, 99.00, 165.25, 1095.50 };

            // Display Available Rooms
            Console.WriteLine("Available Rooms:");
            for (int i = 0; i < roomNames.Length; i++)
            {
                Console.WriteLine($"{i = 1}.  {roomNames[i]} - $(roomPrices[i]:F2) per night");
            }
            //Ask user for room selection
            Console.Write("\nEnter the number corresponding to the room type (1-4):");
            int roomChoice = int.Parse(Console.ReadLine());

            // Ask user to number of nights
            Console.Write("Enter the number of nights you intend to stay:");
            int nights = int.Parse(Console.ReadLine());

            // Calcule and display total cost
            double totalCost = roomPrices[roomChoise] * nights;
            Console.WriteLine($"Thank you, the total cost for staying in the {roomNames[roomChoice]} room for {nights} night(s) is ${totalCost:F2}.");
        }
    }
}
}
