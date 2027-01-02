// Multi dimensional array adalah array yang memiliki lebih dari satu dimensi,
// seperti array 2D, 3D, dan seterusnya. Array ini digunakan untuk menyimpan data dalam bentuk tabel atau matriks.

namespace MultiDimensionArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // contoh array multi dimensi 2D
            String[,] Parking = {
                { "Car", "Bike", "Bicycle" },
                { "A1", "B1", "C1" },
                { "A2", "B2", "C2" }
            };
            
            // ini untuk mengubah value dari array multi dimensi
            Parking[2, 0] = "A02";

            // menampilkan dalam bentuk tabel
            for (int i = 0; i < Parking.GetLength(0); i++)
            {
                for (int j = 0; j < Parking.GetLength(1); j++)
                {
                    Console.Write($"{Parking[i, j]}\t");
                }
                Console.WriteLine();
            }
            Console.ReadKey();

        }
    }
}
