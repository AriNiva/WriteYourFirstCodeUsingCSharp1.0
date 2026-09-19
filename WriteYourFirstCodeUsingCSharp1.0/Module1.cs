
namespace WriteYourFirstCodeUsingCSharp1._0
{
    // Moduuliluokan metodit eivät ole static koska luokasta luodaan olio.
    // Module1 on olio jolla on toimintoja
    // Nämä toiminnot ovat instanssimetodeja
    // Ne voivat käyttää olion tilaa(vaikka sovelluksen moduuleissa ei ole tilaa - se on silti oikea rakenne)

    // Moduuliluokan sisäiset metodit ovat private, koska ne ovat luokan sisäistä toteutusta.
    // Ainoa julkinen metodi on Run(), joka toimii moduulin "julkisena API:na".
    // Private-metodit pitävät moduulin kapseloituna ja estävät sisäisen logiikan vuotamisen ulos.

    internal class Module1
    {
        public void Run()
        {
            PrintModule1Header();
            RunYourFirstCode();
            DisplayNewMessageUsingConsoleWrite();
            DisplayNewMessageUsingConsoleWriteLineAndConsoleWrite();
            Challenge1();
        }

        private void PrintModule1Header()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Module 1: Write your first C# code");
            Console.WriteLine("========================================");
            Console.WriteLine();
        }

        private void RunYourFirstCode()
        {
            Console.WriteLine("-- Run your first code --");
            Console.WriteLine();

            // Example
            Console.WriteLine("Hello World!");

            Console.WriteLine();
        }

        private void DisplayNewMessageUsingConsoleWrite()
        {
            Console.WriteLine("-- Display new message using Console.Write --");
            Console.WriteLine();

            // Example
            Console.Write("Congratulations!");
            Console.Write(" ");
            Console.Write("You wrote your first lines of code.\n");

            Console.WriteLine();
        }

        private void DisplayNewMessageUsingConsoleWriteLineAndConsoleWrite()
        {
            Console.WriteLine("-- Display new message using Console.WriteLine and Console.Write --");
            Console.WriteLine();

            // Example
            Console.WriteLine("Congratulations!");
            Console.Write("You wrote your first lines of code.\n");

            Console.WriteLine();
        }

        private void Challenge1()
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
    }
}
