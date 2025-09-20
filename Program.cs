namespace NumbersGame__
{
    internal class Program
    {
        static Random rndm = new Random();

        static void Main(string[] args)
        {            
            int randomNumberLimit = 11;
            int guessCount = 0;
            int guess = 0;
            int difficulty = 1;
            string playAgain = "j";

            Console.WriteLine("Välkommen! Jag tänker på ett nummer. Kan du gissa vilket? Du får fem försök.");
            Console.WriteLine();
            
            while (playAgain == "j")
            {
                Console.WriteLine("Vilken svårighetsgrad vill du ha?");
                Console.WriteLine("1. Slumpat nummer från 1 - 10\n2. Slumpat nummer från 1 - 20\n3. Slumpat nummer från 1 - 30");

                while (!int.TryParse(Console.ReadLine(), out difficulty) || difficulty < 1 || difficulty > 3)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Du måste välja ett nummer från 1 - 3!");
                    Console.ResetColor();
                }

                switch (difficulty)
                {
                    case 1:
                        randomNumberLimit = 11;
                        break;
                    case 2:
                        randomNumberLimit = 21;
                        break;
                    case 3:
                        randomNumberLimit = 31;
                        break;
                }

                int randomNumber = rndm.Next(1, randomNumberLimit);
                Console.Clear();

                Console.WriteLine("Varsågod och gissa på ett nummer:");
                guess = 0;
                guessCount = 0;

                while (guess != randomNumber)
                {
                    while (!int.TryParse(Console.ReadLine(), out guess))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Du måste skriva ett nummer!");
                        Console.ResetColor();
                    }
                    guessCount++;

                    if (guessCount >= 5 && guess != randomNumber)
                    {
                        Console.WriteLine("Tyvärr, du lyckades inte gissa talet på fem försök!");
                        Console.WriteLine($"Talet var: {randomNumber}");
                        break;
                    }

                    CheckGuess(guess, randomNumber);
                }
                Console.WriteLine("Vill du spela igen? j/n");
                playAgain = Console.ReadLine().ToLower().Trim();
                Console.Clear();
            }
            
        }

        static void CheckGuess(int guess, int randomNumber)
        {
            if (guess < randomNumber)
            {
                string[] repliesWayTooLow = { "Tyvärr du gissade för lågt", "Bra gissning men det var för lågt", "Nästan! men det var för lågt :(" };
                Console.WriteLine(repliesWayTooLow[rndm.Next(0, 3)]);
            }
            else if (guess > randomNumber)
            {
                string[] repliesWayTooFar = { "Tyvärr du gissade för högt", "Bra gissning men det var för högt", "För högt :(" };
                Console.WriteLine(repliesWayTooFar[rndm.Next(0, 3)]);
            }
            else
            {
                Console.ForegroundColor= ConsoleColor.Green;
                Console.WriteLine("Wohoo! Du gjorde det!");
                Console.ResetColor();
            }
        }       
    }
}
