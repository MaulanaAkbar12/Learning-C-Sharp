// obhject adalah sebuah instance dari class yang memiliki state dan behavior.
// class = blueprint, object = isi dari blueprint, bisa mempunyai banyak object dalam 1 class.
//  obejek punya fields dan methods, fields = data yang dimiliki oleh object, methods = aksi yang bisa dilakukan oleh object.

namespace Object
{
    internal class Program
    {
        static void Main(string[] args)
        {
         
            Human human1 = new Human();
            Human human2 = new Human();

            human1.name = "Pawz";
            human1.age = 20;

            human2.name = "Akbar";
            human2.age = 21;

            human1.Introduce();
            human1.Eat();
            human1.Sleep();

            Console.WriteLine();

            human2.Introduce();
            human2.Eat();
            human2.Sleep();

            Console.ReadKey();
        }
    }

    public class Human()
        {
        public String name;
        public int age;

        public void Introduce()
        {
            Console.WriteLine($"Hello, my name is {name} and I am {age} years old.");
        }

        public void Eat()
        {
            Console.WriteLine($"{name} is eating.");
        }

        public void Sleep()
        {
            Console.WriteLine($"{name} is sleeping.");
        }
    }
}
