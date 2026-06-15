using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Enter first number (or type stop): ");
            string input1 = Console.ReadLine();

            if (input1.ToLower() == "stop")
                break;

            Console.Write("Enter second number: ");

            string input2 = Console.ReadLine();
            bool isNum1 = int.TryParse(input1, out int num1);

            bool isNum2 = int.TryParse(input2, out int num2);

            if (!isNum1 || !isNum2)
            {
                Console.WriteLine("One of your inputs is not a valid number. Please try again\n");
                continue;
            }

            int result = num1 * num2;

            Console.WriteLine("Result: " + result);
            
            if (result > 42)
                Console.WriteLine("The result is higher than 42.");
            else
                Console.WriteLine("The result is 42 or less.");

            Console.WriteLine();
        }

        Console.WriteLine("Program stopped.");
    }
}
