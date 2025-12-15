using System;

namespace Catálogo_de_Problemas_Iterativos_a_Recursivos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PRACTICE: ITERATIVE TO RECURSIVE ===\n");

            // Problem 1: Sum of the first N numbers
            int n = 5;
            Console.WriteLine("Sum of the first " + n + " numbers:");
            Console.WriteLine("Recursive: " + RecursiveSum(n));
            Console.WriteLine();

            // Problem 2: Factorial
            Console.WriteLine("Factorial of " + n + ":");
            Console.WriteLine("Recursive: " + RecursiveFactorial(n));
            Console.WriteLine();

            // Problem 3: Power
            int baseNum = 2;
            int exponent = 4;
            Console.WriteLine("Power:");
            Console.WriteLine($"{baseNum}^{exponent} = {RecursivePower(baseNum, exponent)}");
            Console.WriteLine();

            // Problem 4: Array sum
            int[] array = { 1, 2, 3, 4, 5 };
            Console.WriteLine("Array sum:");
            Console.WriteLine("Recursive: " + RecursiveArraySum(array, 0));

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // PROBLEM 1: SUM OF THE FIRST N NUMBERS
        static int RecursiveSum(int n)
        {
            // BASE CASE
            if (n == 0)
                return 0;

            // RECURSIVE STEP
            return n + RecursiveSum(n - 1);
        }

        // PROBLEM 2: FACTORIAL
        static int RecursiveFactorial(int n)
        {
            // BASE CASE
            if (n == 0 || n == 1)
                return 1;

            // RECURSIVE STEP
            return n * RecursiveFactorial(n - 1);
        }

        // PROBLEM 3: POWER
        static int RecursivePower(int baseNum, int exp)
        {
            // BASE CASE
            if (exp == 0)
                return 1;

            // RECURSIVE STEP
            return baseNum * RecursivePower(baseNum, exp - 1);
        }

        // PROBLEM 4: ARRAY SUM
        static int RecursiveArraySum(int[] arr, int index)
        {
            // BASE CASE
            if (index == arr.Length)
                return 0;

            // RECURSIVE STEP
            return arr[index] + RecursiveArraySum(arr, index + 1);
        }
    }
}
