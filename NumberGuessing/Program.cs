Random random = new Random();
bool playAgain = true;
int min = 1;
int max = 100;
int guess, number, guesses;
String response;

while (playAgain)
{
    guess = 0;
    guesses = 0;
    number = random.Next(min, max + 1);
    response = "";

    while ( guess != number)
    {
        Console.WriteLine("Guess a number between {0} and {1}: ", min, max);
        guess = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Number: {0}", guess);

        if (guess < number)
        {
            Console.WriteLine("Too low!");
        }
        else if (guess > number)
        {
            Console.WriteLine("Too high!");
        }
        guesses++;
    }
    Console.WriteLine("{0} is the correct answer! It took you {1} guesses.", guess, guesses);
    Console.WriteLine("Would you like to play again? (y/n)");
    response = Console.ReadLine().ToLower();
    if (response == "y")
    {
        playAgain = true;
    }
    else
    {
        playAgain = false;
    }
}

Console.WriteLine("Thank you for playing!");

Console.ReadKey();