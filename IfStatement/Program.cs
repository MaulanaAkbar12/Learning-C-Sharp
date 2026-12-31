Console.WriteLine("Please enter your age: ");
int age = Convert.ToInt32(Console.ReadLine());

if (age <= 0 || age >= 100)
{
    Console.WriteLine("Please enter the right number.");
    Console.WriteLine("You are signed up!");
}
else if (age < 18)
{
    Console.WriteLine("You are signed up!");
}
else
{
    Console.WriteLine("you must be 18+ to sign up.");
}


Console.WriteLine("Please enter your name: ");
string name = Console.ReadLine();

if (name != "")
{
    Console.WriteLine("Hello " + name + ", welcome!");
}
else
{
    Console.WriteLine("Please enter your name.");
}


    Console.ReadKey();