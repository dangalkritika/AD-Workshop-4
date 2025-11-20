using System;

namespace Task_2
{
    class Calculator
    {
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            calc.PrintWelcome();

            int result1 = calc.Add(10, 20);
            Console.WriteLine("Addition: " + result1);

            // calling method Multiply with both parameters
            int result2 = calc.Multiply(5, 3);
            Console.WriteLine("Multiplication 1: " + result2);

            // Calling method Multiply with optional parameter
            int result3 = calc.Multiply(7);
            Console.WriteLine("Multiplication 2: " + result3);
        }
    }
}
