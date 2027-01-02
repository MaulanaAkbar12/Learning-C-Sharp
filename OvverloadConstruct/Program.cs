// Overloaded constructors adalah sebuah constructor yang memiliki nama yang sama tetapi memiliki parameter yang berbeda.
// ini berguna jika suatu object memiliki beberapa cara untuk dibuat.
// misalya disini pizza bisa saja dibuat hanya dengan bread dan cheese , atau bread, topping, dan cheese, atau bread, topping, cheese, dan sauce.

namespace OvverloadConstruct
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=======================");
            Console.WriteLine("OVERLOADED CONSTRUCTORS");
            Console.WriteLine("=======================");

            Console.WriteLine("Enter bread type: ");
            String bread = Console.ReadLine();
            Console.WriteLine("Enter topping type: ");
            String topping = Console.ReadLine();
            Console.WriteLine("Do you want cheese? (yes/no): ");
            String cheese = Console.ReadLine();
            Console.WriteLine("Do you want sauce? (yes/no): ");
            String sauce = Console.ReadLine();

            pizza myPizza = new pizza(bread, topping, cheese, sauce);

            Console.WriteLine($"Your pizza has {bread} bread, {topping} topping, {cheese} cheese, and {sauce} sauce.");
        }
    }

    class pizza
    {
        String bread;
        String topping;
        String cheese;
        String sauce;

        public pizza(String bread, String cheese)
        {
            this.bread = bread;
            this.cheese = cheese;
        }
        public pizza(String bread, String topping, String cheese)
        {
            this.bread = bread;
            this.topping = topping;
            this.cheese = cheese;
        }
        public pizza(String bread)
        {
            this.bread = bread;
        }
        public pizza(String bread, String topping, String cheese, String sauce)
        {
            this.bread = bread;
            this.topping = topping;
            this.cheese = cheese;
            this.sauce = sauce;
        }
    }
}
