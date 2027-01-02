// params keywords adalah sebuah keyword yang digunakan untuk menandai parameter terakhir dari sebuah metode
// dimana parameter terakhir tersebut dapat menerima sejumlah argumen yang tidak terbatas
// tetapi parameter tersebnut harus bersifat single dimensional array, dan hanya boleh ada satu parameter yang menggunakan params keywords

// sebgai contoh
class Program
{
    static void Main(string[] args)
    {
        double total = CalculateTotal(10.5, 20.0, 15.75);
        Console.WriteLine("------------------");
        Console.WriteLine("PARAMS KEYWORDS");
        Console.WriteLine("------------------");
        Console.WriteLine("Total: " + total);
        Console.ReadKey();
    }

    static double CalculateTotal(params double[] prices)
    {
        double total = 0;

        foreach (double price in prices)
        {
            total += price;
        }
        return total;
    }
}