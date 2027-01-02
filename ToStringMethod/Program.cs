// to string method

namespace ToStringMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            car car = new car("Mitsubishi", "Pajero Sport", 2022, "White");

            Console.WriteLine(car);

            Console.ReadKey();
        }
    }

    class car
    {
        String make;
        String model;
        int year;
        String color;

        public car(String make, String model, int year, String color)
        {
            this.make = make;
            this.model = model;
            this.year = year;
            this.color = color;
        }
        public override string ToString()
        {
            return $"This is {make} {model}";
        }
    }
}
