using System.Security.Cryptography.X509Certificates;

namespace WriteYourFirstCodeUsingCSharp1._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Write your first code using C# (Get started with C#, Part 1");

            PrintModule1Header();
            RunYourFirstCode();
            DisplayNewMessageUsingConsoleWrite();
            DisplayNewMessageUsingConsoleWriteLineAndConsoleWrite();
            Challenge1();
            Console.WriteLine();

            PrintModule2Header();
        }


        public static void PrintModule1Header()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Module 1: Write your first C# code");
            Console.WriteLine("========================================");
            Console.WriteLine();
        }

        public static void RunYourFirstCode()
        {
            Console.WriteLine("-- Run your first code --");
            Console.WriteLine();

            // Example
            Console.WriteLine("Hello World!");

            Console.WriteLine();
        }

        public static void DisplayNewMessageUsingConsoleWrite() 
        {
            Console.WriteLine("-- Display new message using Console.Write --");
            Console.WriteLine();

            // Example
            Console.Write("Congratulations!");
            Console.Write(" ");
            Console.Write("You wrote your first lines of code.\n");

            Console.WriteLine();
        }

        public static void DisplayNewMessageUsingConsoleWriteLineAndConsoleWrite() 
        {
            Console.WriteLine("-- Display new message using Console.WriteLine and Console.Write --");
            Console.WriteLine();

            // Example
            Console.WriteLine("Congratulations!");
            Console.Write("You wrote your first lines of code.\n");

            Console.WriteLine();
        }

        public static void Challenge1() 
        {
            Console.WriteLine("-- Challenge 1 --");
            Console.WriteLine();

            // Challenge
            Console.WriteLine("This is the first line.");
            Console.Write("This is ");
            Console.Write("the second ");
            Console.Write("line.");

            Console.WriteLine();
        }

        public static void PrintModule2Header() 
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Module 2: Store and retrieve data using literal and variable values in C#");
            Console.WriteLine("========================================");
            Console.WriteLine();
        }


    }
}
