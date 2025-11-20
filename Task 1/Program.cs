using System;

namespace Task_1
{
    class Student
    {
        public string name;
        public int age;
        public string address;

        public static string college = "Itahari International College";
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();
            s1.name = "Kritika";
            s1.age = 21;
            s1.address = "Birtamode";

            Student s2 = new Student();
            s2.name = "Nirjala";
            s2.age = 20;
            s2.address = "Itahari";

            Console.WriteLine("Student 1:");
            Console.WriteLine(s1.name);
            Console.WriteLine(s1.age);
            Console.WriteLine(s1.address);

            Console.WriteLine("\nStudent 2:");
            Console.WriteLine(s2.name);
            Console.WriteLine(s2.age);
            Console.WriteLine(s2.address);

            Console.WriteLine("\nCollege Name: " + Student.college);
        }
    }
}
