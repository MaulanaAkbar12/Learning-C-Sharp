// Logical Operaroe = bisa digunakan ketika kita ingin menggabungkan dua kondisi atau lebih

// && = AND (dan) => bernilai true jika kedua kondisi bernilai true
// || = OR (atau) => bernilai true jika salah satu kondisi bernilai true


Console.WriteLine("What the tempretaure outside?: (C)");
double temp = Convert.ToDouble(Console.ReadLine());

if (temp >= 10 && temp <= 30)
{
    Console.WriteLine("The temperature is normal.");
}
else if (temp < 10 || temp > 30)
{
    Console.WriteLine("The temperature is not normal.");
}


Console.ReadKey();