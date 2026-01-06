using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentOperators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 15;
            x += 10;  // it means x = x + 10 
            Console.WriteLine("Add Assignment Operator: " + x);

            // initialize variable x again 
            x = 20;
            x -= 5; // it means x = x - 5 
            Console.WriteLine("Subtract Assignment Operator: " + x);

            // initialize variable x again 
            x = 15;
            x *= 5; // it means x = x * 5 
            Console.WriteLine("Multiply Assignment Operator: " + x);

            // initialize variable x again 
            x = 25;
            x /= 5; // it means x = x / 5 
            Console.WriteLine("Division Assignment Operator: " + x);

            // initialize variable x again 
            x = 25;
            x %= 5;  // it means x = x % 5 
            Console.WriteLine("Modulo Assignment Operator: " + x);

            Console.ReadLine();

        }
    }
}
