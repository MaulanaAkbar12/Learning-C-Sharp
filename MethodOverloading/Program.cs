// Method overloading adalah kemampuan untuk membaut metode dengan nama yang sama
// tapi memiliki parameter yang berbeda, baik dari jumlah maupun tipe datanya
// nama + paarameter = signature
// setaip metode harus mempunyai signature yang berbeda / unique signature

class Program
{
    static void Main(string[] args)
    {
        double num1;
        double num2;
        double total;

        Console.WriteLine("------------------");
        Console.WriteLine("METHOD OVERLOADING");
        Console.WriteLine("------------------");

        total = Multiply(10, 20, 30);
        Console.WriteLine($"\nResult: {total}");

        Console.ReadKey();
    }
        static double Multiply(double a, double b)
        {
            double result = a * b;
            return result;
        }

        static double Multiply(double a, double b, double c)
        {
            double result = a * b * c;
            return result;
        }
}