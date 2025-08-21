using System;
using Calculator;

namespace MyCalculatorApp
{
    class Program
    {
        static void Main()
        {
            var calc = new Calculator2();

            Console.WriteLine("Simple Calculator in C#");
            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter operator (+, -, *, /): ");
            char op = Convert.ToChar(Console.Read());

            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            try
            {
                double result;

                if (op == '+')
                    result = calc.Add(num1, num2);
                else if (op == '-')
                    result = calc.Subtract(num1, num2);
                else if (op == '*')
                    result = calc.Multiply(num1, num2);
                else if (op == '/')
                    result = calc.Divide(num1, num2);
                else
                    throw new InvalidOperationException("Invalid operator.");

                Console.WriteLine($"Result: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}
