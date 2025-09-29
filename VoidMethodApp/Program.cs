using System;

namespace VoidMethodApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Instantiate the MathOperations class
            MathOperations mathOps = new MathOperations();

            // Call the method normally
            mathOps.DoMath(5, 20);

            Console.WriteLine(); // Empty line

            // Call the method using named parameters
            mathOps.DoMath(a: 7, b: 30);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

