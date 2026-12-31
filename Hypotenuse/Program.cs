// User input side a and bwith double datatype
Console.WriteLine("Enter the length of side A: ");
double a = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter the length of side B: ");
double b = Convert.ToDouble(Console.ReadLine());

double c = Math.Sqrt((a * a) + (b * b)); // calculate the hypotenuse using Pythagorean theorem

Console.WriteLine("the length of the hypotenuse is: " + c);

Console.ReadKey();