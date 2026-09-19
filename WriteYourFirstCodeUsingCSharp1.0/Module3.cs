
namespace WriteYourFirstCodeUsingCSharp1._0
{
    // Moduuliluokan metodit eivät ole static koska luokasta luodaan olio.
    // Module3 on olio jolla on toimintoja
    // Nämä toiminnot ovat instanssimetodeja
    // Ne voivat käyttää olion tilaa(vaikka sovelluksen moduuleissa ei ole tilaa - se on silti oikea rakenne)

    // Moduuliluokan sisäiset metodit ovat private, koska ne ovat luokan sisäistä toteutusta.
    // Ainoa julkinen metodi on Run(), joka toimii moduulin "julkisena API:na".
    // Private-metodit pitävät moduulin kapseloituna ja estävät sisäisen logiikan vuotamisen ulos.

    internal class Module3
    {
        public void Run()
        {
            PrintModule3Header();
            CharacterEscapeSequences();
            FormatOutputUsingCharacterEscapeSequences();
            JapaneseInvoiceExample();
            VerbatimStringLiteral();
            UnicodeEscapeCharacters();
            ConcatenateLiteralStringAndVariable();
            ConcatenateMultipleVariablesAndLiteralStrings();
            AvoidIntermediateVariablesConcatenate();
            CombineStringsUsingStringInterpolation();
            UseStringInterpolationToCombineLiteralStringAndVariableValue();
            UseStringInterpolationWithMultipleVariablesAndLiteralStrings();
            AvoidIntermediateVariablesStringInterpolation();
            CombineVerbatimLiteralsAndStringInterpolation();
            Challenge3();
        }

        private void PrintModule3Header()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Module 3: Perform basic string formatting in C#.");
            Console.WriteLine("========================================");
            Console.WriteLine();
        }

        private void CharacterEscapeSequences()
        {
            Console.WriteLine("-- Character escape sequences --");
            Console.WriteLine();

            //Combine strings using character escape sequences

            // Example
            Console.WriteLine("Hello\nWorld!");
            Console.WriteLine("Hello\tWorld!");
            Console.WriteLine("Hello \"World!\"");
            Console.WriteLine("c:\\source\\repos");

            Console.WriteLine();
        }

        private void FormatOutputUsingCharacterEscapeSequences()
        {
            Console.WriteLine("-- Format output using charcter escape sequences --");
            Console.WriteLine();

            // Example
            Console.WriteLine("Generating invoices for customer \"Contoso Corp\" ... \n");
            Console.WriteLine("Invoice: 1021\t\tComplete!");
            Console.WriteLine("Invoice: 1022\t\tComplete!");
            Console.WriteLine("\nOutput Directory:\t");
            Console.WriteLine(@"c:\invoices");

            Console.WriteLine();
        }

        private void JapaneseInvoiceExample()
        {
            Console.WriteLine("-- Japanese invoice example --");
            Console.WriteLine();

            // Example
            // To generate Japanese invoices:
            // Nihon no seikyū-sho o seisei suru ni wa:
            Console.WriteLine("\n\n\u65e5\u672c\u306e\u8acb\u6c42\u66f8\u3092\u751f\u6210\u3059\u308b\u306b\u306f\uff1a\n\t");
            // User command to run an application
            Console.WriteLine(@"c:\invoices\app.exe -j");

            Console.WriteLine();
        }

        private void VerbatimStringLiteral()
        {
            Console.WriteLine("-- Verbatim string literal --");
            Console.WriteLine();

            //VERBATIM STRING LITERAL
            // Verbatim - merkkijono.

            /* A verbatim string literal will keep all whitespace and characters without the need to escape the backslash.
            To create a verbatim string, use the @ directive before the literal string. */

            // Example
            Console.WriteLine(@"    c:\source\repos
                (this is where your code goes)");

            Console.WriteLine();
        }

        private void UnicodeEscapeCharacters()
        {
            Console.WriteLine("-- Unicode escape characters --");
            Console.WriteLine();

            // Unicode escape characters

            // Example
            Console.WriteLine("\u3053\u3093\u306B\u3061\u306F World!");

            Console.WriteLine();
        }

        //Combine strings using string concatenation

        private void ConcatenateLiteralStringAndVariable()
        {
            Console.WriteLine("-- Concatenate literal string and variable --");
            Console.WriteLine();

            // Example
            string firstName = "Bob";
            string message = "Hello " + firstName;
            Console.WriteLine(message);

            Console.WriteLine();
        }

        private void ConcatenateMultipleVariablesAndLiteralStrings()
        {
            Console.WriteLine("-- Concatenate multiple variables and literal strings --");
            Console.WriteLine();

            // Example
            string firstName = "Bob";
            string greeting = "Hello";
            string message = greeting + " " + firstName + "!";
            Console.WriteLine(message);

            Console.WriteLine();
        }

        private void AvoidIntermediateVariablesConcatenate()
        {
            Console.WriteLine("-- Avoid intermediate variables concatenate");
            Console.WriteLine();

            //Avoiding intermediate variables.
            //In the previous steps, you used an extra variable to hold the new string that resulted from the concatenation operation.
            //Unless you have a good reason to do so,
            //you can(and should) avoid using intermediate variables by performing the concatenation operation as you need it.

            // Example
            string firstName = "Bob";
            string greeting = "Hello";
            Console.WriteLine(greeting + " " + firstName + "!");

            Console.WriteLine();
        }

        //Combine strings using string interpolation.

        private void CombineStringsUsingStringInterpolation()
        {
            Console.WriteLine("-- Combine strings using string interpolation --");
            Console.WriteLine();

            // Example
            string greeting = "Hello";
            string firstName = "Bob";
            string message = $"{greeting} {firstName}";

            Console.WriteLine(message);

            Console.WriteLine();
        }

        private void UseStringInterpolationToCombineLiteralStringAndVariableValue()
        {
            Console.WriteLine("-- Use string interpolation to combine literal string and variable value");
            Console.WriteLine();

            // Example
            string firstName = "Bob";
            string message = $"Hello {firstName}!";
            Console.WriteLine(message);

            Console.WriteLine();
        }

        private void UseStringInterpolationWithMultipleVariablesAndLiteralStrings()
        {
            Console.WriteLine("-- Use string interpolation with multiple variables and literal strings --");
            Console.WriteLine();

            // Example
            int version = 11;
            string updateText = "Update to Windows";
            string message = $"{updateText} {version}!";

            Console.WriteLine(message);

            Console.WriteLine();
        }

        private void AvoidIntermediateVariablesStringInterpolation()
        {
            Console.WriteLine("-- Avoid intermediate variables string interpolation --");
            Console.WriteLine();

            //Avoid intermediate variables
            //Just as you did in the previous exercise, you can eliminate the temporary variable to store the message.

            // Example
            int version = 11;
            string updateText = "Update to Windows";
            Console.WriteLine($"{updateText} {version}!");

            Console.WriteLine();
        }

        private void CombineVerbatimLiteralsAndStringInterpolation()
        {
            Console.WriteLine("-- Combine verbatim literals and string interpolation --");
            Console.WriteLine();

            /*Combine verbatim literals and string interpolation
                Suppose you need to use a verbatim literal in your template. 
                You can use both the verbatim literal prefix symbol @ and the string interpolation $ symbol together.*/

            /*In this example, the $ symbol allows you to reference the projectName variable inside the braces, 
                while the @ symbol allows you to use the unescaped \ character.*/

            // Example
            string projectName = "First-Project";
            Console.WriteLine($@"C:\Output\{projectName}\Data");

            Console.WriteLine();
        }

        private void Challenge3()
        {
            Console.WriteLine("-- Challenge 3 --");
            Console.WriteLine();

            // Challenge
            string projectName = "ACME";
            string englishLocation = $@"c:\Exercise\{projectName}\data.txt";
            Console.WriteLine($"View English output:\n\t{englishLocation}\n");

            string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";
            string russianLocation = $@"c:\Exercise\{projectName}\ru-RU\data.txt";
            Console.WriteLine($"{russianMessage}:\n\t{russianLocation}\n");
        }
    }
}
