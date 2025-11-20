using System;

namespace Task_4
{
    class Player
    {
        public string playerName;
        public int level;
        public int health;

        // creating a default constructor
        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        // creating a parameterized constructor
        public Player(string name, int lvl, int he)
        {
            playerName = name;
            level = lvl;
            health = he;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // creating object using default constructor
            Player p1 = new Player();

            // creating object using parameterized constructor
            Player p2 = new Player("abc", 5, 100);

            Console.WriteLine("\nPlayer 1 Details:");
            Console.WriteLine(p1.playerName);
            Console.WriteLine(p1.level);
            Console.WriteLine(p1.health);

            Console.WriteLine("\nPlayer 2 Details:");
            Console.WriteLine(p2.playerName);
            Console.WriteLine(p2.level);
            Console.WriteLine(p2.health);
        }
    }
}
