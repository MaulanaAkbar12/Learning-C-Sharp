// string interpolation adalah sebuah fitur yang digunakan untuk menyisipkan nilai dari variabel atau ekspresi ke dalam string dengan cara yang lebih mudah
// dan lebih jelas dibandingkan dengan metode konvensional seperti concatenation atau format string.

// tandanya sepertui ini $"Hello, {name}!" dimana name adalah sebuah variabel yang akan disisipkan ke dalam string

namespace StringInterpolation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String firstname = "Maulana";
            String lastname = "Akbar";
            int age = 20;

            Console.WriteLine($"Hello, {firstname} {lastname}! You are {age} years old.");

            Console.ReadKey();
        }
    }
}
