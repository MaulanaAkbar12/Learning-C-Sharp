// Inheritance adalah sebuah konsep pemrogramman OOP yang membuat suatu class
// dapat mewarisi property dan method dari class parentnya.
// class yang mewarisi disebut child.

namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            car car = new car();
            bicycle bicycle = new bicycle();

            vehicle.start();

            car.honk();
            bicycle.kring();


            Console.ReadKey();
        }
    }

    class vehicle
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
