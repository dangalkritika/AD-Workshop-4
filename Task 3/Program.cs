using System;

namespace Task_3
{
    class ParameterDemo
    {
        public void Increase(ref int number)
        {
            number = number + 10;
        }

        public void GetFullName(out string fullname)
        {
            fullname = "Kritika Dangal";
        }

        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int n in numbers)
            {
                sum += n;
            }
            return sum;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            ParameterDemo demo = new ParameterDemo();

            // calling method Increase(ref int number)
            int value = 20;
            demo.Increase(ref value);
            Console.WriteLine("After Increase: " + value);

            // calling method GetFullName(out string fullname)
            demo.GetFullName(out string fullname);
            Console.WriteLine("Full Name: " + fullname);

            // calling method SumAll(params int[] numbers)
            int sum = demo.SumAll(1, 2, 3, 4, 5);
            Console.WriteLine("Sum of all numbers: " + sum);
        }
    }
}
