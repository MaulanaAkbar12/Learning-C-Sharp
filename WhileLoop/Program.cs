// While Loop = Loop yang akan terus berjalan semalam kondisi TRUE

String name = "";

while (name == "")
{
    Console.WriteLine("Please enter your name: ");
    name = Console.ReadLine();
}

Console.WriteLine("Hello, " + name + "!");

Console.ReadKey();