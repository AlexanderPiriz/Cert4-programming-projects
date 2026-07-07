using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace House
{
    class Constructor
    {
        static void Main(string[] args)
        {
            House house1 = new House(20, 10);

            Console.WriteLine(house1.Door);
            Console.WriteLine(house1.Window);
        }
    }
}
