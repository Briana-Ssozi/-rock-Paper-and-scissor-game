using System; // this is our library like #include in C++ 

class Program //   the blue print telling our computer what it will have 
{
    static void Main()// this is our main 
    {
        // the name part 
        Console.Write("Enter your name: ");
        string name = Console.ReadLine(); 
        Console.WriteLine($"Hello, {name}!");
        Console.WriteLine("Welcome to my rock paper scissors game! \nYou will be playing against a computer to see who will win !! \n");
        Console.WriteLine("To exit please put in 1\n");

        if (name == "1") // this will allow the user to exit the game if they put in 1 when asked for their name
        {
            Console.WriteLine("Goodbye!");
            return;
        }
        else
        {
            // user input part 
            // will make sure the user has put in p, s, or r 
            Console.WriteLine("Which letter do you pick: P or p, R or r, or S or s");
            string choice = Console.ReadLine();

            while (choice != "p" && choice != "P" && choice != "r" && choice != "R" && choice != "s" && choice != "S")
            {
                Console.WriteLine("Please pick one of these letters: P or p, R or r, or S or s");
                choice = Console.ReadLine();
            }

            // this will print out the user choice
            switch (choice)
            {
                case "p":
                case "P":
                    Console.WriteLine("You chose paper!");
                    break;

                case "s":
                case "S":
                    Console.WriteLine("You chose scissors!");
                    break;

                case "r":
                case "R":
                    Console.WriteLine("You chose rock!");
                    break;
            }

            // computer choice part
            Random random = new Random();
            int computerChoice = random.Next(1, 4); // generates a random number between 1 and 3
            string computerChoiceStr = "";

            switch (computerChoice)
            {
                case 1:
                    computerChoiceStr = "r";
                    break;
                case 2:
                    computerChoiceStr = "p";
                    break;
                case 3:
                    computerChoiceStr = "s";
                    break;
            }

            // show what computer picked
            string computerPickWord = computerChoiceStr == "r" ? "rock" : //  its a shortcut it saying if the computer has an r return rock and  visa verca  
                                      computerChoiceStr == "p" ? "paper" : "scissors"; // its kind like an if statement if r put in rock ifelse p is  paper else  sissiors 
            Console.WriteLine($"Computer has chosen {computerPickWord}!!");

            // the winner part 
            switch (choice.ToLower())
            {
                case "r":
                    if (computerChoiceStr == "r")
                        Console.WriteLine("It's a tie!");
                    else if (computerChoiceStr == "p")
                        Console.WriteLine("Computer wins!");
                    else
                        Console.WriteLine("You win!");
                    break;

                case "p":
                    if (computerChoiceStr == "r")
                        Console.WriteLine("You win!");
                    else if (computerChoiceStr == "p")
                        Console.WriteLine("It's a tie!");
                    else
                        Console.WriteLine("Computer wins!");
                    break;

                case "s":
                    if (computerChoiceStr == "r")
                        Console.WriteLine("Computer wins!");
                    else if (computerChoiceStr == "p")
                        Console.WriteLine("You win!");
                    else
                        Console.WriteLine("It's a tie!");
                    break;
            }
        }
    }
}