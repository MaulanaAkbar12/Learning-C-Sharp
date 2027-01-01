double num1 = 0;
double num2 = 0;
double result = 0;

Console.WriteLine("---------------");
Console.WriteLine("Calculator");
Console.WriteLine("---------------");

Console.Write("Enter the first number: ");
num1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter the second number: ");
num2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Choose an operation:");
Console.WriteLine("\t+ : Add");
Console.WriteLine("\t- : Subtract");
Console.WriteLine("\t* : Multiply");
Console.WriteLine("\t/ : Divide");
Console.Write("Enter your choice: ");

switch (Console.ReadLine())
{
    case "+":
        result = num1 + num2;
        Console.WriteLine($"The Result of {num1} + {num2} is: {result}");
        break;
    case "-":
        result = num1 - num2;
        Console.WriteLine($"The Result of {num1} - {num2} is: {result}");
        break;
    case "*":
        result = num1 * num2;
        Console.WriteLine($"The Result of {num1} * {num2} is: {result}");
        break;
    case "/":
        result = num1 / num2;
        Console.WriteLine($"The Result of {num1} / {num2} is: {result}");
        break;
}

Console.ReadKey();