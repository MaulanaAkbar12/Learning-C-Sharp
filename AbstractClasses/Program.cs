// abstact itu seperti security agar suatu class tidak bisa diinstansiasi, jadi kita tidak bisa membuat objek dari class tersebut

namespace AbstractClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            car car = new car();
            bicycle bicycle = new bicycle();
            // vehicle vehicle = new vehicle(); // kita tidak mau class ini bisa diinstalasi. maka gunakan abstarct
            // vehicle vehicle = new vehicle(); // akan muncul error

            vehicle.start();

            car.honk();
            bicycle.kring();


            Console.ReadKey();
        }
    }

    // set class menjadi abstract agar tidak bisa diinstansiasi, jadi kita tidak bisa membuat objek dari class tersebut
    abstract class vehicle
    {
        public int speed = 0;
        public void honk()
        {
            Console.WriteLine("Beep beep!");
        }

        public void kring()
        {
            Console.WriteLine("kring kring!");
        }
        public static void start()
        {
            Console.WriteLine("The vehicle is starting.");
        }

    }

    class car : vehicle
    {
        public int wheels = 4;
    }

    class bicycle : vehicle
    {
        public int wheels = 2;
    }
}
