// Nested Loop = Loop di dalam loop, dimana loop pertama akan berjalan terlebih dahulu,
// kemudian loop kedua akan berjalan sesuai dengan kondisi yang ada pada loop pertama

Console.Write("How Many Rows?: ");
int rows = Convert.ToInt32(Console.ReadLine());


Console.Write("How Many Coloumn?: ");
int columns = Convert.ToInt32(Console.ReadLine());

Console.Write("What Symbol?: ");
String symbol = Console.ReadLine();

for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < columns; j++)
    {
        Console.Write(symbol);
    }
    Console.WriteLine();
}


Console.ReadKey();