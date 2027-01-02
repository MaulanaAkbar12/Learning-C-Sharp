// ini adalah cara untuk membuat array of object, dimana kita harus menginstansiasi dulu lalu memasukannya ke dalam array.
// jika ingin didisplay, maka kita bisa menggunakan foreach looop

namespace ArrayofObject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            car car1 = new car("Mustang");
            car car2 = new car("Pajero");
            car car3 = new car("Xenia");

            car[] garage = {car1, car2, car3};

            foreach(car car in garage)
            {
                Console.WriteLine(car.model);
            }
        }
    }

    class car
    {
        public String model;

        public car(String model)
        {
            this.model = model;
        }
    }
}
