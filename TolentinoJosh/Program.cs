using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TolentinoJosh
{
    class Program
    {
        static void Main()
        {
            Console.Write("Enter a number: ");


            string input = Console.ReadLine();


            int number;

            if (int.TryParse(input, out number))
            {
                if (number % 2 == 0)
                {
                    Console.WriteLine("The number is Even.");
                }
                else
                {
                    Console.WriteLine("The number is Odd.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }
    }
}