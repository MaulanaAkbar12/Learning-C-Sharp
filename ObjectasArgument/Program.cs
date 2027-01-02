// kita bisa membuat object menjadi argument dengan cara seeprti berikut

namespace ObjectasArgument
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bike bike1 = new bike("Suzuki", "Black");

            ChangeColor(bike1, "White");

            bike bike2 = Copy(bike1);

            Console.WriteLine("==================");
            Console.WriteLine("OBJECT AS ARGUMENT");
            Console.WriteLine("==================\n");

            Console.WriteLine($"your vehicle is {bike1.model} {bike1.color}");
            Console.WriteLine($"your vehicle is {bike2.model} {bike2.color}");

            Console.ReadKey();
        }

        // ini kalo mau ganti color 
        public static void ChangeColor(bike bike, String color)
        {
            bike.color = color;
        }

        // kita juga bisa copy value dari sebuha object untu object baru. jika ingin return new, ganti void dengan nama datatypenya si object
        public static bike Copy(bike bike)
        {
            return new bike(bike.model, bike.color);
        }
    }

    class bike
    {
        public String model;
        public String color;
        public bike(String model, String color)
        {
            this.model = model;
            this.color = color;
        }
    }
}
