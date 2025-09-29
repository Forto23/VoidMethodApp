using System;

namespace VoidMethodApp
{
    // This class contains a void method that takes two integers
    class MathOperations
    {
        public void DoMath(int a, int b)
        {
            int result = a + 10; // Example math operation on first integer
            Console.WriteLine($"Result of math operation on first integer: {result}");
            Console.WriteLine($"Second integer: {b}"); // Display second integer
        }
    }
}
