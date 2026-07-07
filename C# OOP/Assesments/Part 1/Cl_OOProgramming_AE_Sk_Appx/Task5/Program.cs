using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    class Program
    {
        static void Main(string[] args)
        {
            //add logic here
            StringBuilder output = new StringBuilder();

            for (int i = 50; i >= 25; i--)
            {
                output.Append(i);

                if (i % 3 == 0 && i % 5 == 0)
                {
                    output.Append(" [3 & 5]");
                }
                else if (i % 3 == 0)
                {
                    output.Append(" [3]");
                }
                else if (i % 5 == 0)
                {
                    output.Append(" [5]");
                }

                output.AppendLine(); // New line for next number
            }

            Console.WriteLine(output.ToString()); // Ensures only one call to Console.W

        }
    }
}
