using System;

namespace Task_5
{
    // Enum
    enum DayType
    {
        Weekday,
        Weekend
    }

    record Book(string title, string author, double price);

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the day: ");
            string day = Console.ReadLine();

            DayType type;

            if (day == "Friday" || day == "Saturday")
                type = DayType.Weekend;
            else
                type = DayType.Weekday;

            Console.WriteLine("It is: " + type);


            //creating an object for book and assigning the values
            Book b1 = new Book("C# Basics", "Sheldon Cooper", 500.00);
            Book b2 = b1 with { title = "Advanced C#", price = 799 };

            Console.WriteLine("\nBook 1:");
            Console.WriteLine(b1.title);
            Console.WriteLine(b1.author);
            Console.WriteLine(b1.price);

            var (title, author, price) = b2;

            Console.WriteLine("\nBook 2 (Deconstructed):");
            Console.WriteLine(title);
            Console.WriteLine(author);
            Console.WriteLine(price);
        }
    }
}
