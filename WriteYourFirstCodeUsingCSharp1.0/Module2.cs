
namespace WriteYourFirstCodeUsingCSharp1._0
{
    // Moduuliluokan metodit eivät ole static koska luokasta luodaan olio.
    // Module2 on olio jolla on toimintoja
    // Nämä toiminnot ovat instanssimetodeja
    // Ne voivat käyttää olion tilaa(vaikka sovelluksen moduuleissa ei ole tilaa - se on silti oikea rakenne)

    // Moduuliluokan sisäiset metodit ovat private, koska ne ovat luokan sisäistä toteutusta.
    // Ainoa julkinen metodi on Run(), joka toimii moduulin "julkisena API:na".
    // Private-metodit pitävät moduulin kapseloituna ja estävät sisäisen logiikan vuotamisen ulos.

    internal class Module2
    {
        public void Run()
        {
            PrintModule2Header();
            PrintFloatLiteral();
            PrintDoubleLiteral();
            PrintDecimalLiteral();
            PrintBoolLiterals();
            PrintVariableExamples();
            DeclareAndAssignVariableValue();
            ReUseAndReAssignVariable();
            InitializeVariable();
            PrintImplicitlyTypedVariables();
            Challenge2();
        }

        private void PrintModule2Header()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Module 2: Store and retrieve data using literal and variable values in C#");
            Console.WriteLine("========================================");
            Console.WriteLine();
        }

        private void PrintFloatLiteral()
        {
            /*To create a float literal, append the letter F after the number. 
                In this context, the F is called a literal suffix. 
                The literal suffix tells the compiler you wish to work with a value of float type. 
                You can use either a lower-case f or upper -case F as the literal suffix for a float.*/

            Console.WriteLine("-- Print float literals --");
            Console.WriteLine();

            // Example
            Console.WriteLine(0.25F);

            Console.WriteLine();
        }

        private void PrintDoubleLiteral()
        {
            /*To create a double literal, just enter a decimal number. 
                The compiler defaults to a double literal when a decimal number is entered without a literal suffix.*/

            Console.WriteLine("-- Print double literals --");
            Console.WriteLine();

            // Example
            Console.WriteLine(2.625);

            Console.WriteLine();
        }

        private void PrintDecimalLiteral()
        {
            /*To create a decimal literal, append the letter m after the number. 
                In this context, the m is called a literal suffix. 
                The literal suffix tells the compiler you wish to work with a value of decimal type. 
                You can use either a lower-case m or upper -case M as the literal suffix for a decimal.*/

            Console.WriteLine("-- Print decimal literals --");
            Console.WriteLine();

            // Example
            Console.WriteLine(12.39816m);

            Console.WriteLine();
        }

        private void PrintBoolLiterals()
        {
            /*The term bool is short for Boolean.In C#, they're officially referred to as "bool", but often developers use the term "Boolean"
                The bool literals represent the idea of truth and falsehood.
                You'll use bool values extensively when you start to add decision logic to your applications. 
                You'll evaluate expressions to see whether the expression is true or false.*/

            Console.WriteLine("-- Print bool literals --");
            Console.WriteLine();

            // Example
            Console.WriteLine(true);
            Console.WriteLine(false);

            Console.WriteLine();
        }

        private void PrintVariableExamples()
        {
            /*Variables are temporary values you store in the computer's memory.
                Before you can use a variable, you have to declare it.
                To declare a variable, you first select a data type for the kind of data you want to store, 
                and then give the variable a name that follows the rules.*/

            Console.WriteLine("-- Print variable examples --");
            Console.WriteLine();

            // Example
            string firstName = "Ari";
            char userOption = 'y';
            int gameScore = 5;
            decimal particlesPerMillion = 1.25m;
            bool processedCustomer = true;

            Console.WriteLine(firstName);
            Console.WriteLine(userOption);
            Console.WriteLine(gameScore);
            Console.WriteLine(particlesPerMillion);
            Console.WriteLine(processedCustomer);

            Console.WriteLine();
        }

        private void DeclareAndAssignVariableValue()
        {
            // Because variables are temporary storage containers for data, they're meant to be written to and read from.
            /*To declare a variable, you enter the data type you want to use followed by a name for the variable. 
            To assign a value to a variable, you use the assignment operator, which is a single equals character =.*/

            /*To retrieve a value from a variable, you just use the name of the variable. 
            This example will set a variable's value, then retrieve that value and display it in the console.*/

            /*Retrieving a value from a variable is also referred to as "getting the variable", or simply, a "get" operation.*/

            Console.WriteLine("-- Declare and assign variable value --");
            Console.WriteLine();

            // Example
            string firstName;
            firstName = "Bob";

            Console.WriteLine(firstName);

            Console.WriteLine();
        }

        private void ReUseAndReAssignVariable()
        {
            /*You can reuse and reassign the variable as many times as you want.This example illustrates that idea.*/

            Console.WriteLine("-- Reuse and reassign variable --");
            Console.WriteLine();

            // Example
            string firstname;
            firstname = "Bob";
            Console.WriteLine(firstname);
            firstname = "Liem";
            Console.WriteLine(firstname);
            firstname = "Isabella";
            Console.WriteLine(firstname);
            firstname = "Yasmin";
            Console.WriteLine(firstname);

            Console.WriteLine();
        }

        private void InitializeVariable()
        {
            /*You can perform both the declaration and setting the value of the variable in one line of code. 
                This technique is called initializing the variable.*/

            Console.WriteLine("-- Initialize variable --");
            Console.WriteLine();

            // Example
            string firstName = "Bob";
            Console.WriteLine(firstName);

            Console.WriteLine();
        }

        private void PrintImplicitlyTypedVariables()
        {
            /*Lyhyin ja selkein suomenkielinen vastine termille implicitly typed local variables on:
                epäsuorasti tyypitetyt paikalliset muuttujat

                Perustelu:
                Implicitly typed = epäsuorasti tyypitetty(tyyppi päätellään, ei kirjoiteta suoraan)
                Local variables = paikalliset muuttujat

                tyyppi päätellään alustusarvosta eikä sitä kirjoiteta erikseen

                var‑muuttujat (arkisempi, mutta selkeä)*/

            /*Because the variable message is immediately set to the string value "Hello World!", 
            the C# compiler understands the intent and treats every instance of message as an instance of type string.
            In fact, the message variable is typed to be a string and can never be changed.*/

            /*The var keyword tells the compiler to infer the data type of the variable based on the value it is initialized to.
                You'll likely see the var keyword as you read other people's code; however, you should use the data type when possible.*/

            Console.WriteLine("-- Print implicitly typed variables --");
            Console.WriteLine();

            // Example
            var message = "Hello World!";
            var number = 1;

            Console.WriteLine(message);
            Console.WriteLine(number);

            Console.WriteLine();
        }

        private void Challenge2()
        {
            Console.WriteLine("-- Challenge 2 --");
            Console.WriteLine();

            // Challenge
            string firstName = "Bob";
            int messages = 3;
            decimal temperature = 34.4m;

            Console.WriteLine($"Hello, {firstName}. You have {messages} messages in your inbox. The temperature is {temperature} celsius.");
        }
    }
}
