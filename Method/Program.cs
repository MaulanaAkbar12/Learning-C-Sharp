// Method adalah sebuah blok kode yang dapat digunakan kembali jadi tidak perlu menulis ulang kode yang saama


String name = "Lemonade";
int age = 100;

happyBirtdayLyric(name, age);
happyBirtdayLyric(name, age);
happyBirtdayLyric(name, age);

Console.ReadKey();

static void happyBirtdayLyric(String name, int age)
{
    Console.WriteLine("Happy Birthday to you");
    Console.WriteLine("Happy Birthday to you");
    Console.WriteLine("Happy Birthday dear " + name);
    Console.WriteLine("You are " + age + " years old");
    Console.WriteLine("Happy Birthday to you\n");
}