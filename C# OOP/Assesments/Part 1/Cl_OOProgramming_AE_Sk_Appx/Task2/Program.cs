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
            roomSelect();

        }


        static void roomSelect()
        {
            Console.WriteLine("Room Types");
            string[] roomType = { "Single", "Double", "Luxury", "Penthouse" };
            decimal[] roomPrice = { 45.50m, 99.99m, 165.25m, 1095.50m };
            for (int i = 0; i < roomType.Length; i++)
            {
                Console.WriteLine(i + 1 + ". " + roomType[i] + " $" + roomPrice[i] + " per night");
            }
            Console.WriteLine();
            Console.Write("Please select a room type 1, 2, 3 or 4 :");
            string roomSelected = Console.ReadLine();
            if (roomSelected != "1" && roomSelected != "2" && roomSelected != "3" && roomSelected != "4")
            {
                Console.WriteLine("Invalid Choice! Try again");
                roomSelect();

            }
            else
            {
                int roomChoice = Convert.ToInt32(roomSelected);
                Console.Write("Please enter the number of nights :");
                //string nightSelected = Console.ReadLine();
                int nightNum = Convert.ToInt32(Console.ReadLine());
                switch (roomChoice)
                {
                    case 1:
                        {
                            double roomStay = 45.50 * nightNum;
                            string totalPrice = $"Thank you, the total cost for staying in the Single room for {nightNum} nights is ${roomStay}";
                            Console.WriteLine(totalPrice);
                            break;
                        }
                    case 2:
                        {
                            double roomStay = 99.99 * nightNum;
                            string totalPrice = $"Thank you, the total cost for staying in the Double room for {nightNum} nights is ${roomStay}";
                            Console.WriteLine(totalPrice);
                            break;
                        }
                    case 3:
                        {
                            double roomStay = 165.25 * nightNum;
                            string totalPrice = $"Thank you, the total cost for staying in the Luxury room for {nightNum} nights is ${roomStay}";
                            Console.WriteLine(totalPrice);
                            break;
                        }
                    case 4:
                        {
                            double roomStay = 1095.50 * nightNum;
                            string totalPrice = $"Thank you, the total cost for staying in the Penthouse room for {nightNum} nights is ${roomStay}";
                            Console.WriteLine(totalPrice);
                            break;
                        }
                }

            }
            Console.WriteLine();
            Console.Write("If you want to make another booking Type 'Y', else 'E' to exit :");
            char bookingChoice = Convert.ToChar(Console.ReadLine().ToUpper());

            if (bookingChoice == 'Y')
            {
                roomSelect();

            }
            else if (bookingChoice == 'E')
            {
                return;
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Invalid Choice");
                Console.WriteLine();
                roomSelect();
            }


        }
    }
}
}
