using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    class Program
    {
        static void Main(string[] args)
        {
            //add logic here
            string inputFile = "characters.txt";     // Source file
            string outputFile = "character-count.txt"; // Destination file

            if (!File.Exists(inputFile))
            {
                Console.WriteLine("Error: Input file not found.");
                return;
            }

            // Read the contents of the file
            string text = File.ReadAllText(inputFile);

            // Dictionary to store character counts
            Dictionary<char, int> characterCounts = new Dictionary<char, int>();

            // Iterate through the alphabet and count occurrences
            for (char c = 'A'; c <= 'Z'; c++)
            {
                int count = text.Count(ch => ch == c);
                characterCounts[c] = count;
            }

            // Write the results to the output file
            using (StreamWriter writer = new StreamWriter(outputFile))
            {
                foreach (var entry in characterCounts)
                {
                    writer.WriteLine($"{entry.Key}: {entry.Value}");
                }
            }

            Console.WriteLine("Character count successfully written to file.");


        }
    }
}
