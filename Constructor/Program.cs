// constructor adalah value awal dari sebuah class saat pertama kali dibuat.

namespace Constructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            car myCar = new car("Toyota", "Red", "Camry", 2020);

            myCar.Drive();

            Console.ReadKey();
        }
    }

    public class car
    {
        String name;
        String color;
        String model;
        int year;
        public car(String name, String color, String model, int year)
        {
            this.name = name;
            this.color = color;
            this.model = model;
            this.year = year;
        }
        public void Drive()
        {
            Console.WriteLine($"You driving {name} {model}");
        }
    }
}
