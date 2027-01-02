// exception adalah error yang terjadi pada saat program dijalankan, dan error tersebut tidak bisa diatasi oleh compiler

// contohnya ada
// try = digunakan untuk mengeksekusi kode yang berpotensi menimbulkan exception
// catch = digunakan untuk menangkap exception yang terjadi pada blok try
// finally = digunakan untuk mengeksekusi kode yang akan selalu dijalankan, baik terjadi exception maupun tidak

// e disini maksudnya adalah paremeter exception yang terjadi

int a;
int b;
double result;

try
{
    Console.WriteLine("Enter the first number: ");
    a = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter the second number: ");
    b = Convert.ToInt32(Console.ReadLine());

    result = a / b;

    Console.WriteLine("The result is: " + result);

}
catch (FormatException e)
{
    Console.WriteLine("ONLY NUMBER!");
}
catch (DivideByZeroException e)
{
    Console.WriteLine("Cannot divide by zero!");
}
finally
{
    Console.WriteLine("Thank you for using this program");
}

Console.ReadKey();