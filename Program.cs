using System;

class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Subtract(int a, int b)
    {
        return a - b;
    }

    public int Multiply(int a, int b)
    {
        return a * b;
    }

    public int Divide(int a, int b)
    {
        return a / b;
    }
}

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- Simple Calculator ---");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Multiply");
            Console.WriteLine("4. Divide");
            Console.WriteLine("5. Exit");

            Console.Write("Choose an option: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 5)
            {
                running = false;
                Console.WriteLine("Exiting...");
                break;
            }

            Console.Write("Enter first number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            int result = 0;

            switch (choice)
            {
                case 1:
                    result = calc.Add(num1, num2);
                    break;
                case 2:
                    result = calc.Subtract(num1, num2);
                    break;
                case 3:
                    result = calc.Multiply(num1, num2);
                    break;
                case 4:
                    result = calc.Divide(num1, num2);
                    break;
                default:
                    Console.WriteLine("Invalid choice");
                    continue;
            }

            Console.WriteLine("Result: " + result);
        }
    }
}
