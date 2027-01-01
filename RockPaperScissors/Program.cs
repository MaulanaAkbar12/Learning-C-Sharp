// Permainan gunting batu kertas gunting sederhana di C#

// set variabel player (input pemain), computer (pilihan komputer), dan choices (array pilihan)
// set variabel random untuk menghasilkan pilihan komputer secara acak
// set variabel playAgain untuk menentukan apakah pemain ingin bermain lagi atau tidak
// di dalam nested loop ada random agar komputer bisa memilih angak acak dan mengambil jawabannya di array choices


using System.ComponentModel.Design;

Random random = new Random();
bool playAgain = true;
String player;
String computer;
String[] choices = { "rock", "paper", "scissors" };
String response = "";

while (playAgain)
{

    player = "";
    computer = "";

    while (player != "rock" && player != "paper" && player != "scissors")
    {
        Console.WriteLine("Choose between Rock, Paper, or Scissors:");
        player = Console.ReadLine().ToLower();
    }

    
    

    Console.WriteLine("Player's Answer: " + player);

    int computerChoice = random.Next(0, 3);
    computer = choices[computerChoice];
    Console.WriteLine("Computer's Answer: " + computer);

    if (player == computer)
    {
        Console.WriteLine("TIE!");
    }
    else if (player == "rock" && computer == "scissors" ||
        player == "scissors" && computer == "paper" ||
        player == "paper" && computer == "rock")
    {
        Console.WriteLine("You WIN!");
    }
    else
    {
        Console.WriteLine("You LOSE!");
    }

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