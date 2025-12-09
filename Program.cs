using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Grade calculator");
                Console.WriteLine("----------------");
                Console.WriteLine("A:  80 - 100");
                Console.WriteLine("B+: 75 - 79");
                Console.WriteLine("B:  70 - 74");
                Console.WriteLine("C+: 65 - 69");
                Console.WriteLine("C:  60 - 64");
                Console.WriteLine("D+: 55 - 59");
                Console.WriteLine("D:  50 - 54");
                Console.WriteLine("F:  0  - 49");
                Console.WriteLine();

                Console.Write("Enter score (or type 'exit' to quit): ");
                string input = Console.ReadLine();

                if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("END");
                    break;
                }

                if (!int.TryParse(input, out int score))
                {
                    Console.WriteLine("Invalid input. Please enter a whole number.");
                    Console.WriteLine();
                    continue;
                }

                if (score < 0 || score > 100)
                {
                    Console.WriteLine("Score must be between 0 and 100.");
                    Console.WriteLine();
                    continue;
                }

                if (score >= 80)
                    Console.WriteLine("Grade A");
                else if (score >= 75)
                    Console.WriteLine("Grade B+");
                else if (score >= 70)
                    Console.WriteLine("Grade B");
                else if (score >= 65)
                    Console.WriteLine("Grade C+");
                else if (score >= 60)
                    Console.WriteLine("Grade C");
                else if (score >= 55)
                    Console.WriteLine("Grade D+");
                else if (score >= 50)
                    Console.WriteLine("Grade D");
                else
                    Console.WriteLine("Grade F");

                Console.WriteLine();
                Console.Write("Press Enter to try again or type 'exit' to quit: ");
                string next = Console.ReadLine();
                if (string.Equals(next, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("END");
                    break;
                }

                Console.Clear();
            }
        
        }
    }
}
