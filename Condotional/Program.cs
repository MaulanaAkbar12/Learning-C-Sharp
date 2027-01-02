class Program
{
    static void Main(string[] args)
    {
        // conditional operator adalah operator yang digunakan untuk mengevaluasi kondisi dan mengembalikan nilai berdasarkan kondisi tersebut

        // contohnya = ? x : y (jika true maka x, sebaliknya jika false maka y)

        Console.WriteLine("--------------------");
        Console.WriteLine("CONDITIOANL OPERATOR");
        Console.WriteLine("--------------------");

        Console.WriteLine("Enter the temperature: ");
        double temp = Convert.ToDouble(Console.ReadLine());

        string answer = (temp >= 25) ? "its HOT outside!" : "its COLD outside!";

        Console.WriteLine(answer);

        Console.ReadKey();
    }
}

