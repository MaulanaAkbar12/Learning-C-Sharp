// polymorphism = object bisa mempunyai lebih dari 1 dtatype
// Ex: Anjing itu: canine, binatang, organisme.

namespace Polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            car car = new car();
            bike bike = new bike();
            boat boat = new boat();


            // car[] vehicle = { car, bike, boat }; // ini bakal error seoalnya datatypenya beda

            vehicle[] vehicles = { car, bike, boat }; // nah carnaya adalah dengan mencari apa kesamaan mereka.
                                                      // dalam kasus ini mereka sama sama child dari vehicle

            //vehicle.Go(); // ini ga bakal bisa soalnya method "Go" itu adanya di setiap child

            foreach(vehicle vehicle in vehicles)
            {
                vehicle.Go();
            }

            Console.ReadKey();
        }
    }
    class vehicle
    {
        public virtual void Go()
        {
            // ga usah diisi apa apa soalnya bakal dioverride sama child
        }
    }

    class car : vehicle
    {
        public override void Go()
        {
            Console.WriteLine("The car is moving");
        }
    }

    class bike : vehicle
    {
        public override void Go()
        {
            Console.WriteLine("The bike is moving");
        }
    }

    class boat : vehicle
    {
        public override void Go()
        {
            Console.WriteLine("The boat is moving");
        }
    }
}
