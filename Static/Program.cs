// static adalah sebuah keyword agar suatu variable itu hanya bisa diakses dengan cara memanggil classnya.
// jadi variable tersebut tidak bisa diakses dengan membuat objek dari class tersebut (owner hanya class itu sendiri)

// seperti disini aku hanya bisa mengakses variable numberOfCars dengan cara memanggil class Car.numberOfCars,
// dan tidak bisa mengaksesnya dengan membuat objek dari class Car

// berguna ketika suatu variable itu hanya ingin diakses oleh class itu sendiri, dan tidak ingin diakses oleh objek dari class tersebut

// contohnya menghitung berapa banyak objek yang dibuat dari class tersebut.


namespace Static
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car("Toyota");
            Car car2 = new Car("Honda");
            Car car3 = new Car("Nissan");


            Console.WriteLine(Car.numberOfCars);
            Car.Racestart();
        }
    }

    class Car
    {
        String name;

        public static int numberOfCars = 0;
        public Car(String name)
        {
            this.name = name;
            numberOfCars++;
        }

        public static void Racestart()
        {
            Console.WriteLine("Race started!");
        }

    }
}
