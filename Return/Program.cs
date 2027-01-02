// Return = mengembalikan nilai dari sebuah method ke pemanggilnya

double num1;
double num2;
double result;

Console.WriteLine("Enter first number: ");
num1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter second number: ");
num2 = Convert.ToDouble(Console.ReadLine());

result = Multiply(num1, num2);

Console.WriteLine(result);

Console.ReadKey();

static double Multiply(double a, double b)
{
    double result = a * b;
    return result;
}