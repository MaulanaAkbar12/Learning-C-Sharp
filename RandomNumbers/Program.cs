Random random = new Random(); // random object

int num = random.Next(1, 17); // set random.Next for random number and set range froim 1 - 17 (for integer)
double num2 = random.NextDouble(); // random.NextDouble for random number from 0 - 1 for double datatype

Console.WriteLine(num);
Console.WriteLine(num2);

Console.ReadKey();