using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter your first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter your second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter your Operation (+, -, *, /): ");
        string ? operation = Console.ReadLine();

        
            double result = 0;
            switch (operation)
        {
            case "+":
                result = num1 + num2;
                Console.WriteLine($"Result: {result}");
                break;
            case "-":
                result = num1 - num2;
                Console.WriteLine($"Result: {result}");
                break;
            case "*":
                result = num1 * num2;
                Console.WriteLine($"Result: {result}");
                break;
            case "/":
                if (num2 != 0)
                {
                    result = num1 / num2;
                    Console.WriteLine($"Result: {result}");
                }
                else
                {
                    Console.WriteLine("You cannot divide a number by 0");
                }
                break;
            default:
                Console.WriteLine("Invalid Operation");
                break;
        }
    }
}