
namespace WriteYourFirstCodeUsingCSharp1._0
{
    // Moduuliluokan metodit eivät ole static koska luokasta luodaan olio.
    // Module4 on olio jolla on toimintoja
    // Nämä toiminnot ovat instanssimetodeja
    // Ne voivat käyttää olion tilaa(vaikka sovelluksen moduuleissa ei ole tilaa - se on silti oikea rakenne)

    // Moduuliluokan sisäiset metodit ovat private, koska ne ovat luokan sisäistä toteutusta.
    // Ainoa julkinen metodi on Run(), joka toimii moduulin "julkisena API:na".
    // Private-metodit pitävät moduulin kapseloituna ja estävät sisäisen logiikan vuotamisen ulos.

    internal class Module4
    {
        public void Run()
        {
            PrintModule4Header();
            AddTwoNumericValues();
            MixDataTypesToForceImplicitTypeConversions();
            MoreAdvancedCaseOfAddingNumbersAndConcatenatingStrings();
            AddParenthesesToClarifyYourIntentionToTheCompiler();
            PerformBasicMathOperations();
            PerformDivisionUsingLiteralDecimalData();
            CastResultsOfIntegerDivision();
            DetermineRemainderAfterIntegerDivision();
            ForLoop();
            CSharpOrderOfOperations();
            IncrementValue();
            IncrementAndDecrementValue();
            IncrementOperatorBeforeAndAfterTheValue();
            ConvertFahrenheitToCelsius();
        }

        private void PrintModule4Header()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Module 4: Perform basic operations on numbers in C#");
            Console.WriteLine("========================================");
            Console.WriteLine();
        }

        private void AddTwoNumericValues()
        {
            Console.WriteLine("-- Add two numeric values --");
            Console.WriteLine();

            // Example
            int firstNumber = 12;
            int secondNumber = 7;

            Console.WriteLine(firstNumber + secondNumber);

            Console.WriteLine();
        }

        private void MixDataTypesToForceImplicitTypeConversions()
        {
            Console.WriteLine("-- Mix data types to force implicit type conversions --");
            Console.WriteLine();

            // Example
            string firstName = "Bob";
            int widgetsSold = 7;
            Console.WriteLine(firstName + " sold " + widgetsSold + " widgets.");

            Console.WriteLine();
        }

        private void MoreAdvancedCaseOfAddingNumbersAndConcatenatingStrings()
        {
            Console.WriteLine("-- More advanced case of adding numbers and concatenating strings");
            Console.WriteLine();

            // Example
            string firstName = "Bob";
            int widgetsSold = 7;
            Console.WriteLine(firstName + " sold " + widgetsSold + 7 + " widgets.");

            Console.WriteLine();
        }

        private void AddParenthesesToClarifyYourIntentionToTheCompiler()
        {
            /*The parentheses symbol() becomes another overloaded operator. 
                In this case, the opening and closing parentheses form the order of operations operator, 
                just like you might use in a mathematical formula.
                You indicate that you want the inner - most parentheses resolved first resulting in the addition of int values widgetsSold and the value 7.
                Once that is resolved, then it will implicitly convert the result to a string so that it can be concatenated with the rest of the message.

                Note

                You should probably avoid performing both a calculation and concatenation in a single line of code.
                The point here is to help you understand how to view operators and operands the way the compiler does.*/

            Console.WriteLine("-- Add parentheses to clarify your intention to the compiler --");
            Console.WriteLine();

            // Example
            string firstName = "Bob";
            int widgetsSold = 7;
            Console.WriteLine(firstName + " sold " + (widgetsSold + 7) + " widgets.");

            Console.WriteLine();
        }

        private void PerformBasicMathOperations()
        {
            Console.WriteLine("-- Perform basic math operations --");
            Console.WriteLine();

            // Example
            int sum = 7 + 5;
            int difference = 7 - 5;
            int product = 7 * 5; // product = tulo.
            int quotient = 7 / 5; // quotient: jakolaskun tulos eli osamäärä.

            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("Difference: " + difference);
            Console.WriteLine("Product: " + product);
            Console.WriteLine("Quotient: " + quotient);

            Console.WriteLine();

            /*As you can see:

            + is the addition operator
            - is the subtraction operator
            * is the multiplication operator
            / is the division operator*/

            /*However, the resulting quotient of the division example may not be what you may have expected.
            The values after the decimal are truncated from the quotient since it is defined as an int, 
            and int cannot contain values after the decimal.*/

            //Ohjelmoinnissa “truncation” tarkoittaa aina sitä, että desimaalit pudotetaan pois ilman pyöristystä
        }

        private void PerformDivisionUsingLiteralDecimalData()
        {
            Console.WriteLine("-- Perform division using literal decimal data --");
            Console.WriteLine();

            // Example
            //To see division working properly, you need to use a data type that supports fractional digits after the decimal point like decimal.

            decimal decimalQuotient = 7.0m / 5;
            Console.WriteLine($"Decimal quotient: {decimalQuotient}");

            /*For this to work, the quotient(left of the assignment operator) 
            must be of type decimal and at least one of numbers being divided 
            must also be of type decimal(both numbers can also be a decimal type).*/

            //Here are two additional examples that work equally well:

            decimal decimalQuotient1 = 7 / 5.0m;
            decimal decimalQuotient2 = 7.0m / 5.0m;

            Console.WriteLine(decimalQuotient1);
            Console.WriteLine(decimalQuotient2);

            Console.WriteLine();
        }

        private void CastResultsOfIntegerDivision()
        {
            Console.WriteLine("-- Cast results of integer division --");
            Console.WriteLine();

            // Example
            //Ohjelmoinnissa “truncation” tarkoittaa aina sitä, että desimaalit pudotetaan pois ilman pyöristystä

            /*What if you are not working with literal values?
            In other words, what if you need to divide two variables of type int but do not want the result truncated? 
            In that case, you must perform a data type cast from int to decimal.
            Casting is one type of data conversion that instructs the compiler to temporarily treat a value as if it were a different data type.

            To cast int to decimal, you add the cast operator before the value.
            You use the name of the data type surrounded by parentheses in front of the value to cast it.
            In this case, you would add(decimal) before the variables first and second.*/

            int first = 7;
            int second = 5;
            decimal quotient = (decimal)first / (decimal)second;
            Console.WriteLine(quotient);

            Console.WriteLine();
        }

        private void DetermineRemainderAfterIntegerDivision()
        {
            Console.WriteLine("-- Determine remainder after integer division --");
            Console.WriteLine();

            // Example
            /*Modulus operattori % tarkoittaa:
                Jakojäännös, eli mitä jää yli, kun yksi luku jaetaan toisella.
                Eli:
                200 % 5 
                tarkoittaa:
                Kuinka monta kertaa 5 menee tasan 200:aan?
                Ja mitä jää yli?

                Laske 200 / 5 = 40
                Kerro takaisin: 40 * 5 = 200
                Vähennä alkuperäisestä: 200 - 200 = 0
                -> Jakojäännös on 0

                7 / 5 = 1 Eli 5 menee 7:ään yhden kerran
                1 * 5 = 5 
                7 - 5 = 2
                -> Jakojäännös on 2

            Tätä käytetään usein:
            tarkistamaan, onko luku jaollinen(esim. if (i % 2 == 0) → parillinen)
            tekemään jotain tietyin väliajoin silmukassa(esim.joka 100.kierros) */

            Console.WriteLine($"Modulus of 200 / 5 : {200 % 5}");
            Console.WriteLine($"Modulus of 7 / 5 : {7 % 5}");

            // Kun jakojäännös on 0, se tarkoittaa, että jaettava luku on jaollinen jakajalla.

            Console.WriteLine();
        }

        private void ForLoop()
        {
            Console.WriteLine("-- For-loop --");
            Console.WriteLine();

            // Example
            //For‑silmukka, joka käy läpi luvut 1–20 ja tulostaa ilmoituksen aina kun 5 tietuetta on käsitelty
            //% on modulus‑operaattori, joka antaa jakojäännöksen.
            //i % 5 == 0 tarkoittaa:
            //→ onko i jaollinen viidellä ilman jakojäännöstä?
            //Tämä on totta arvoilla: 5, 10, 15, 20.

            for (int i = 1; i <= 20; i++)
            {
                Console.WriteLine($"Käsitellään tietuetta {i}");

                if (i % 5 == 0)
                {
                    Console.WriteLine($"--> {i} tietuetta käsitelty!");
                }
            }

            Console.WriteLine();
        }

        private void CSharpOrderOfOperations()
        {
            Console.WriteLine("-- C# order of operations --");
            Console.WriteLine();

            // Example
            int value1 = 3 + 4 * 5; //Järjestys: 4 * 5 +3
            int value2 = (3 + 4) * 5; //3 + 4 = 7, 7 * 5 
            Console.WriteLine(value1);
            Console.WriteLine(value2);

            Console.WriteLine();
        }

        private void IncrementValue()
        {
            Console.WriteLine("-- Increment value --");
            Console.WriteLine();

            // Example
            int value1 = 0;     // value is now 0.
            Console.WriteLine(value1);
            value1 = value1 + 5; // value is now 5.
            Console.WriteLine(value1);
            value1 += 5;        // value is now 10.
            Console.WriteLine(value1);

            int value2 = 0;     // value is now 0.
            Console.WriteLine(value2);
            value2 = value2 + 1; // value is now 1.
            Console.WriteLine(value2);
            value2++;           // value is now 2.
            Console.WriteLine(value2);

            Console.WriteLine();
        }

        private void IncrementAndDecrementValue()
        {
            Console.WriteLine("-- Increment and decrement value --");
            Console.WriteLine();

            // Example
            int value = 1;

            value = value + 1;
            Console.WriteLine("First increment: " + value); // 2

            value += 1;
            Console.WriteLine("Second increment: " + value); // 3

            value++;
            Console.WriteLine("Third increment: " + value); // 4

            value = value - 1;
            Console.WriteLine("First decrement: " + value); // 3 

            value -= 1;
            Console.WriteLine("Second decrement: " + value); // 2

            value--;
            Console.WriteLine("Third decrement: " + value); // 1

            Console.WriteLine();
        }

        private void IncrementOperatorBeforeAndAfterTheValue()
        {
            Console.WriteLine("Increment operator before and after the value --");
            Console.WriteLine();

            // Example
            int value = 1;
            value++;
            Console.WriteLine("First: " + value); //2
            Console.WriteLine($"Second: {value++}"); // 2
            Console.WriteLine("Third: " + value); // 3
            Console.WriteLine("Fourth: " + (++value)); // 4

            Console.WriteLine();

            //Notice this line of code:
            //Console.WriteLine($"Second: {value++}");

            //There's two steps to this line:

            //1.Retrieve the current value of the variable value and use that in the string interpolation operation.
            //2.Increment the value.
            //The next line of code confirms that the value was, in fact, incremented:

            //Console.WriteLine("Third: " + value);

            // In contrast, consider the last line of code:
            // Console.WriteLine("Fourth: " + (++value));

            // Here, the order of operations is switched because the++ operator is placed before the operand value.

            // 1.Increment the value.
            // 2.Retrieve the new incremented value of the variable value and use that in the string operation.
        }

        private void ConvertFahrenheitToCelsius()
        {
            Console.WriteLine("-- Convert Fahrenheit to Celsius --");
            Console.WriteLine();

            // Example
            // Fahrenheit → Celsius -muunnoskaava:
            // C = (F - 32) × 5/9
            //
            // 1) Fahrenheit-asteikko alkaa 32 yksikköä Celsiusta korkeammalta → vähennetään 32
            // 2) Fahrenheit-asteikon asteet ovat pienempiä kuin Celsius-asteikon → kerrotaan murto-osalla 5/9
            //
            // Lasku vaiheittain:
            // 94 - 32 = 62
            // 62 × (5/9) ≈ 34.444...
            //
            // Lopuksi pyöristetään yhteen desimaaliin (F1), jotta tulos on siisti ja luettava.

            int fahrenheit = 94;
            decimal celsius = (fahrenheit - 32m) * (5m / 9m);
            Console.WriteLine($"The temperature is {celsius:F1} Celsius."); // F1 = formaattimerkki.

            Console.WriteLine();
        }
    }
}
