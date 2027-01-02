// method overriding adalah suatu cara agar apa yang ada di parent bisa diubah di childnya.
// tetapi parentsnya harus abstact, virtual, atau telah di override menggunakan ToString(), polymorphism

namespace MethodOverriding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            dog dog = new dog();
            cat cat = new cat();

            dog.Speak();

            // disini kucing masih mengeluarkan suara default dari parent (animal)
            cat.Speak();

            Console.ReadKey();
        }
    }

    
    class animal
    {
        // agar bisa override, kita harus menambahkan virtual
        public virtual void Speak()
        {
            Console.WriteLine("The animals says something");
        }
    }

    class dog : animal
    {
        public override void Speak()
        {
            Console.WriteLine("The dog says *woof");
        }
    }

    class cat : animal
    {

    }
}
